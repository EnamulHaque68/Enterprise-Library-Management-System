namespace LMS.BuildingBlocks.Contracts.Procurement;

public class PurchaseRequestDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? RequestedBy { get; set; }
    public DateTime RequestDateUtc { get; set; }
    public string Status { get; set; } = "Pending";
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; }
    public decimal EstimatedCost { get; set; }
    public string? Justification { get; set; }
    public Guid? BookId { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewDateUtc { get; set; }
    public string? ReviewNotes { get; set; }
    public Guid? PurchaseOrderId { get; set; }
}

public class CreatePurchaseRequestRequest
{
    public Guid BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal EstimatedCost { get; set; }
    public string? Justification { get; set; }
    public Guid? BookId { get; set; }
}

public class UpdatePurchaseRequestRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal EstimatedCost { get; set; }
    public string? Justification { get; set; }
    public Guid? BookId { get; set; }
}

public class ReviewPurchaseRequestRequest
{
    public bool Approved { get; set; }
    public string? Notes { get; set; }
}

public class PurchaseRequestFilterRequest
{
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
