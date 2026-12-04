using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Analytics;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class AnalyticsController : BaseApiController
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("comprehensive")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComprehensiveAnalytics(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _analyticsService.GetComprehensiveAnalyticsAsync(fromDate, toDate, branchId, ct);
        return HandleResult(result);
    }

    [HttpGet("circulation")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCirculationAnalytics(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _analyticsService.GetCirculationAnalyticsAsync(fromDate, toDate, branchId, ct);
        return HandleResult(result);
    }

    [HttpGet("catalog")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalogAnalytics([FromQuery] Guid? branchId, CancellationToken ct)
    {
        var result = await _analyticsService.GetCatalogAnalyticsAsync(branchId, ct);
        return HandleResult(result);
    }

    [HttpGet("members")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMemberAnalytics(CancellationToken ct)
    {
        var result = await _analyticsService.GetMemberAnalyticsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("financial")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFinancialAnalytics(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken ct)
    {
        var result = await _analyticsService.GetFinancialAnalyticsAsync(fromDate, toDate, ct);
        return HandleResult(result);
    }

    [HttpGet("digital-events")]
    [HasPermission(Permissions.Analytics.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDigitalAndEventsAnalytics(CancellationToken ct)
    {
        var result = await _analyticsService.GetDigitalAndEventsAnalyticsAsync(ct);
        return HandleResult(result);
    }
}
