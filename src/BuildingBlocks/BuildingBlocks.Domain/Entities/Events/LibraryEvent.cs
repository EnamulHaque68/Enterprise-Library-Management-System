using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Library;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class LibraryEvent : BaseTenantEntity
{
    public Guid BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General"; // BookClub, Workshop, AuthorTalk, Storytime, Lecture, Seminar, ReadingProgram, General
    public string EventType { get; set; } = "InPerson"; // InPerson, Virtual, Hybrid
    public string? Venue { get; set; }
    public string? BannerImageUrl { get; set; }
    public string? OrganizerName { get; set; }

    public DateTime StartDateTimeUtc { get; set; }
    public DateTime EndDateTimeUtc { get; set; }
    public DateTime? RegistrationOpenDateUtc { get; set; }
    public DateTime? RegistrationCloseDateUtc { get; set; }

    public int MaxCapacity { get; set; } = 50;
    public int CurrentRegisteredCount { get; set; }
    public int CurrentAttendedCount { get; set; }

    public string Status { get; set; } = "Draft"; // Draft, Published, Cancelled, Completed, Archived
    public bool IsPublished => Status == "Published";
    public bool IsPublic { get; set; } = true;
    public bool IsRegistrationRequired { get; set; } = true;
    public bool AllowWaitlist { get; set; } = true;

    public string? EligibilityNotes { get; set; }
    public string? AllowedMembershipTypeIds { get; set; }

    public byte[]? RowVersion { get; set; }

    public Branch? Branch { get; set; }
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public ICollection<EventAttendance> AttendanceRecords { get; set; } = new List<EventAttendance>();

    public LibraryEvent() : base() { }
    public LibraryEvent(Guid tenantId) : base(tenantId) { }
    public LibraryEvent(Guid id, Guid tenantId) : base(id, tenantId) { }
}
