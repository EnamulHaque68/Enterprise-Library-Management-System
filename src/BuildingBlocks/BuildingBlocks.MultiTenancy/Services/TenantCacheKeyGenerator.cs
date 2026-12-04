using LMS.BuildingBlocks.Contracts.Tenancy;

namespace LMS.BuildingBlocks.MultiTenancy.Services;

public class TenantCacheKeyGenerator : ITenantCacheKeyGenerator
{
    private readonly ITenantContext _tenantContext;

    public TenantCacheKeyGenerator(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public string GenerateKey(string entityOrKey, params object[] components)
    {
        var suffix = components.Length > 0 ? ":" + string.Join(":", components) : string.Empty;

        if (_tenantContext.IsResolved && _tenantContext.TenantId.HasValue)
        {
            return $"tenant:{_tenantContext.TenantId.Value}:{entityOrKey.ToLowerInvariant()}{suffix}";
        }

        return $"global:{entityOrKey.ToLowerInvariant()}{suffix}";
    }

    public string GenerateTenantKey(Guid tenantId, string key)
    {
        return $"tenant:{tenantId}:{key.ToLowerInvariant()}";
    }
}
