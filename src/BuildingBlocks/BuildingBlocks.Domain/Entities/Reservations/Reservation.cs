using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;

namespace LMS.BuildingBlocks.Domain.Entities.Reservations;

public class Reservation : BaseTenantEntity
{
    public Guid BookId { get; set; }
    public Guid MemberId { get; set; }
    public Guid BranchId { get; set; }
    public DateTime ReservedDateUtc { get; set; } = DateTime.UtcNow;
    public int QueuePosition { get; set; } = 1;
    public string Status { get; set; } = "Queued"; // Queued, Allocated, ReadyForPickup, Fulfilled, Cancelled, Expired
    public DateTime? ExpiryDateUtc { get; set; }
    public DateTime? PickupDeadlineUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public DateTime? FulfilledAtUtc { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    // Navigations
    public Book? Book { get; set; }
    public Member? Member { get; set; }
    public Branch? Branch { get; set; }
    public ICollection<ReservationHold> Holds { get; set; } = new List<ReservationHold>();

    public Reservation() : base() { }
    public Reservation(Guid tenantId) : base(tenantId) { }
    public Reservation(Guid id, Guid tenantId) : base(id, tenantId) { }
}
