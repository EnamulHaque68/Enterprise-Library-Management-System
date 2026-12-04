namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class GoodsReceiptItem : BaseTenantEntity
{
    public Guid GoodsReceiptId { get; set; }
    public Guid PurchaseOrderItemId { get; set; }
    public int ReceivedQuantity { get; set; }
    public int RejectedQuantity { get; set; }
    public string? RejectionReason { get; set; }
    public decimal UnitCost { get; set; }

    // Navigation
    public GoodsReceipt? GoodsReceipt { get; set; }
    public PurchaseOrderItem? PurchaseOrderItem { get; set; }
}
