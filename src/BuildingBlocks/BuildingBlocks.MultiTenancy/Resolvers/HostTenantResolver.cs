using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.MultiTenancy.Resolvers;

public class HostTenantResolver : ITenantResolver
{
    public const string TenantDomainHeader = "X-Tenant-Domain";

    public Task<TenantResolutionResult?> ResolveTenantAsync(HttpContext httpContext)
    {
        // 1. Check custom domain header first (e.g. from reverse proxy or edge router)
        if (httpContext.Request.Headers.TryGetValue(TenantDomainHeader, out var domainValues))
        {
            var domain = domainValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(domain))
            {
                return Task.FromResult<TenantResolutionResult?>(
                    new TenantResolutionResult(Guid.Empty, domain.Trim(), Source: "HostDomainHeader"));
            }
        }

        // 2. Parse host subdomain (e.g. "oxford.lms.domain.com" -> "oxford")
        var host = httpContext.Request.Host.Host;
        if (!string.IsNullOrWhiteSpace(host) && !host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        {
            var parts = host.Split('.');
            if (parts.Length >= 3)
            {
                var subdomain = parts[0];
                if (!string.Equals(subdomain, "www", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(subdomain, "api", StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult<TenantResolutionResult?>(
                        new TenantResolutionResult(Guid.Empty, subdomain, Source: "Subdomain"));
                }
            }
        }

        return Task.FromResult<TenantResolutionResult?>(null);
    }
}
