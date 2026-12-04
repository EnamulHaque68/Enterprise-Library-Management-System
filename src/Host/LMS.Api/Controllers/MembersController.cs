using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class MembersController : BaseApiController
{
    private readonly IMemberService _memberService;
    private readonly ILibraryCardService _cardService;
    private readonly IMembershipLifecycleService _lifecycleService;

    public MembersController(
        IMemberService memberService,
        ILibraryCardService cardService,
        IMembershipLifecycleService lifecycleService)
    {
        _memberService = memberService;
        _cardService = cardService;
        _lifecycleService = lifecycleService;
    }

    [HttpGet]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMembers([FromQuery] MemberFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _memberService.GetPagedMembersAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _memberService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-number/{membershipNumber}")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByMembershipNumber([FromRoute] string membershipNumber, CancellationToken cancellationToken)
    {
        var result = await _memberService.GetByMembershipNumberAsync(membershipNumber, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-barcode/{barcode}")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByBarcode([FromRoute] string barcode, CancellationToken cancellationToken)
    {
        var result = await _memberService.GetByBarcodeAsync(barcode, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/eligibility")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ValidateEligibility([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _memberService.ValidateEligibilityAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/cards")]
    [HasPermission(Permissions.LibraryCards.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMemberCards([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _cardService.GetCardsByMemberIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/renewals")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRenewalHistory([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _lifecycleService.GetRenewalHistoryAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/status-history")]
    [HasPermission(Permissions.Members.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatusHistory([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _lifecycleService.GetStatusHistoryAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Members.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateMember([FromBody] CreateMemberRequest request, CancellationToken cancellationToken)
    {
        var result = await _memberService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Members.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMember([FromRoute] Guid id, [FromBody] UpdateMemberRequest request, CancellationToken cancellationToken)
    {
        var result = await _memberService.UpdateAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission(Permissions.Members.ManageStatus)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus([FromRoute] Guid id, [FromBody] ChangeMemberStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _memberService.ChangeStatusAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/link-user")]
    [HasPermission(Permissions.Members.LinkUser)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> LinkUserAccount([FromRoute] Guid id, [FromBody] LinkUserAccountRequest request, CancellationToken cancellationToken)
    {
        var result = await _memberService.LinkUserAccountAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}/unlink-user")]
    [HasPermission(Permissions.Members.LinkUser)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnlinkUserAccount([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _memberService.UnlinkUserAccountAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/renew")]
    [HasPermission(Permissions.Memberships.Renew)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RenewMembership([FromRoute] Guid id, [FromBody] RenewMembershipRequest request, CancellationToken cancellationToken)
    {
        var result = await _lifecycleService.RenewMembershipAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Members.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMember([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _memberService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
