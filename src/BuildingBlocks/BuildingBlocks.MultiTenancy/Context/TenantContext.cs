using LMS.BuildingBlocks.Contracts.Tenancy;

namespace LMS.BuildingBlocks.MultiTenancy.Context;

public class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }
    public Guid? InstitutionId { get; private set; }
    public string? TenantCode { get; private set; }
    public string? TenantName { get; private set; }
    public string? TenantStatus { get; private set; } = "Active";
    public string? ResolutionSource { get; private set; }
    public bool IsResolved => TenantId.HasValue && TenantId.Value != Guid.Empty;
    public bool IsBypassEnabled { get; private set; }

    public void SetTenant(
        Guid tenantId, 
        string? tenantCode = null, 
        string? tenantName = null, 
        Guid? institutionId = null, 
        string? status = "Active", 
        string? resolutionSource = null)
    {
        TenantId = tenantId;
        TenantCode = tenantCode;
        TenantName = tenantName;
        InstitutionId = institutionId;
        TenantStatus = status ?? "Active";
        ResolutionSource = resolutionSource;
    }

    public void EnableBypass()
    {
        IsBypassEnabled = true;
    }

    public void DisableBypass()
    {
        IsBypassEnabled = false;
    }

    public void Clear()
    {
        TenantId = null;
        InstitutionId = null;
        TenantCode = null;
        TenantName = null;
        TenantStatus = "Active";
        ResolutionSource = null;
        IsBypassEnabled = false;
    }
}
