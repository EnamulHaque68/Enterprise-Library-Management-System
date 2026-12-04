namespace LMS.BuildingBlocks.Contracts.Reservations;

public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookIsbn { get; set; }
    public string? BookCoverImageUrl { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public DateTime ReservedDateUtc { get; set; }
    public int QueuePosition { get; set; }
    public string Status { get; set; } = "Queued"; // Queued, Allocated, ReadyForPickup, Fulfilled, Cancelled, Expired
    public DateTime? ExpiryDateUtc { get; set; }
    public DateTime? PickupDeadlineUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public DateTime? FulfilledAtUtc { get; set; }
    public string? Notes { get; set; }
    public Guid? AllocatedBookCopyId { get; set; }
    public string? AllocatedCopyBarcode { get; set; }
    public DateTime? HoldExpiresAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class ReservationDetailDto : ReservationDto
{
    public IReadOnlyList<ReservationHoldDto> Holds { get; set; } = new List<ReservationHoldDto>();
}

public class ReservationHoldDto
{
    public Guid Id { get; set; }
    public Guid ReservationId { get; set; }
    public Guid BookCopyId { get; set; }
    public string CopyBarcode { get; set; } = string.Empty;
    public DateTime HoldPlacedAtUtc { get; set; }
    public DateTime HoldExpiresAtUtc { get; set; }
    public DateTime? NotifiedAtUtc { get; set; }
    public DateTime? CollectedAtUtc { get; set; }
    public string Status { get; set; } = "Active"; // Active, Collected, Expired, Cancelled
    public string? AllocatedBy { get; set; }
    public string? Notes { get; set; }
}

public class CreateReservationRequest
{
    public Guid BookId { get; set; }
    public Guid? MemberId { get; set; }
    public string? MemberBarcodeOrNumber { get; set; }
    public Guid? BranchId { get; set; }
    public string? Notes { get; set; }
}

public class CancelReservationRequest
{
    public string Reason { get; set; } = "Cancelled by patron request";
}

public class AllocateReservationRequest
{
    public Guid? BookCopyId { get; set; }
    public string? CopyBarcode { get; set; }
    public int HoldDurationDays { get; set; } = 3;
    public string? Notes { get; set; }
}

public class FulfillReservationRequest
{
    public DateTime? DueDateOverride { get; set; }
    public string? Notes { get; set; }
}

public class ReservationFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? BookId { get; set; }
    public Guid? MemberId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public bool? ActiveOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ReservationQueueSummaryDto
{
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookIsbn { get; set; }
    public int TotalWaitingInQueue { get; set; }
    public int TotalAllocated { get; set; }
    public IReadOnlyList<ReservationDto> WaitingReservations { get; set; } = new List<ReservationDto>();
}

public class ReservationStatsDto
{
    public int TotalQueued { get; set; }
    public int TotalReadyForPickup { get; set; }
    public int TotalFulfilledToday { get; set; }
    public int TotalCancelled { get; set; }
    public int TotalExpired { get; set; }
}
