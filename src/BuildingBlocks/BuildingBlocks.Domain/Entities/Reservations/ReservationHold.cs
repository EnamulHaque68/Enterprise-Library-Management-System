using LMS.BuildingBlocks.Domain.Entities.Inventory;

namespace LMS.BuildingBlocks.Domain.Entities.Reservations;

public class ReservationHold : BaseTenantEntity
{
    public Guid ReservationId { get; set; }
    public Guid BookCopyId { get; set; }
    public DateTime HoldPlacedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime HoldExpiresAtUtc { get; set; }
    public DateTime? NotifiedAtUtc { get; set; }
    public DateTime? CollectedAtUtc { get; set; }
    public string Status { get; set; } = "Active"; // Active, Collected, Expired, Cancelled
    public string? AllocatedBy { get; set; }
    public string? Notes { get; set; }

    // Navigations
    public Reservation? Reservation { get; set; }
    public BookCopy? BookCopy { get; set; }

    public ReservationHold() : base() { }
    public ReservationHold(Guid tenantId) : base(tenantId) { }
    public ReservationHold(Guid id, Guid tenantId) : base(id, tenantId) { }
}
