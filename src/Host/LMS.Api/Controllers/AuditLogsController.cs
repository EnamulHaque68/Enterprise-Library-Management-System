using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/audit-logs")]
public class AuditLogsController : BaseApiController
{
    private readonly IAuditService _auditService;

    public AuditLogsController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    [HttpGet]
    [HasPermission(Permissions.AuditLogs.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAuditLogs([FromQuery] AuditFilterRequest request, CancellationToken ct)
    {
        var result = await _auditService.GetAuditLogsAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.AuditLogs.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAuditLogById(Guid id, CancellationToken ct)
    {
        var result = await _auditService.GetAuditLogByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("user-activity/{userId:guid}")]
    [HasPermission(Permissions.AuditLogs.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUserActivity(Guid userId, CancellationToken ct = default)
    {
        var result = await _auditService.GetUserActivitySummaryAsync(userId, ct);
        return HandleResult(result);
    }

    [HttpGet("entity-activity/{entityType}/{entityId}")]
    [HasPermission(Permissions.AuditLogs.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEntityActivity(string entityType, string entityId, CancellationToken ct = default)
    {
        var result = await _auditService.GetEntityActivityHistoryAsync(entityType, entityId, ct);
        return HandleResult(result);
    }

    [HttpPost("export")]
    [HasPermission(Permissions.AuditLogs.Export)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportAuditLogs([FromBody] AuditFilterRequest request, CancellationToken ct)
    {
        var result = await _auditService.ExportAuditLogsToCsvAsync(request, ct);
        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        var fileName = $"audit_logs_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
        return File(result.Value, "text/csv", fileName);
    }
}
