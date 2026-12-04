using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/membership-types")]
[Route("api/v1/membershiptypes")]
public class MembershipTypesController : BaseApiController
{
    private readonly IMembershipTypeService _typeService;

    public MembershipTypesController(IMembershipTypeService typeService)
    {
        _typeService = typeService;
    }

    [HttpGet]
    [HasPermission(Permissions.MembershipTypes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMembershipTypes([FromQuery] bool includeInactive, CancellationToken cancellationToken)
    {
        var result = await _typeService.GetMembershipTypesAsync(includeInactive, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.MembershipTypes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _typeService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.MembershipTypes.Manage)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateMembershipType([FromBody] CreateMembershipTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _typeService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.MembershipTypes.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMembershipType([FromRoute] Guid id, [FromBody] UpdateMembershipTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _typeService.UpdateAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/toggle-status")]
    [HasPermission(Permissions.MembershipTypes.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleStatus([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _typeService.ToggleStatusAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
