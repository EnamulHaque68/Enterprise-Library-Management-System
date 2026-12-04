using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Digital;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/digital-resources")]
[Route("api/v1/digitalresources")]
public class DigitalResourcesController : BaseApiController
{
    private readonly IDigitalLibraryService _digitalLibraryService;

    public DigitalResourcesController(IDigitalLibraryService digitalLibraryService)
    {
        _digitalLibraryService = digitalLibraryService;
    }

    [HttpGet]
    [HasPermission(Permissions.Digital.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetResources([FromQuery] DigitalResourceFilterRequest request, CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetPagedResourcesAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("stats")]
    [HasPermission(Permissions.Digital.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetStatsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("access-logs")]
    [HasPermission(Permissions.Digital.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccessLogs(
        [FromQuery] Guid? resourceId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _digitalLibraryService.GetAccessLogsAsync(resourceId, pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("public")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublicResources([FromQuery] DigitalResourceFilterRequest request, CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetPublicResourcesAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("member-catalog")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMemberCatalog([FromQuery] DigitalResourceFilterRequest request, CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetMemberAccessibleResourcesAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Digital.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetResourceById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Digital.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateResource([FromBody] CreateDigitalResourceRequest request, CancellationToken ct)
    {
        var result = await _digitalLibraryService.CreateResourceAsync(request, ct);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetResourceById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Digital.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateResource([FromRoute] Guid id, [FromBody] UpdateDigitalResourceRequest request, CancellationToken ct)
    {
        var result = await _digitalLibraryService.UpdateResourceAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Digital.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteResource([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.DeleteResourceAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/upload")]
    [HasPermission(Permissions.Digital.Upload)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadFile([FromRoute] Guid id, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = "A valid file is required."
            });
        }

        using var stream = file.OpenReadStream();
        var result = await _digitalLibraryService.UploadFileAsync(id, file.FileName, file.ContentType, stream, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/publish")]
    [HasPermission(Permissions.Digital.Publish)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Publish([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.PublishResourceAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/unpublish")]
    [HasPermission(Permissions.Digital.Publish)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unpublish([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.UnpublishResourceAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/archive")]
    [HasPermission(Permissions.Digital.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.ArchiveResourceAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/view")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ViewContent([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.GetResourceContentForViewAsync(id, ct);
        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        var file = result.Value;
        Response.Headers.Append("Content-Disposition", $"inline; filename=\"{file.OriginalFileName}\"");
        return File(file.Stream, file.ContentType, enableRangeProcessing: true);
    }

    [HttpGet("{id:guid}/download")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadContent([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _digitalLibraryService.DownloadResourceAsync(id, ct);
        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        var file = result.Value;
        return File(file.Stream, file.ContentType, file.OriginalFileName, enableRangeProcessing: true);
    }
}
