using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class ReservationsController : BaseApiController
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpPost]
    [HasPermission(Permissions.Reservations.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request, CancellationToken cancellationToken)
    {
        var result = await _reservationService.CreateReservationAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [HasPermission(Permissions.Reservations.Cancel)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelReservation([FromRoute] Guid id, [FromBody] CancelReservationRequest request, CancellationToken cancellationToken)
    {
        var result = await _reservationService.CancelReservationAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/allocate")]
    [HasPermission(Permissions.Reservations.Allocate)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AllocateCopy([FromRoute] Guid id, [FromBody] AllocateReservationRequest request, CancellationToken cancellationToken)
    {
        var result = await _reservationService.AllocateCopyAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/fulfill")]
    [HasPermission(Permissions.Reservations.Fulfill)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FulfillReservation([FromRoute] Guid id, [FromBody] FulfillReservationRequest request, CancellationToken cancellationToken)
    {
        var result = await _reservationService.FulfillReservationAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReservations([FromQuery] ReservationFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetPagedReservationsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("member/{memberId:guid}")]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByMember([FromRoute] Guid memberId, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetActiveReservationsByMemberAsync(memberId, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("book/{bookId:guid}/queue")]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQueueByBook([FromRoute] Guid bookId, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetQueueByBookIdAsync(bookId, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("ready-for-pickup")]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReadyForPickup([FromQuery] Guid? branchId, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetReadyForPickupAsync(branchId, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("stats")]
    [HasPermission(Permissions.Reservations.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats([FromQuery] Guid? branchId, CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetStatsAsync(branchId, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("process-expired")]
    [HasPermission(Permissions.Reservations.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ProcessExpiredHolds(CancellationToken cancellationToken)
    {
        var result = await _reservationService.ProcessExpiredHoldsAsync(cancellationToken);
        return HandleResult(result);
    }
}
