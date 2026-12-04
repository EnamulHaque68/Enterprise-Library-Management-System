using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/v1/member-portal")]
[Authorize]
public class MemberPortalController : BaseApiController
{
    private readonly IMemberPortalService _portalService;
    private readonly ILogger<MemberPortalController> _logger;

    public MemberPortalController(
        IMemberPortalService portalService,
        ILogger<MemberPortalController> logger)
    {
        _portalService = portalService;
        _logger = logger;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(MemberDashboardDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
    {
        var result = await _portalService.GetDashboardAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(MemberProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var result = await _portalService.GetProfileAsync(ct);
        return HandleResult(result);
    }

    [HttpPut("profile")]
    [ProducesResponseType(typeof(MemberProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateMyProfileRequest request, CancellationToken ct)
    {
        var result = await _portalService.UpdateProfileAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("membership")]
    [ProducesResponseType(typeof(MemberMembershipInfoDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMembershipInfo(CancellationToken ct)
    {
        var result = await _portalService.GetMembershipInfoAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("loans/active")]
    [ProducesResponseType(typeof(IReadOnlyList<LoanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveLoans(CancellationToken ct)
    {
        var result = await _portalService.GetActiveLoansAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("loans/history")]
    [ProducesResponseType(typeof(PagedList<LoanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLoanHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await _portalService.GetLoanHistoryAsync(pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("loans/{loanId:guid}")]
    [ProducesResponseType(typeof(LoanDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLoanDetails(Guid loanId, CancellationToken ct)
    {
        var result = await _portalService.GetLoanDetailsAsync(loanId, ct);
        return HandleResult(result);
    }

    [HttpPost("loans/{loanId:guid}/renew")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RequestLoanRenewal(Guid loanId, CancellationToken ct)
    {
        var result = await _portalService.RequestLoanRenewalAsync(loanId, ct);
        return HandleResult(result);
    }

    [HttpGet("reservations/active")]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveReservations(CancellationToken ct)
    {
        var result = await _portalService.GetActiveReservationsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("reservations/history")]
    [ProducesResponseType(typeof(PagedList<ReservationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReservationHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await _portalService.GetReservationHistoryAsync(pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("reservations/{reservationId:guid}")]
    [ProducesResponseType(typeof(ReservationDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReservationDetails(Guid reservationId, CancellationToken ct)
    {
        var result = await _portalService.GetReservationDetailsAsync(reservationId, ct);
        return HandleResult(result);
    }

    [HttpPost("reservations")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateReservation([FromBody] CreateMyReservationRequest request, CancellationToken ct)
    {
        var result = await _portalService.CreateReservationAsync(request, ct);
        return HandleResult(result);
    }

    [HttpPost("reservations/{reservationId:guid}/cancel")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelReservation(Guid reservationId, [FromBody] CancelMyReservationRequest? request, CancellationToken ct)
    {
        var result = await _portalService.CancelReservationAsync(reservationId, request, ct);
        return HandleResult(result);
    }

    [HttpGet("finance/summary")]
    [ProducesResponseType(typeof(MemberFinancialSummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFinancialSummary(CancellationToken ct)
    {
        var result = await _portalService.GetFinancialSummaryAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("finance/fines")]
    [ProducesResponseType(typeof(IReadOnlyList<FineChargeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOutstandingFines(CancellationToken ct)
    {
        var result = await _portalService.GetOutstandingFinesAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("finance/payments")]
    [ProducesResponseType(typeof(PagedList<PaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await _portalService.GetPaymentHistoryAsync(pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpGet("finance/payments/{paymentId:guid}/receipt")]
    [ProducesResponseType(typeof(PaymentReceiptDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReceipt(Guid paymentId, CancellationToken ct)
    {
        var result = await _portalService.GetReceiptAsync(paymentId, ct);
        return HandleResult(result);
    }

    [HttpGet("notifications")]
    [ProducesResponseType(typeof(PagedList<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotifications([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] bool? unreadOnly = null, CancellationToken ct = default)
    {
        var result = await _portalService.GetNotificationsAsync(pageNumber, pageSize, unreadOnly, ct);
        return HandleResult(result);
    }

    [HttpPost("notifications/{notificationId:guid}/read")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkNotificationAsRead(Guid notificationId, CancellationToken ct)
    {
        var result = await _portalService.MarkNotificationAsReadAsync(notificationId, ct);
        return HandleResult(result);
    }

    [HttpPost("notifications/read-all")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllNotificationsAsRead(CancellationToken ct)
    {
        var result = await _portalService.MarkAllNotificationsAsReadAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("notifications/preferences")]
    [ProducesResponseType(typeof(IReadOnlyCollection<NotificationPreferenceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotificationPreferences(CancellationToken ct)
    {
        var result = await _portalService.GetNotificationPreferencesAsync(ct);
        return HandleResult(result);
    }

    [HttpPut("notifications/preferences")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateNotificationPreferences([FromBody] BatchUpdatePreferencesRequest request, CancellationToken ct)
    {
        var result = await _portalService.UpdateNotificationPreferencesAsync(request, ct);
        return HandleResult(result);
    }

    [HttpPost("security/change-password")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var result = await _portalService.ChangePasswordAsync(request, ct);
        return HandleResult(result);
    }
}
