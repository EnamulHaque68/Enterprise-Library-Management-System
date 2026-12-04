namespace LMS.BuildingBlocks.Contracts.Procurement;

public class GoodsReceiptItemDto
{
    public Guid Id { get; set; }
    public Guid GoodsReceiptId { get; set; }
    public Guid PurchaseOrderItemId { get; set; }
    public string ItemTitle { get; set; } = string.Empty;
    public string? ItemIsbn { get; set; }
    public int ReceivedQuantity { get; set; }
    public int RejectedQuantity { get; set; }
    public string? RejectionReason { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineCost => ReceivedQuantity * UnitCost;
}

public class GoodsReceiptDto
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDateUtc { get; set; }
    public decimal InvoiceAmount { get; set; }
    public IReadOnlyList<GoodsReceiptItemDto> Items { get; set; } = new List<GoodsReceiptItemDto>();
}

public class ReceivePurchaseOrderItemRequest
{
    public Guid PurchaseOrderItemId { get; set; }
    public int QuantityReceived { get; set; }
    public int QuantityRejected { get; set; } = 0;
    public string? RejectionReason { get; set; }
    public decimal UnitCost { get; set; }
    public Guid? CatalogBookId { get; set; }
    public Guid? LocationId { get; set; }
}

public class ReceivePurchaseOrderRequest
{
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDateUtc { get; set; }
    public decimal InvoiceAmount { get; set; }
    public string? Notes { get; set; }
    public List<ReceivePurchaseOrderItemRequest> Items { get; set; } = new();
}

public class GoodsReceiptFilterRequest
{
    public Guid? PurchaseOrderId { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
