using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Library;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class ReadingProgram : BaseTenantEntity
{
    public Guid? BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string GoalType { get; set; } = "BooksCount"; // BooksCount, PagesCount, MinutesRead, Custom
    public int TargetGoal { get; set; } = 10; // e.g. 10 books or 1000 pages

    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }

    public string Status { get; set; } = "Draft"; // Draft, Active, Completed, Archived
    public bool IsActive => Status == "Active" && DateTime.UtcNow >= StartDateUtc && DateTime.UtcNow <= EndDateUtc;

    public int EnrolledMembersCount { get; set; }
    public int CompletedMembersCount { get; set; }

    public Branch? Branch { get; set; }
    public ICollection<ReadingProgramEnrollment> Enrollments { get; set; } = new List<ReadingProgramEnrollment>();

    public ReadingProgram() : base() { }
    public ReadingProgram(Guid tenantId) : base(tenantId) { }
    public ReadingProgram(Guid id, Guid tenantId) : base(id, tenantId) { }
}
