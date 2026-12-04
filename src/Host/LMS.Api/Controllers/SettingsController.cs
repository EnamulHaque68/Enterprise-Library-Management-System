using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/settings")]
public class SettingsController : BaseApiController
{
    private readonly ISettingsService _settingsService;

    public SettingsController(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    [HasPermission(Permissions.Settings.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSettings(
        [FromQuery] string? scope,
        [FromQuery] Guid? scopeId,
        CancellationToken ct)
    {
        var result = await _settingsService.GetAllSettingsAsync(scope, scopeId, ct);
        return HandleResult(result);
    }

    [HttpGet("effective")]
    [HasPermission(Permissions.Settings.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEffectiveSettings(
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _settingsService.GetEffectiveSettingsAsync(branchId, ct);
        return HandleResult(result);
    }

    [HttpGet("{category}")]
    [HasPermission(Permissions.Settings.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSettingsByCategory(
        string category,
        [FromQuery] string? scope,
        [FromQuery] Guid? scopeId,
        CancellationToken ct)
    {
        var result = await _settingsService.GetSettingsByCategoryAsync(category, scope, scopeId, ct);
        return HandleResult(result);
    }

    [HttpPut("{category}")]
    [HasPermission(Permissions.Settings.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSettings(
        string category,
        [FromBody] BatchUpdateSettingsRequest request,
        [FromQuery] string? scope,
        [FromQuery] Guid? scopeId,
        CancellationToken ct)
    {
        request.Category = category;
        var result = await _settingsService.UpdateSettingsAsync(request, scope, scopeId, ct);
        return HandleResult(result);
    }

    [HttpPost("{category}/reset")]
    [HasPermission(Permissions.Settings.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetCategoryToDefaults(
        string category,
        [FromQuery] string? scope,
        [FromQuery] Guid? scopeId,
        CancellationToken ct)
    {
        var result = await _settingsService.ResetCategoryToDefaultsAsync(category, scope, scopeId, ct);
        return HandleResult(result);
    }
}
