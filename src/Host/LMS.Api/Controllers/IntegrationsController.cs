using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Integrations;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class IntegrationsController : BaseApiController
{
    private readonly IIntegrationService _integrationService;

    public IntegrationsController(IIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    [HttpGet]
    [HasPermission(Permissions.Integrations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConfigurations(CancellationToken ct)
    {
        var result = await _integrationService.GetConfigurationsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Integrations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfigurationById(Guid id, CancellationToken ct)
    {
        var result = await _integrationService.GetConfigurationByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Integrations.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateConfiguration(
        Guid id,
        [FromBody] UpdateIntegrationConfigRequest request,
        CancellationToken ct)
    {
        var result = await _integrationService.UpdateConfigurationAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/test")]
    [HasPermission(Permissions.Integrations.Execute)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestIntegration(Guid id, CancellationToken ct)
    {
        var result = await _integrationService.TestIntegrationAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("logs")]
    [HasPermission(Permissions.Integrations.ViewLogs)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExecutionLogs(
        [FromQuery] Guid? configurationId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var result = await _integrationService.GetExecutionLogsAsync(configurationId, pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("metadata/lookup")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> LookupBookMetadata([FromQuery] string isbn, CancellationToken ct)
    {
        var result = await _integrationService.LookupBookMetadataByIsbnAsync(isbn, ct);
        return HandleResult(result);
    }

    [HttpPost("webhooks/test")]
    [HasPermission(Permissions.Integrations.Execute)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TestWebhookDispatch([FromBody] object eventData, CancellationToken ct)
    {
        var result = await _integrationService.DispatchWebhookAsync("TestEvent", eventData, ct);
        return HandleResult(result);
    }
}
