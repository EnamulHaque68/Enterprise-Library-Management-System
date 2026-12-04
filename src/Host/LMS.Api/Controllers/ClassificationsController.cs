using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class ClassificationsController : BaseApiController
{
    private readonly IClassificationService _classificationService;

    public ClassificationsController(IClassificationService classificationService)
    {
        _classificationService = classificationService;
    }

    [HttpGet]
    [HasPermission(Permissions.Classifications.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClassifications([FromQuery] ClassificationFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _classificationService.GetClassificationsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Classifications.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClassificationById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _classificationService.GetClassificationByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Classifications.Manage)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateClassification([FromBody] CreateClassificationRequest request, CancellationToken cancellationToken)
    {
        var result = await _classificationService.CreateClassificationAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetClassificationById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Classifications.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClassification([FromRoute] Guid id, [FromBody] UpdateClassificationRequest request, CancellationToken cancellationToken)
    {
        var result = await _classificationService.UpdateClassificationAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Classifications.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteClassification([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _classificationService.DeleteClassificationAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
