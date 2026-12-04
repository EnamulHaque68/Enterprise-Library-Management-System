namespace LMS.BuildingBlocks.MultiTenancy.Stores;

public sealed record TenantInfo(
    Guid Id, 
    string Code, 
    string Name, 
    string Status = "Active", 
    string? CustomDomain = null,
    Guid? InstitutionId = null);

public interface ITenantStore
{
    Task<TenantInfo?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<TenantInfo?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<TenantInfo?> GetByDomainAsync(string domain, CancellationToken cancellationToken = default);
    void Upsert(TenantInfo tenant) { }
}
