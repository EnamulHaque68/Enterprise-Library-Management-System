using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/platform-admin")]
public class PlatformAdminController : BaseApiController
{
    private readonly IPlatformAdminService _platformAdminService;

    public PlatformAdminController(IPlatformAdminService platformAdminService)
    {
        _platformAdminService = platformAdminService;
    }

    [HttpGet("tenants")]
    [HasPermission(Permissions.Platform.Tenants)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTenants(CancellationToken ct)
    {
        var result = await _platformAdminService.GetAllTenantsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("tenants/{tenantId:guid}")]
    [HasPermission(Permissions.Platform.Tenants)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTenantById(Guid tenantId, CancellationToken ct)
    {
        var result = await _platformAdminService.GetTenantByIdAsync(tenantId, ct);
        return HandleResult(result);
    }

    [HttpPut("tenants/{tenantId:guid}/status")]
    [HasPermission(Permissions.Platform.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTenantStatus(
        Guid tenantId,
        [FromBody] UpdateTenantStatusRequest request,
        CancellationToken ct)
    {
        var result = await _platformAdminService.UpdateTenantStatusAsync(tenantId, request, ct);
        return HandleResult(result);
    }

    [HttpGet("diagnostics")]
    [HasPermission(Permissions.Platform.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSystemDiagnostics(CancellationToken ct)
    {
        var result = await _platformAdminService.GetSystemDiagnosticsAsync(ct);
        return HandleResult(result);
    }
}
