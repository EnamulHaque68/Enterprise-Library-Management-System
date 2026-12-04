using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.MultiTenancy.Resolvers;

public class CompositeTenantResolver : ITenantResolver
{
    private readonly IEnumerable<ITenantResolver> _resolvers;
    private readonly ILogger<CompositeTenantResolver> _logger;

    public CompositeTenantResolver(IEnumerable<ITenantResolver> resolvers, ILogger<CompositeTenantResolver> logger)
    {
        _resolvers = resolvers;
        _logger = logger;
    }

    public async Task<TenantResolutionResult?> ResolveTenantAsync(HttpContext httpContext)
    {
        foreach (var resolver in _resolvers)
        {
            // Do not run Composite inside Composite
            if (resolver is CompositeTenantResolver)
                continue;

            var result = await resolver.ResolveTenantAsync(httpContext);
            if (result is not null && (result.TenantId != Guid.Empty || !string.IsNullOrWhiteSpace(result.TenantCode)))
            {
                _logger.LogDebug("Tenant resolved by {ResolverType} with source {Source}: {TenantId} / {Code}", 
                    resolver.GetType().Name, result.Source, result.TenantId, result.TenantCode);
                return result;
            }
        }

        return null;
    }
}
