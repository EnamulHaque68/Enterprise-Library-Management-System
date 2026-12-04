namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class GoodsReceipt : BaseTenantEntity
{
    public Guid PurchaseOrderId { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; } = DateTime.UtcNow;
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDateUtc { get; set; }
    public decimal InvoiceAmount { get; set; }

    // Navigation
    public PurchaseOrder? PurchaseOrder { get; set; }
    public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();
}
