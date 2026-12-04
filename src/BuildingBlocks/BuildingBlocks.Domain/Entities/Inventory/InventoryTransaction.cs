using LMS.BuildingBlocks.Domain.Entities.Library;

namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class InventoryTransaction : BaseTenantEntity
{
    public Guid BookCopyId { get; set; }
    public string TransactionType { get; set; } = string.Empty; // InitialRegistration, LocationTransfer, StockAdjustment, ConditionChange, StatusChange, Lost, Found, Withdrawal, WriteOff
    public Guid? SourceBranchId { get; set; }
    public Guid? DestinationBranchId { get; set; }
    public Guid? SourceLocationId { get; set; }
    public Guid? DestinationLocationId { get; set; }
    public string? PreviousStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? PreviousCondition { get; set; }
    public string? NewCondition { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime TransactionDateUtc { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
    public string? Notes { get; set; }

    public BookCopy? BookCopy { get; set; }
    public Branch? SourceBranch { get; set; }
    public Branch? DestinationBranch { get; set; }
    public Location? SourceLocation { get; set; }
    public Location? DestinationLocation { get; set; }

    public InventoryTransaction() : base() { }
    public InventoryTransaction(Guid tenantId) : base(tenantId) { }
    public InventoryTransaction(Guid id, Guid tenantId) : base(id, tenantId) { }
}
