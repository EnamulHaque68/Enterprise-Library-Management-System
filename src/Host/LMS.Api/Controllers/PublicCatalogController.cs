using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/v1/public/catalog")]
[AllowAnonymous]
public class PublicCatalogController : ControllerBase
{
    private readonly IPublicOpacService _opacService;
    private readonly ILogger<PublicCatalogController> _logger;

    public PublicCatalogController(
        IPublicOpacService opacService,
        ILogger<PublicCatalogController> logger)
    {
        _opacService = opacService;
        _logger = logger;
    }

    [HttpGet("home")]
    [ProducesResponseType(typeof(PublicCatalogHomeDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHome(CancellationToken ct)
    {
        var result = await _opacService.GetOpacHomeAsync(ct);
        return Ok(result);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(PagedList<PublicBookSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] PublicCatalogSearchRequest request, CancellationToken ct)
    {
        var result = await _opacService.SearchCatalogAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("books/{id:guid}")]
    [ProducesResponseType(typeof(PublicBookDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBookDetails(Guid id, CancellationToken ct)
    {
        var result = await _opacService.GetBookDetailsAsync(id, ct);
        if (result == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Book Not Found",
                Detail = $"Book with ID '{id}' was not found or is not publicly available."
            });
        }
        return Ok(result);
    }

    [HttpGet("authors/{id:guid}")]
    [ProducesResponseType(typeof(PublicAuthorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAuthorDetails(Guid id, CancellationToken ct)
    {
        var result = await _opacService.GetAuthorDetailsAsync(id, ct);
        if (result == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Author Not Found",
                Detail = $"Author with ID '{id}' was not found or is not active."
            });
        }
        return Ok(result);
    }

    [HttpGet("publishers/{id:guid}")]
    [ProducesResponseType(typeof(PublicPublisherDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPublisherDetails(Guid id, CancellationToken ct)
    {
        var result = await _opacService.GetPublisherDetailsAsync(id, ct);
        if (result == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Publisher Not Found",
                Detail = $"Publisher with ID '{id}' was not found or is not active."
            });
        }
        return Ok(result);
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyCollection<PublicCategorySummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
    {
        var result = await _opacService.GetCategoriesAsync(ct);
        return Ok(result);
    }

    [HttpGet("libraries")]
    [ProducesResponseType(typeof(IReadOnlyCollection<PublicLibrarySummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLibraries(CancellationToken ct)
    {
        var result = await _opacService.GetLibrariesAsync(ct);
        return Ok(result);
    }
}
