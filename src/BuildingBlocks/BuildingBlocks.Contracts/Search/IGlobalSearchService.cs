using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Search;

public interface IGlobalSearchService
{
    Task<Result<GlobalSearchResultDto>> SearchAsync(GlobalSearchRequest request, CancellationToken ct = default);
    Task<Result<GlobalSearchResultDto>> AdvancedSearchAsync(AdvancedSearchRequest request, CancellationToken ct = default);
}
