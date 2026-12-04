using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Platform;

public interface IPlatformAdminService
{
    Task<Result<IReadOnlyList<PlatformTenantDetailDto>>> GetAllTenantsAsync(CancellationToken ct = default);
    Task<Result<PlatformTenantDetailDto>> GetTenantByIdAsync(Guid tenantId, CancellationToken ct = default);
    Task<Result<bool>> UpdateTenantStatusAsync(Guid tenantId, UpdateTenantStatusRequest request, CancellationToken ct = default);
    Task<Result<PlatformSystemDiagnosticsDto>> GetSystemDiagnosticsAsync(CancellationToken ct = default);
}
