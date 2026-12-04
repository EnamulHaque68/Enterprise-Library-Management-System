namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantCacheKeyGenerator
{
    string GenerateKey(string entityOrKey, params object[] components);
    string GenerateTenantKey(Guid tenantId, string key);
}
