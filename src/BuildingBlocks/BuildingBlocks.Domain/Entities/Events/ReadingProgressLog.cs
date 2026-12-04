using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Members;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class ReadingProgressLog : BaseTenantEntity
{
    public Guid? ReadingProgramEnrollmentId { get; set; }
    public Guid? ReadingProgramId { get; set; }
    public Guid MemberId { get; set; }
    public Guid? BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? AuthorName { get; set; }

    public DateTime LogDateUtc { get; set; } = DateTime.UtcNow;
    public int ProgressUnits { get; set; } = 1; // 1 book or N pages
    public string? Notes { get; set; }

    public ReadingProgramEnrollment? Enrollment { get; set; }
    public ReadingProgram? ReadingProgram { get; set; }
    public Member? Member { get; set; }
    public Book? Book { get; set; }

    public ReadingProgressLog() : base() { }
    public ReadingProgressLog(Guid tenantId) : base(tenantId) { }
    public ReadingProgressLog(Guid id, Guid tenantId) : base(id, tenantId) { }
}
