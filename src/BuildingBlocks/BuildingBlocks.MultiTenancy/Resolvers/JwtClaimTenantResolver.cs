using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.MultiTenancy.Resolvers;

public class JwtClaimTenantResolver : ITenantResolver
{
    public const string TenantIdClaimType = "tenant_id";
    public const string AltTenantIdClaimType = "http://schemas.microsoft.com/identity/claims/tenantid";

    public Task<TenantResolutionResult?> ResolveTenantAsync(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated != true)
        {
            return Task.FromResult<TenantResolutionResult?>(null);
        }

        var tenantClaim = httpContext.User.FindFirst(TenantIdClaimType) 
            ?? httpContext.User.FindFirst(AltTenantIdClaimType)
            ?? httpContext.User.FindFirst("TenantId");

        if (tenantClaim is not null && Guid.TryParse(tenantClaim.Value, out var tenantId))
        {
            var codeClaim = httpContext.User.FindFirst("tenant_code")?.Value;
            var nameClaim = httpContext.User.FindFirst("tenant_name")?.Value;

            return Task.FromResult<TenantResolutionResult?>(
                new TenantResolutionResult(tenantId, codeClaim, nameClaim, Source: "JwtClaim"));
        }

        return Task.FromResult<TenantResolutionResult?>(null);
    }
}
