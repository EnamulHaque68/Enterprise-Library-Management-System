using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Reservations;

namespace LMS.BuildingBlocks.Contracts.Members;

public interface IMemberPortalService
{
    Task<Result<MemberDashboardDto>> GetDashboardAsync(CancellationToken ct = default);
    Task<Result<MemberProfileDto>> GetProfileAsync(CancellationToken ct = default);
    Task<Result<MemberProfileDto>> UpdateProfileAsync(UpdateMyProfileRequest request, CancellationToken ct = default);
    Task<Result<MemberMembershipInfoDto>> GetMembershipInfoAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<LoanDto>>> GetActiveLoansAsync(CancellationToken ct = default);
    Task<Result<PagedList<LoanDto>>> GetLoanHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default);
    Task<Result<LoanDetailDto>> GetLoanDetailsAsync(Guid loanId, CancellationToken ct = default);
    Task<Result<LoanDto>> RequestLoanRenewalAsync(Guid loanId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ReservationDto>>> GetActiveReservationsAsync(CancellationToken ct = default);
    Task<Result<PagedList<ReservationDto>>> GetReservationHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default);
    Task<Result<ReservationDetailDto>> GetReservationDetailsAsync(Guid reservationId, CancellationToken ct = default);
    Task<Result<ReservationDto>> CancelReservationAsync(Guid reservationId, CancelMyReservationRequest? request = null, CancellationToken ct = default);
    Task<Result<ReservationDto>> CreateReservationAsync(CreateMyReservationRequest request, CancellationToken ct = default);
    Task<Result<MemberFinancialSummaryDto>> GetFinancialSummaryAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<FineChargeDto>>> GetOutstandingFinesAsync(CancellationToken ct = default);
    Task<Result<PagedList<PaymentDto>>> GetPaymentHistoryAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default);
    Task<Result<PaymentReceiptDto>> GetReceiptAsync(Guid paymentId, CancellationToken ct = default);
    Task<Result<PagedList<NotificationDto>>> GetNotificationsAsync(int pageNumber = 1, int pageSize = 20, bool? unreadOnly = null, CancellationToken ct = default);
    Task<Result<bool>> MarkNotificationAsReadAsync(Guid notificationId, CancellationToken ct = default);
    Task<Result<int>> MarkAllNotificationsAsReadAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyCollection<NotificationPreferenceDto>>> GetNotificationPreferencesAsync(CancellationToken ct = default);
    Task<Result<bool>> UpdateNotificationPreferencesAsync(BatchUpdatePreferencesRequest request, CancellationToken ct = default);
    Task<Result<bool>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
