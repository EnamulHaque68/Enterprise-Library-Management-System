namespace LMS.BuildingBlocks.Contracts.Inventory;

public class InventoryTransactionDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BookCopyId { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string TransactionType { get; set; } = string.Empty;
    public Guid? SourceBranchId { get; set; }
    public string? SourceBranchName { get; set; }
    public Guid? DestinationBranchId { get; set; }
    public string? DestinationBranchName { get; set; }
    public Guid? SourceLocationId { get; set; }
    public string? SourceLocationName { get; set; }
    public Guid? DestinationLocationId { get; set; }
    public string? DestinationLocationName { get; set; }
    public string? PreviousStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? PreviousCondition { get; set; }
    public string? NewCondition { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime TransactionDateUtc { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class CreateInventoryAdjustmentRequest
{
    public Guid BookCopyId { get; set; }
    public string AdjustmentType { get; set; } = string.Empty; // Found, Lost, Damaged, WriteOff, ConditionChange
    public string? NewStatus { get; set; }
    public string? NewCondition { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class InventoryTransactionFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? BookCopyId { get; set; }
    public Guid? BranchId { get; set; }
    public string? TransactionType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class InventorySummaryDto
{
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int IssuedCopies { get; set; }
    public int ReservedCopies { get; set; }
    public int UnderRepairCopies { get; set; }
    public int LostCopies { get; set; }
    public int DamagedCopies { get; set; }
    public int WithdrawnCopies { get; set; }
    public int InTransitCopies { get; set; }
    public List<BranchInventorySummaryDto> BranchSummaries { get; set; } = new();
}

public class BranchInventorySummaryDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int IssuedCopies { get; set; }
    public int LostOrDamagedCopies { get; set; }
}
