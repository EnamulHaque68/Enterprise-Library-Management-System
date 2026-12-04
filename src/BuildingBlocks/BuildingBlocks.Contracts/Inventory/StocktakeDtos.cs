namespace LMS.BuildingBlocks.Contracts.Inventory;

public class StocktakeSessionDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string Status { get; set; } = "InProgress";
    public string? ConductedBy { get; set; }
    public string? Notes { get; set; }
    public int TotalExpected { get; set; }
    public int TotalScanned { get; set; }
    public int MatchedCount { get; set; }
    public int MisplacedCount { get; set; }
    public int MissingCount { get; set; }
    public int UnexpectedCount { get; set; }
}

public class StocktakeItemDto
{
    public Guid Id { get; set; }
    public Guid StocktakeSessionId { get; set; }
    public Guid BookCopyId { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public DateTime ScannedAtUtc { get; set; }
    public string? ScannedBy { get; set; }
    public Guid? ExpectedLocationId { get; set; }
    public string? ExpectedLocationName { get; set; }
    public Guid? FoundLocationId { get; set; }
    public string? FoundLocationName { get; set; }
    public string DiscrepancyStatus { get; set; } = "Matched";
    public string? Notes { get; set; }
}

public class CreateStocktakeRequest
{
    public Guid BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ScanStocktakeItemRequest
{
    public string Barcode { get; set; } = string.Empty;
    public Guid? CurrentLocationId { get; set; }
    public string? Notes { get; set; }
}

public class FinalizeStocktakeRequest
{
    public bool MarkMissingAsLost { get; set; } = false;
    public string? Notes { get; set; }
}

public class StocktakeFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
}
