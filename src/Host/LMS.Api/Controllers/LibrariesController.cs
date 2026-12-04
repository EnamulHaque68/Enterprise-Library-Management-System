using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class LibrariesController : BaseApiController
{
    private readonly ILibraryService _libraryService;

    public LibrariesController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpGet]
    [HasPermission(Permissions.Libraries.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLibraries([FromQuery] LibraryFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _libraryService.GetLibrariesAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Libraries.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLibraryById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _libraryService.GetLibraryByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Libraries.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateLibrary([FromBody] CreateLibraryRequest request, CancellationToken cancellationToken)
    {
        var result = await _libraryService.CreateLibraryAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetLibraryById), new { id = result.Value.Id }, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Libraries.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateLibrary([FromRoute] Guid id, [FromBody] UpdateLibraryRequest request, CancellationToken cancellationToken)
    {
        var result = await _libraryService.UpdateLibraryAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission(Permissions.Libraries.ManageStatus)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateLibraryStatus([FromRoute] Guid id, [FromBody] UpdateLibraryStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _libraryService.UpdateLibraryStatusAsync(id, request.Status, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Libraries.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteLibrary([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _libraryService.DeleteLibraryAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/branches")]
    [HasPermission(Permissions.Branches.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLibraryBranches([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _libraryService.GetLibraryBranchesAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
