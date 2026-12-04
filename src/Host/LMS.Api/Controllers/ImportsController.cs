using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class ImportsController : BaseApiController
{
    private readonly IImportExportService _importService;

    public ImportsController(IImportExportService importService)
    {
        _importService = importService;
    }

    [HttpPost("upload")]
    [HasPermission(Permissions.Imports.Create)]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10 MB limit
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadImportFile(
        [FromForm] string entityType,
        [FromForm] string conflictPolicy,
        IFormFile file,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { error = "A non-empty file is required for bulk import." });
        }

        await using var stream = file.OpenReadStream();
        var result = await _importService.UploadAndValidateImportAsync(
            entityType,
            conflictPolicy ?? "SkipDuplicates",
            file.FileName,
            stream,
            ct);

        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Imports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetImportJobs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _importService.GetImportJobsAsync(pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Imports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImportJobById(Guid id, CancellationToken ct)
    {
        var result = await _importService.GetImportJobByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/errors")]
    [HasPermission(Permissions.Imports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetImportErrors(Guid id, CancellationToken ct)
    {
        var result = await _importService.GetImportErrorsAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/confirm")]
    [HasPermission(Permissions.Imports.Confirm)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmImport(Guid id, CancellationToken ct)
    {
        var result = await _importService.ConfirmImportAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [HasPermission(Permissions.Imports.Cancel)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelImport(Guid id, CancellationToken ct)
    {
        var result = await _importService.CancelImportAsync(id, ct);
        return HandleResult(result);
    }
}
