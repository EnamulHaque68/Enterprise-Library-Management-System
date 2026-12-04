using LMS.BuildingBlocks.Common.Pagination;

namespace LMS.BuildingBlocks.Contracts.Catalog;

public interface IPublicOpacService
{
    Task<PublicCatalogHomeDto> GetOpacHomeAsync(CancellationToken ct = default);
    Task<PagedList<PublicBookSummaryDto>> SearchCatalogAsync(PublicCatalogSearchRequest request, CancellationToken ct = default);
    Task<PublicBookDetailDto?> GetBookDetailsAsync(Guid bookId, CancellationToken ct = default);
    Task<PublicAuthorDetailDto?> GetAuthorDetailsAsync(Guid authorId, CancellationToken ct = default);
    Task<PublicPublisherDetailDto?> GetPublisherDetailsAsync(Guid publisherId, CancellationToken ct = default);
    Task<IReadOnlyCollection<PublicCategorySummaryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyCollection<PublicLibrarySummaryDto>> GetLibrariesAsync(CancellationToken ct = default);
}
