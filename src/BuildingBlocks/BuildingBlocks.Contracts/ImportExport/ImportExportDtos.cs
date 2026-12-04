using LMS.BuildingBlocks.Common.Pagination;

namespace LMS.BuildingBlocks.Contracts.ImportExport;

public class UploadImportRequest
{
    public string EntityType { get; set; } = "Books"; // Books, Members, Copies
    public string ConflictPolicy { get; set; } = "SkipDuplicates"; // RejectOnDuplicate, SkipDuplicates, UpdateExisting
}

public class ImportRowErrorDto
{
    public Guid Id { get; set; }
    public int RowNumber { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string? RawValue { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string Severity { get; set; } = "Error";
}

public class ImportPreviewDto
{
    public Guid ImportJobId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ConflictPolicy { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public int InvalidRows { get; set; }
    public List<Dictionary<string, string>> SampleRows { get; set; } = new();
    public List<ImportRowErrorDto> Errors { get; set; } = new();
}

public class ImportJobDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "CSV";
    public string Status { get; set; } = string.Empty;
    public string ConflictPolicy { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public int InvalidRows { get; set; }
    public int ProcessedRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? FailureReason { get; set; }
}

public class CreateExportRequest
{
    public string EntityType { get; set; } = "Books"; // Books, Members, Copies, Circulation, Reservations, Fines, Events
    public string FileFormat { get; set; } = "CSV"; // CSV, JSON
    public string? FilterCriteriaJson { get; set; }
    public List<string> SelectedColumns { get; set; } = new();
}

public class ExportJobDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "CSV";
    public string Status { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int TotalRecords { get; set; }
    public string? DownloadUrl { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public bool IsExpired => DateTime.UtcNow > ExpiresAtUtc;
    public string? FailureReason { get; set; }
}
