using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Storage;

namespace LMS.BuildingBlocks.Contracts.Digital;

public interface IDigitalLibraryService
{
    Task<Result<DigitalResourceDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<DigitalResourceDto>>> GetPagedResourcesAsync(DigitalResourceFilterRequest request, CancellationToken ct = default);
    Task<Result<DigitalResourceDetailDto>> CreateResourceAsync(CreateDigitalResourceRequest request, CancellationToken ct = default);
    Task<Result<DigitalResourceDetailDto>> UpdateResourceAsync(Guid id, UpdateDigitalResourceRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteResourceAsync(Guid id, CancellationToken ct = default);

    Task<Result<DigitalResourceDetailDto>> UploadFileAsync(Guid id, string originalFileName, string contentType, Stream fileStream, CancellationToken ct = default);
    Task<Result<DigitalResourceDetailDto>> PublishResourceAsync(Guid id, CancellationToken ct = default);
    Task<Result<DigitalResourceDetailDto>> UnpublishResourceAsync(Guid id, CancellationToken ct = default);
    Task<Result<DigitalResourceDetailDto>> ArchiveResourceAsync(Guid id, CancellationToken ct = default);

    Task<Result<FileStreamResultDto>> GetResourceContentForViewAsync(Guid id, CancellationToken ct = default);
    Task<Result<FileStreamResultDto>> DownloadResourceAsync(Guid id, CancellationToken ct = default);

    Task<Result<PagedList<DigitalAccessLogDto>>> GetAccessLogsAsync(Guid? resourceId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<DigitalLibraryStatsDto>> GetStatsAsync(CancellationToken ct = default);

    // Public OPAC & Member Portal integrated queries
    Task<Result<PagedList<DigitalResourceDto>>> GetPublicResourcesAsync(DigitalResourceFilterRequest request, CancellationToken ct = default);
    Task<Result<PagedList<DigitalResourceDto>>> GetMemberAccessibleResourcesAsync(DigitalResourceFilterRequest request, CancellationToken ct = default);
}
