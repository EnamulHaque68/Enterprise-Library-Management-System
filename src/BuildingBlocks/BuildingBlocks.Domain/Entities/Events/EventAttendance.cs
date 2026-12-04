using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Members;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class EventAttendance : BaseTenantEntity
{
    public Guid LibraryEventId { get; set; }
    public Guid? EventRegistrationId { get; set; }
    public Guid MemberId { get; set; }
    public Guid? MarkedByUserId { get; set; }
    public DateTime AttendanceTimeUtc { get; set; } = DateTime.UtcNow;
    public bool IsPresent { get; set; } = true;
    public string? Notes { get; set; }

    public LibraryEvent? LibraryEvent { get; set; }
    public EventRegistration? EventRegistration { get; set; }
    public Member? Member { get; set; }

    public EventAttendance() : base() { }
    public EventAttendance(Guid tenantId) : base(tenantId) { }
    public EventAttendance(Guid id, Guid tenantId) : base(id, tenantId) { }
}
