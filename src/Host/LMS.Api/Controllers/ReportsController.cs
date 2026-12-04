using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class ReportsController : BaseApiController
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("catalogue")]
    [HasPermission(Permissions.Reports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReportCatalogue(CancellationToken ct)
    {
        var result = await _reportService.GetReportCatalogueAsync(ct);
        return HandleResult(result);
    }

    [HttpPost("generate")]
    [HasPermission(Permissions.Reports.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateReport([FromBody] ReportFilterRequest request, CancellationToken ct)
    {
        var result = await _reportService.GenerateReportAsync(request, ct);
        return HandleResult(result);
    }

    [HttpPost("export")]
    [HasPermission(Permissions.Reports.Export)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportReport([FromBody] ReportFilterRequest request, CancellationToken ct)
    {
        var result = await _reportService.ExportReportToCsvAsync(request, ct);
        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        return File(result.Value.FileBytes, result.Value.ContentType, result.Value.FileName);
    }
}
