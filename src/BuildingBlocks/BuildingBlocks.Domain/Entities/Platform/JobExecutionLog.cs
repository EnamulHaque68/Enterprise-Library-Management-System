namespace LMS.BuildingBlocks.Domain.Entities.Platform;

public class JobExecutionLog : BaseEntity
{
    public string JobName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string Status { get; set; } = "Running";
    public int ItemsProcessed { get; set; }
    public string? ErrorMessage { get; set; }
}
