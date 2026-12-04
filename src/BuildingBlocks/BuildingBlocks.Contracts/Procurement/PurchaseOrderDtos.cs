namespace LMS.BuildingBlocks.Contracts.Procurement;

public class PurchaseOrderItemDto
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int ReceivedQuantity { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public Guid? BookId { get; set; }
    public Guid? PurchaseRequestId { get; set; }
}

public class PurchaseOrderDto
{
    public Guid Id { get; set; }
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string? BranchName { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; }
    public DateTime? ExpectedDeliveryDateUtc { get; set; }
    public string Status { get; set; } = "Draft";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDateUtc { get; set; }
    public int TotalOrderedCount { get; set; }
    public int TotalReceivedCount { get; set; }
    public IReadOnlyList<PurchaseOrderItemDto> Items { get; set; } = new List<PurchaseOrderItemDto>();
}

public class CreatePurchaseOrderItemRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public Guid? BookId { get; set; }
    public Guid? PurchaseRequestId { get; set; }
}

public class CreatePurchaseOrderRequest
{
    public Guid VendorId { get; set; }
    public Guid BranchId { get; set; }
    public DateTime? ExpectedDeliveryDateUtc { get; set; }
    public string? Notes { get; set; }
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}

public class UpdatePurchaseOrderRequest
{
    public DateTime? ExpectedDeliveryDateUtc { get; set; }
    public string? Notes { get; set; }
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}

public class PurchaseOrderFilterRequest
{
    public Guid? VendorId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
