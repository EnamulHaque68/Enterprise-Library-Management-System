using System.Security.Claims;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Resolvers;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.MultiTenancy.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context, 
        ITenantResolver tenantResolver, 
        TenantContext tenantContext,
        ITenantStore tenantStore)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        // Bypass public health, metrics, and swagger endpoints
        if (IsPublicInfrastructurePath(path))
        {
            await _next(context);
            return;
        }

        // Enforce anti-spoofing: authenticated tenant-scoped users cannot override their JWT tenant via headers
        if (await HasCrossTenantHeaderSpoofingAsync(context, tenantStore))
        {
            return;
        }

        var result = await tenantResolver.ResolveTenantAsync(context);

        if (result is not null)
        {
            TenantInfo? tenantInfo = null;

            if (result.TenantId != Guid.Empty)
            {
                tenantInfo = await tenantStore.GetByIdAsync(result.TenantId, context.RequestAborted);
            }
            else if (!string.IsNullOrWhiteSpace(result.TenantCode))
            {
                tenantInfo = await tenantStore.GetByCodeAsync(result.TenantCode, context.RequestAborted)
                    ?? await tenantStore.GetByDomainAsync(result.TenantCode, context.RequestAborted);
            }

            // Only trust verified server-signed JWT tenant claims if store has not yet cached the record;
            // never synthesize arbitrary tenants from untrusted client headers or hostnames.
            if (tenantInfo is null && result.TenantId != Guid.Empty &&
                string.Equals(result.Source, "JwtClaim", StringComparison.OrdinalIgnoreCase))
            {
                tenantInfo = new TenantInfo(result.TenantId, result.TenantCode ?? "jwt-tenant", result.TenantName ?? "Active Tenant", "Active");
            }

            if (tenantInfo is not null)
            {
                // Validate Tenant Status
                if (string.Equals(tenantInfo.Status, "Suspended", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tenantInfo.Status, "Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Request blocked: Tenant '{TenantId}' ({TenantCode}) status is '{Status}'",
                        tenantInfo.Id, tenantInfo.Code, tenantInfo.Status);

                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/problem+json";

                    var problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status403Forbidden,
                        Title = "Tenant Suspended",
                        Detail = $"The tenant organization is currently {tenantInfo.Status.ToLowerInvariant()}. Access is prohibited.",
                        Instance = context.Request.Path
                    };

                    await context.Response.WriteAsJsonAsync(problem);
                    return;
                }

                tenantContext.SetTenant(
                    tenantInfo.Id, 
                    tenantInfo.Code, 
                    tenantInfo.Name, 
                    tenantInfo.InstitutionId, 
                    tenantInfo.Status, 
                    result.Source);

                context.Response.Headers["X-Tenant-Id"] = tenantInfo.Id.ToString();
                _logger.LogDebug("Tenant resolved successfully: {TenantId} ({TenantCode}) via {Source}", 
                    tenantInfo.Id, tenantInfo.Code, result.Source);
            }
            else
            {
                _logger.LogWarning("Tenant resolution failed: no matching tenant for identifier '{TenantCode}'", result.TenantCode);

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid Tenant",
                    Detail = "The specified tenant identifier could not be verified.",
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problem);
                return;
            }
        }
        else
        {
            // Default Tenant Fallback for Public/OPAC or un-scoped development requests
            var defaultTenant = await tenantStore.GetByCodeAsync("default", context.RequestAborted);
            if (defaultTenant is not null)
            {
                tenantContext.SetTenant(
                    defaultTenant.Id, 
                    defaultTenant.Code, 
                    defaultTenant.Name, 
                    defaultTenant.InstitutionId, 
                    defaultTenant.Status, 
                    "DefaultFallback");
                context.Response.Headers["X-Tenant-Id"] = defaultTenant.Id.ToString();
            }
            _logger.LogDebug("Default tenant applied for request: {Path}", context.Request.Path);
        }

        await _next(context);
    }

    private async Task<bool> HasCrossTenantHeaderSpoofingAsync(HttpContext context, ITenantStore tenantStore)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        var isPlatformAdmin = context.User.IsInRole("SuperAdmin")
            || context.User.IsInRole("PlatformAdmin")
            || context.User.HasClaim(ClaimTypes.Role, "SuperAdmin")
            || context.User.HasClaim(ClaimTypes.Role, "PlatformAdmin");

        if (isPlatformAdmin)
        {
            return false;
        }

        var claimValue = context.User.FindFirst(JwtClaimTenantResolver.TenantIdClaimType)?.Value
            ?? context.User.FindFirst(JwtClaimTenantResolver.AltTenantIdClaimType)?.Value
            ?? context.User.FindFirst("TenantId")?.Value;

        if (!Guid.TryParse(claimValue, out var claimTenantId) || claimTenantId == Guid.Empty)
        {
            return false;
        }

        Guid? headerTenantId = null;
        if (context.Request.Headers.TryGetValue(HeaderTenantResolver.TenantIdHeaderName, out var idValues))
        {
            var rawId = idValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(rawId))
            {
                if (!Guid.TryParse(rawId, out var parsed) || parsed != claimTenantId)
                {
                    await WriteCrossTenantForbiddenAsync(context, claimTenantId, rawId);
                    return true;
                }
                headerTenantId = parsed;
            }
        }

        if (!headerTenantId.HasValue &&
            context.Request.Headers.TryGetValue(HeaderTenantResolver.TenantCodeHeaderName, out var codeValues))
        {
            var rawCode = codeValues.FirstOrDefault()?.Trim();
            if (!string.IsNullOrWhiteSpace(rawCode))
            {
                var headerTenant = await tenantStore.GetByCodeAsync(rawCode, context.RequestAborted);
                if (headerTenant is null || headerTenant.Id != claimTenantId)
                {
                    await WriteCrossTenantForbiddenAsync(context, claimTenantId, rawCode);
                    return true;
                }
            }
        }

        return false;
    }

    private async Task WriteCrossTenantForbiddenAsync(HttpContext context, Guid claimTenantId, string attemptedTenant)
    {
        _logger.LogWarning(
            "Security block: Authenticated tenant '{ClaimTenantId}' attempted cross-tenant header override '{AttemptedTenant}' on '{Path}'.",
            claimTenantId, attemptedTenant, context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Cross-Tenant Access Denied",
            Detail = "Request tenant header does not match your authenticated tenant context.",
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problem);
    }

    private static bool IsPublicInfrastructurePath(string path)
    {
        return path.StartsWith("/health")
            || path.StartsWith("/swagger")
            || path.StartsWith("/api/v1/system/info")
            || path.StartsWith("/api/v1/system/status")
            || path.Equals("/favicon.ico", StringComparison.OrdinalIgnoreCase);
    }
}
