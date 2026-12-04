using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Organization;

public interface IInstitutionService
{
    Task<Result<PagedList<InstitutionDto>>> GetInstitutionsAsync(InstitutionFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<InstitutionDto>> GetInstitutionByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InstitutionDto>> CreateInstitutionAsync(CreateInstitutionRequest request, CancellationToken cancellationToken = default);
    Task<Result<InstitutionDto>> UpdateInstitutionAsync(Guid id, UpdateInstitutionRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateInstitutionStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteInstitutionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<LibraryDto>>> GetInstitutionLibrariesAsync(Guid id, CancellationToken cancellationToken = default);
}
