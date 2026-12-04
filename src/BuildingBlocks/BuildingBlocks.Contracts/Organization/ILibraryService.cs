using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Organization;

public interface ILibraryService
{
    Task<Result<PagedList<LibraryDto>>> GetLibrariesAsync(LibraryFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<LibraryDto>> GetLibraryByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LibraryDto>> CreateLibraryAsync(CreateLibraryRequest request, CancellationToken cancellationToken = default);
    Task<Result<LibraryDto>> UpdateLibraryAsync(Guid id, UpdateLibraryRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateLibraryStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteLibraryAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<BranchDto>>> GetLibraryBranchesAsync(Guid id, CancellationToken cancellationToken = default);
}
