using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Organization;

public interface IBranchService
{
    Task<Result<PagedList<BranchDto>>> GetBranchesAsync(BranchFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<BranchDto>> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchDto>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);
    Task<Result<BranchDto>> UpdateBranchAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateBranchStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateBranchOperatingHoursAsync(Guid branchId, List<CreateOperatingHourRequest> hours, CancellationToken cancellationToken = default);
}
