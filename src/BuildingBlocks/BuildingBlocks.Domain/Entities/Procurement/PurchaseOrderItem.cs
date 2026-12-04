namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class PurchaseOrderItem : BaseTenantEntity
{
    public Guid PurchaseOrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public int ReceivedQuantity { get; set; } = 0;
    public Guid? BookId { get; set; }
    public Guid? PurchaseRequestId { get; set; }

    // Navigation
    public PurchaseOrder? PurchaseOrder { get; set; }
    public ICollection<GoodsReceiptItem> GoodsReceiptItems { get; set; } = new List<GoodsReceiptItem>();
}
