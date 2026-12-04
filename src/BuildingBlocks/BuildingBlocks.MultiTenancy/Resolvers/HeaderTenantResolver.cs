using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.MultiTenancy.Resolvers;

public class HeaderTenantResolver : ITenantResolver
{
    public const string TenantIdHeaderName = "X-Tenant-Id";
    public const string TenantCodeHeaderName = "X-Tenant-Code";

    public Task<TenantResolutionResult?> ResolveTenantAsync(HttpContext httpContext)
    {
        // 1. Check X-Tenant-Id (GUID)
        if (httpContext.Request.Headers.TryGetValue(TenantIdHeaderName, out var idValues))
        {
            var headerValue = idValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerValue) && Guid.TryParse(headerValue, out var tenantId))
            {
                return Task.FromResult<TenantResolutionResult?>(
                    new TenantResolutionResult(tenantId, null, null, Source: "HeaderId"));
            }
        }

        // 2. Check X-Tenant-Code (slug)
        if (httpContext.Request.Headers.TryGetValue(TenantCodeHeaderName, out var codeValues))
        {
            var codeValue = codeValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(codeValue))
            {
                return Task.FromResult<TenantResolutionResult?>(
                    new TenantResolutionResult(Guid.Empty, codeValue.Trim(), null, Source: "HeaderCode"));
            }
        }

        return Task.FromResult<TenantResolutionResult?>(null);
    }
}
