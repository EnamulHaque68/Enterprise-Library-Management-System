namespace LMS.BuildingBlocks.Contracts.Events;

public class LibraryEventDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BranchId { get; set; }
    public string? BranchName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
    public string EventType { get; set; } = "InPerson";
    public string? Venue { get; set; }
    public string? BannerImageUrl { get; set; }
    public string? OrganizerName { get; set; }

    public DateTime StartDateTimeUtc { get; set; }
    public DateTime EndDateTimeUtc { get; set; }
    public DateTime? RegistrationOpenDateUtc { get; set; }
    public DateTime? RegistrationCloseDateUtc { get; set; }

    public int MaxCapacity { get; set; }
    public int CurrentRegisteredCount { get; set; }
    public int CurrentAttendedCount { get; set; }
    public int AvailableSpots => Math.Max(0, MaxCapacity - CurrentRegisteredCount);
    public bool IsFull => CurrentRegisteredCount >= MaxCapacity;

    public string Status { get; set; } = "Draft";
    public bool IsPublished { get; set; }
    public bool IsPublic { get; set; }
    public bool IsRegistrationRequired { get; set; }
    public bool AllowWaitlist { get; set; }

    public string? EligibilityNotes { get; set; }
    public string? AllowedMembershipTypeIds { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class LibraryEventDetailDto : LibraryEventDto
{
    public decimal AttendanceRatePercentage => CurrentRegisteredCount > 0
        ? Math.Round((decimal)CurrentAttendedCount / CurrentRegisteredCount * 100m, 1)
        : 0m;
    public List<EventRegistrationDto> RecentRegistrations { get; set; } = new();
}

public class CreateLibraryEventRequest
{
    public Guid BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
    public string EventType { get; set; } = "InPerson";
    public string? Venue { get; set; }
    public string? BannerImageUrl { get; set; }
    public string? OrganizerName { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
    public DateTime EndDateTimeUtc { get; set; }
    public DateTime? RegistrationOpenDateUtc { get; set; }
    public DateTime? RegistrationCloseDateUtc { get; set; }
    public int MaxCapacity { get; set; } = 50;
    public bool IsPublic { get; set; } = true;
    public bool IsRegistrationRequired { get; set; } = true;
    public bool AllowWaitlist { get; set; } = true;
    public string? EligibilityNotes { get; set; }
    public string? AllowedMembershipTypeIds { get; set; }
}

public class UpdateLibraryEventRequest : CreateLibraryEventRequest
{
}

public class LibraryEventFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? BranchId { get; set; }
    public string? Category { get; set; }
    public string? EventType { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDateUtc { get; set; }
    public DateTime? ToDateUtc { get; set; }
    public bool? PublicOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class EventRegistrationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid LibraryEventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public DateTime EventStartDateUtc { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public DateTime RegistrationDateUtc { get; set; }
    public string Status { get; set; } = "Registered";
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? AttendedAtUtc { get; set; }
    public string? Notes { get; set; }
}

public class RegisterForEventRequest
{
    public Guid LibraryEventId { get; set; }
    public Guid? MemberId { get; set; } // If called from staff; if called from portal, resolved from token
    public string? Notes { get; set; }
}

public class CancelEventRegistrationRequest
{
    public string? CancellationReason { get; set; }
}

public class EventAttendanceDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid LibraryEventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public Guid? EventRegistrationId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public DateTime AttendanceTimeUtc { get; set; }
    public bool IsPresent { get; set; }
    public string? Notes { get; set; }
}

public class MarkAttendanceRequest
{
    public Guid MemberId { get; set; }
    public Guid? EventRegistrationId { get; set; }
    public bool IsPresent { get; set; } = true;
    public string? Notes { get; set; }
}

public class ReadingProgramDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string GoalType { get; set; } = "BooksCount"; // BooksCount, PagesCount, MinutesRead, Custom
    public int TargetGoal { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Active, Completed, Archived
    public bool IsActive { get; set; }
    public int EnrolledMembersCount { get; set; }
    public int CompletedMembersCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class ReadingProgramDetailDto : ReadingProgramDto
{
    public decimal CompletionRatePercentage => EnrolledMembersCount > 0
        ? Math.Round((decimal)CompletedMembersCount / EnrolledMembersCount * 100m, 1)
        : 0m;
    public List<ReadingProgramEnrollmentDto> RecentEnrollments { get; set; } = new();
}

public class CreateReadingProgramRequest
{
    public Guid? BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string GoalType { get; set; } = "BooksCount";
    public int TargetGoal { get; set; } = 10;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
}

public class UpdateReadingProgramRequest : CreateReadingProgramRequest
{
}

public class ReadingProgramFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public bool? ActiveOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ReadingProgramEnrollmentDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ReadingProgramId { get; set; }
    public string ProgramTitle { get; set; } = string.Empty;
    public string GoalType { get; set; } = "BooksCount";
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public DateTime EnrollmentDateUtc { get; set; }
    public string Status { get; set; } = "Active";
    public int CurrentProgress { get; set; }
    public int TargetGoal { get; set; }
    public decimal ProgressPercentage { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public List<ReadingProgressLogDto> ProgressLogs { get; set; } = new();
}

public class EnrollInReadingProgramRequest
{
    public Guid ReadingProgramId { get; set; }
    public Guid? MemberId { get; set; }
}

public class ReadingProgressLogDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? ReadingProgramEnrollmentId { get; set; }
    public Guid? ReadingProgramId { get; set; }
    public Guid MemberId { get; set; }
    public Guid? BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public DateTime LogDateUtc { get; set; }
    public int ProgressUnits { get; set; }
    public string? Notes { get; set; }
}

public class LogReadingProgressRequest
{
    public Guid? ReadingProgramEnrollmentId { get; set; }
    public Guid? ReadingProgramId { get; set; }
    public Guid? MemberId { get; set; }
    public Guid? BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public int ProgressUnits { get; set; } = 1;
    public string? Notes { get; set; }
}

public class EventsDashboardStatsDto
{
    public int TotalEvents { get; set; }
    public int UpcomingEvents { get; set; }
    public int CompletedEvents { get; set; }
    public int TotalRegistrations { get; set; }
    public int TotalAttended { get; set; }
    public int ActiveReadingPrograms { get; set; }
    public int EnrolledInPrograms { get; set; }
    public int TotalBooksLogged { get; set; }
}
