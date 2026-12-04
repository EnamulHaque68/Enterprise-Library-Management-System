using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Members;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class EventRegistration : BaseTenantEntity
{
    public Guid LibraryEventId { get; set; }
    public Guid MemberId { get; set; }
    public DateTime RegistrationDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Registered"; // Registered, Waitlisted, Attended, Absent, Cancelled

    public DateTime? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime? AttendedAtUtc { get; set; }
    public string? Notes { get; set; }

    public byte[]? RowVersion { get; set; }

    public LibraryEvent? LibraryEvent { get; set; }
    public Member? Member { get; set; }

    public EventRegistration() : base() { }
    public EventRegistration(Guid tenantId) : base(tenantId) { }
    public EventRegistration(Guid id, Guid tenantId) : base(id, tenantId) { }
}
