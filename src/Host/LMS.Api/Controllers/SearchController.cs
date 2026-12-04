using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class SearchController : BaseApiController
{
    private readonly IGlobalSearchService _searchService;

    public SearchController(IGlobalSearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    [HasPermission(Permissions.Search.Global)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GlobalSearch([FromQuery] GlobalSearchRequest request, CancellationToken ct)
    {
        var result = await _searchService.SearchAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("advanced")]
    [HasPermission(Permissions.Search.Advanced)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> AdvancedSearch([FromQuery] AdvancedSearchRequest request, CancellationToken ct)
    {
        var result = await _searchService.AdvancedSearchAsync(request, ct);
        return HandleResult(result);
    }
}
