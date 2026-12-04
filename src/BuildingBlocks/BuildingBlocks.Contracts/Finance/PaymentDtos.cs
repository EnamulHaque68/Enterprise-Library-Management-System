namespace LMS.BuildingBlocks.Contracts.Finance;

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Online, BankTransfer
    public string? TransactionReference { get; set; }
    public DateTime PaymentDateUtc { get; set; }
    public string? ReceivedBy { get; set; }
    public string Status { get; set; } = "Completed"; // Completed, Pending, Failed, Refunded
    public string ReceiptNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class PaymentDetailDto : PaymentDto
{
    public IReadOnlyList<PaymentAllocationDto> Allocations { get; set; } = new List<PaymentAllocationDto>();
}

public class PaymentAllocationDto
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid FineChargeId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public DateTime AllocatedAtUtc { get; set; }
    public string FineReason { get; set; } = string.Empty;
    public string? BookTitle { get; set; }
}

public class RecordPaymentRequest
{
    public Guid? MemberId { get; set; }
    public string? MemberBarcodeOrNumber { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Online, BankTransfer
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
    public Guid? SpecificFineChargeId { get; set; } // If specified, allocated first to this charge
}

public class PaymentFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? MemberId { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTime? StartDateUtc { get; set; }
    public DateTime? EndDateUtc { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PaymentReceiptDto
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public DateTime PaymentDateUtc { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? TransactionReference { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }
    public decimal MemberRemainingBalance { get; set; }
    public IReadOnlyList<PaymentReceiptLineDto> Lines { get; set; } = new List<PaymentReceiptLineDto>();
}

public class PaymentReceiptLineDto
{
    public Guid FineChargeId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? BookTitle { get; set; }
    public decimal ChargeTotalAmount { get; set; }
    public decimal AmountAllocated { get; set; }
    public decimal RemainingOnCharge { get; set; }
}
