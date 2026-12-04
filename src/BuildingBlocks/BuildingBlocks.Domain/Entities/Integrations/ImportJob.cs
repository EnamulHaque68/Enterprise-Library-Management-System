using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Integrations;

public class ImportJob : BaseTenantEntity
{
    public string EntityType { get; set; } = string.Empty; // Books, Members, Copies
    public string OriginalFileName { get; set; } = string.Empty;
    public string StorageKey { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileFormat { get; set; } = "CSV"; // CSV, Excel
    public string Status { get; set; } = "Uploaded"; // Uploaded, Validating, Validated, Processing, Completed, CompletedWithErrors, Failed, Cancelled
    public string ConflictPolicy { get; set; } = "SkipDuplicates"; // RejectOnDuplicate, SkipDuplicates, UpdateExisting

    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public int InvalidRows { get; set; }
    public int ProcessedRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }

    public Guid? CreatedByUserId { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? FailureReason { get; set; }

    public ICollection<ImportRowError> Errors { get; set; } = new List<ImportRowError>();

    public ImportJob() : base() { }
    public ImportJob(Guid tenantId) : base(tenantId) { }
    public ImportJob(Guid id, Guid tenantId) : base(id, tenantId) { }
}
