using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class ExportsController : BaseApiController
{
    private readonly IImportExportService _exportService;

    public ExportsController(IImportExportService exportService)
    {
        _exportService = exportService;
    }

    [HttpPost]
    [HasPermission(Permissions.Exports.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateExport([FromBody] CreateExportRequest request, CancellationToken ct)
    {
        var result = await _exportService.CreateExportJobAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Exports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExportJobs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _exportService.GetExportJobsAsync(pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Exports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExportJobById(Guid id, CancellationToken ct)
    {
        var result = await _exportService.GetExportJobByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/download")]
    [HasPermission(Permissions.Exports.Download)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadExportFile(Guid id, CancellationToken ct)
    {
        var result = await _exportService.DownloadExportFileAsync(id, ct);
        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        var file = result.Value;
        return File(file.Stream, file.ContentType, file.OriginalFileName);
    }
}
