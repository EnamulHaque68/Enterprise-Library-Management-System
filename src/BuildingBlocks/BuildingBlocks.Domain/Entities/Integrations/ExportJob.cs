using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Integrations;

public class ExportJob : BaseTenantEntity
{
    public string EntityType { get; set; } = string.Empty; // Books, Members, Copies, Circulation, Reservations, Fines, Events
    public string FileFormat { get; set; } = "CSV"; // CSV, JSON
    public string Status { get; set; } = "Pending"; // Pending, Processing, Completed, Failed, Expired

    public string? FilterCriteriaJson { get; set; }
    public string? SelectedColumnsJson { get; set; }
    public string? StorageKey { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int TotalRecords { get; set; }

    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddHours(24);
    public Guid? CreatedByUserId { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? FailureReason { get; set; }

    public bool IsExpired => DateTime.UtcNow > ExpiresAtUtc;

    public ExportJob() : base() { }
    public ExportJob(Guid tenantId) : base(tenantId) { }
    public ExportJob(Guid id, Guid tenantId) : base(id, tenantId) { }
}
