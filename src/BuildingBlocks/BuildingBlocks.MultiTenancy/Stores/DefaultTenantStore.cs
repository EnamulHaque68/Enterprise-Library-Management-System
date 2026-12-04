using System.Collections.Concurrent;

namespace LMS.BuildingBlocks.MultiTenancy.Stores;

public class DefaultTenantStore : ITenantStore
{
    private readonly ConcurrentDictionary<Guid, TenantInfo> _tenantsById = new();
    private readonly ConcurrentDictionary<string, TenantInfo> _tenantsByCode = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, TenantInfo> _tenantsByDomain = new(StringComparer.OrdinalIgnoreCase);

    public DefaultTenantStore()
    {
        // Seed default development / sample tenants for testing and immediate availability
        var defaultTenant = new TenantInfo(
            Guid.Parse("00000000-0000-0000-0000-000000000001"),
            "default",
            "Default Institution Library",
            "Active",
            "default.lms.domain.com");

        AddOrUpdate(defaultTenant);
    }

    public void Upsert(TenantInfo tenant) => AddOrUpdate(tenant);

    public void AddOrUpdate(TenantInfo tenant)
    {
        _tenantsById[tenant.Id] = tenant;
        _tenantsByCode[tenant.Code] = tenant;
        if (!string.IsNullOrWhiteSpace(tenant.CustomDomain))
        {
            _tenantsByDomain[tenant.CustomDomain] = tenant;
        }
    }

    public Task<TenantInfo?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        _tenantsById.TryGetValue(tenantId, out var tenant);
        return Task.FromResult(tenant);
    }

    public Task<TenantInfo?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        _tenantsByCode.TryGetValue(code, out var tenant);
        return Task.FromResult(tenant);
    }

    public Task<TenantInfo?> GetByDomainAsync(string domain, CancellationToken cancellationToken = default)
    {
        _tenantsByDomain.TryGetValue(domain, out var tenant);
        return Task.FromResult(tenant);
    }
}
