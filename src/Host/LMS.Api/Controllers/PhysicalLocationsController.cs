using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/physical-locations")]
[Route("api/v1/physicallocations")]
public class PhysicalLocationsController : BaseApiController
{
    private readonly IPhysicalLocationService _locationService;

    public PhysicalLocationsController(IPhysicalLocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    [HasPermission(Permissions.PhysicalLocations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLocations([FromQuery] PhysicalLocationFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetLocationsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.PhysicalLocations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/copies")]
    [HasPermission(Permissions.PhysicalLocations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCopiesAtLocation([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetCopiesAtLocationAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.PhysicalLocations.Manage)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateLocation([FromBody] CreatePhysicalLocationRequest request, CancellationToken cancellationToken)
    {
        var result = await _locationService.CreateLocationAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.PhysicalLocations.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateLocation([FromRoute] Guid id, [FromBody] UpdatePhysicalLocationRequest request, CancellationToken cancellationToken)
    {
        var result = await _locationService.UpdateLocationAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.PhysicalLocations.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteLocation([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _locationService.DeleteLocationAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
