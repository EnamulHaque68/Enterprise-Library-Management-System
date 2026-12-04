namespace LMS.BuildingBlocks.Domain.Entities.Finance;

public class Payment : BaseTenantEntity
{
    public Guid MemberId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Online, BankTransfer
    public string? TransactionReference { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public string? ReceivedBy { get; set; }
    public string Status { get; set; } = "Completed"; // Completed, Pending, Failed, Refunded
    public string ReceiptNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    // Navigations
    public LMS.BuildingBlocks.Domain.Entities.Members.Member? Member { get; set; }
    public ICollection<PaymentAllocation> Allocations { get; set; } = new List<PaymentAllocation>();

    public Payment() : base() { }
    public Payment(Guid tenantId) : base(tenantId) { }
    public Payment(Guid id, Guid tenantId) : base(id, tenantId) { }
}
