namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class PurchaseRequest : BaseTenantEntity
{
    public Guid BranchId { get; set; }
    public string? RequestedBy { get; set; }
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Ordered, Cancelled
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal EstimatedCost { get; set; }
    public string? Justification { get; set; }
    public Guid? BookId { get; set; }

    // Approval tracking & separation of duties
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewDateUtc { get; set; }
    public string? ReviewNotes { get; set; }
    public Guid? PurchaseOrderId { get; set; }
}
