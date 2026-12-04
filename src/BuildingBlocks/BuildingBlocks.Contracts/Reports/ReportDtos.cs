namespace LMS.BuildingBlocks.Contracts.Reports;

public class ReportDefinitionDto
{
    public string ReportKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Circulation, Inventory, Members, Finance, Events, Procurement, Digital
    public string Description { get; set; } = string.Empty;
    public List<string> SupportedFilters { get; set; } = new();
    public List<string> ColumnNames { get; set; } = new();
}

public class ReportFilterRequest
{
    public string ReportKey { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? BranchId { get; set; }
    public string? Category { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
}

public class ReportResultDto
{
    public string ReportKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public Guid TenantId { get; set; }
    public string? BranchName { get; set; }
    public string? DateRangeDescription { get; set; }

    public List<string> Headers { get; set; } = new();
    public List<Dictionary<string, string>> Rows { get; set; } = new();
    public Dictionary<string, string> SummaryMetrics { get; set; } = new();

    public int TotalRecords { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 0;
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}

public class ExportReportResultDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "text/csv";
    public byte[] FileBytes { get; set; } = Array.Empty<byte>();
    public int TotalRowsExported { get; set; }
}
