using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Dashboards;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class DashboardsController : BaseApiController
{
    private readonly IDashboardService _dashboardService;

    public DashboardsController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("platform")]
    [HasPermission(Permissions.Dashboards.Platform)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPlatformAdminDashboard(CancellationToken ct)
    {
        var result = await _dashboardService.GetPlatformAdminDashboardAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("institution")]
    [HasPermission(Permissions.Dashboards.Institution)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInstitutionAdminDashboard([FromQuery] Guid? branchId, CancellationToken ct)
    {
        var result = await _dashboardService.GetInstitutionAdminDashboardAsync(branchId, ct);
        return HandleResult(result);
    }

    [HttpGet("librarian")]
    [HasPermission(Permissions.Dashboards.Branch)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLibrarianDashboard([FromQuery] Guid? branchId, CancellationToken ct)
    {
        var result = await _dashboardService.GetLibrarianDashboardAsync(branchId, ct);
        return HandleResult(result);
    }
}
