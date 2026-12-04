using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class InstitutionsController : BaseApiController
{
    private readonly IInstitutionService _institutionService;

    public InstitutionsController(IInstitutionService institutionService)
    {
        _institutionService = institutionService;
    }

    [HttpGet]
    [HasPermission(Permissions.Institutions.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInstitutions([FromQuery] InstitutionFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _institutionService.GetInstitutionsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Institutions.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInstitutionById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _institutionService.GetInstitutionByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Institutions.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateInstitution([FromBody] CreateInstitutionRequest request, CancellationToken cancellationToken)
    {
        var result = await _institutionService.CreateInstitutionAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetInstitutionById), new { id = result.Value.Id }, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Institutions.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateInstitution([FromRoute] Guid id, [FromBody] UpdateInstitutionRequest request, CancellationToken cancellationToken)
    {
        var result = await _institutionService.UpdateInstitutionAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission(Permissions.Institutions.ManageStatus)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateInstitutionStatus([FromRoute] Guid id, [FromBody] UpdateInstitutionStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _institutionService.UpdateInstitutionStatusAsync(id, request.Status, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Institutions.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteInstitution([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _institutionService.DeleteInstitutionAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/libraries")]
    [HasPermission(Permissions.Libraries.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInstitutionLibraries([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _institutionService.GetInstitutionLibrariesAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
