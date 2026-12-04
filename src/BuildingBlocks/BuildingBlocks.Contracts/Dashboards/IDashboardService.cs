using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Dashboards;

public interface IDashboardService
{
    Task<Result<PlatformAdminDashboardDto>> GetPlatformAdminDashboardAsync(CancellationToken ct = default);
    Task<Result<InstitutionAdminDashboardDto>> GetInstitutionAdminDashboardAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<LibrarianDashboardDto>> GetLibrarianDashboardAsync(Guid? branchId = null, CancellationToken ct = default);
}
