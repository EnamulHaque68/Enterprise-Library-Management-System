namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class PurchaseOrder : BaseTenantEntity
{
    public Guid VendorId { get; set; }
    public Guid BranchId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDeliveryDateUtc { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Submitted, Approved, Issued, PartiallyReceived, Completed, Cancelled
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }

    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDateUtc { get; set; }

    // Navigations
    public Vendor? Vendor { get; set; }
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
}
