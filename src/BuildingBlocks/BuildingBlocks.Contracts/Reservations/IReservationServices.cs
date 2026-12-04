using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Circulation;

namespace LMS.BuildingBlocks.Contracts.Reservations;

public interface IReservationService
{
    Task<Result<ReservationDto>> CreateReservationAsync(CreateReservationRequest request, CancellationToken ct = default);
    Task<Result<ReservationDto>> CancelReservationAsync(Guid reservationId, CancelReservationRequest request, CancellationToken ct = default);
    Task<Result<ReservationDto>> AllocateCopyAsync(Guid reservationId, AllocateReservationRequest request, CancellationToken ct = default);
    Task<Result<ReservationDto?>> AutoAllocateAvailableCopyAsync(Guid bookCopyId, CancellationToken ct = default);
    Task<Result<LoanDto>> FulfillReservationAsync(Guid reservationId, FulfillReservationRequest request, CancellationToken ct = default);
    Task<Result<ReservationDetailDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<ReservationDto>>> GetPagedReservationsAsync(ReservationFilterRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ReservationDto>>> GetActiveReservationsByMemberAsync(Guid memberId, CancellationToken ct = default);
    Task<Result<ReservationQueueSummaryDto>> GetQueueByBookIdAsync(Guid bookId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ReservationDto>>> GetReadyForPickupAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<int>> ProcessExpiredHoldsAsync(CancellationToken ct = default);
    Task<Result<ReservationStatsDto>> GetStatsAsync(Guid? branchId = null, CancellationToken ct = default);
}
