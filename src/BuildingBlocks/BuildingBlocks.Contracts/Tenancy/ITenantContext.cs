namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantContext
{
    Guid? TenantId { get; }
    Guid? InstitutionId { get; }
    string? TenantCode { get; }
    string? TenantName { get; }
    string? TenantStatus { get; }
    string? ResolutionSource { get; }
    bool IsResolved { get; }
    bool IsBypassEnabled { get; }
}
