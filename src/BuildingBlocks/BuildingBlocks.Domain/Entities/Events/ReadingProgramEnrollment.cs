using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Members;

namespace LMS.BuildingBlocks.Domain.Entities.Events;

public class ReadingProgramEnrollment : BaseTenantEntity
{
    public Guid ReadingProgramId { get; set; }
    public Guid MemberId { get; set; }
    public DateTime EnrollmentDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Active"; // Active, Completed, Withdrawn

    public int CurrentProgress { get; set; } // books read or pages read
    public int TargetGoal { get; set; } = 10;
    public decimal ProgressPercentage => TargetGoal > 0 ? Math.Min(100m, Math.Round((decimal)CurrentProgress / TargetGoal * 100m, 1)) : 0m;

    public DateTime? CompletedAtUtc { get; set; }

    public ReadingProgram? ReadingProgram { get; set; }
    public Member? Member { get; set; }
    public ICollection<ReadingProgressLog> ProgressLogs { get; set; } = new List<ReadingProgressLog>();

    public ReadingProgramEnrollment() : base() { }
    public ReadingProgramEnrollment(Guid tenantId) : base(tenantId) { }
    public ReadingProgramEnrollment(Guid id, Guid tenantId) : base(id, tenantId) { }
}
