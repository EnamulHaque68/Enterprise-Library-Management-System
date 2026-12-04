using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Route("api/v1/user-invitations")]
[Route("api/v1/userinvitations")]
public class UserInvitationsController : BaseApiController
{
    private readonly IUserInvitationService _invitationService;

    public UserInvitationsController(IUserInvitationService invitationService)
    {
        _invitationService = invitationService;
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Invitations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvitations(CancellationToken cancellationToken)
    {
        var result = await _invitationService.GetInvitationsAsync(cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [HasPermission(Permissions.Invitations.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationRequest request, CancellationToken cancellationToken)
    {
        var result = await _invitationService.CreateInvitationAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPost("accept")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request, CancellationToken cancellationToken)
    {
        var result = await _invitationService.AcceptInvitationAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/revoke")]
    [Authorize]
    [HasPermission(Permissions.Invitations.Revoke)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RevokeInvitation([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _invitationService.RevokeInvitationAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
