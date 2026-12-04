using LMS.BuildingBlocks.Domain.Exceptions;

namespace LMS.BuildingBlocks.Domain.Entities.Finance;

public class FineCharge : BaseTenantEntity
{
    public Guid MemberId { get; set; }
    public Guid? LoanId { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal WaivedAmount { get; set; }
    public string Reason { get; set; } = "Overdue"; // Overdue, Damage, LostBook, CardReplacement, Other
    public string Status { get; set; } = "Unpaid"; // Unpaid, PartiallyPaid, Paid, Waived, Cancelled
    public DateTime ChargeDateUtc { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    // Computed remaining balance
    public decimal RemainingAmount => Math.Max(0m, Amount - PaidAmount - WaivedAmount);

    // Navigations
    public LMS.BuildingBlocks.Domain.Entities.Members.Member? Member { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Circulation.Loan? Loan { get; set; }
    public ICollection<PaymentAllocation> Allocations { get; set; } = new List<PaymentAllocation>();
    public ICollection<FineAdjustment> Adjustments { get; set; } = new List<FineAdjustment>();

    public FineCharge() : base() { }
    public FineCharge(Guid tenantId) : base(tenantId) { }
    public FineCharge(Guid id, Guid tenantId) : base(id, tenantId) { }

    /// <summary>
    /// Applies a positive payment allocation without exceeding remaining balance.
    /// </summary>
    public void ApplyPayment(decimal paymentAmount)
    {
        if (paymentAmount <= 0m)
        {
            throw new DomainException("Finance.InvalidPaymentAmount", "Payment allocation amount must be positive.");
        }

        if (paymentAmount > RemainingAmount)
        {
            throw new DomainException("Finance.PaymentExceedsBalance", "Allocated payment exceeds remaining charge balance.");
        }

        PaidAmount += paymentAmount;
        Status = RemainingAmount == 0m ? "Paid" : "PartiallyPaid";
    }

    /// <summary>
    /// Applies an authorized fee waiver against the remaining balance.
    /// </summary>
    public void ApplyWaiver(decimal waiveAmount)
    {
        if (waiveAmount <= 0m)
        {
            throw new DomainException("Finance.InvalidWaiverAmount", "Waiver amount must be positive.");
        }

        var effectiveWaiver = Math.Min(waiveAmount, RemainingAmount);
        WaivedAmount += effectiveWaiver;
        Status = RemainingAmount == 0m ? (PaidAmount > 0m ? "Paid" : "Waived") : "PartiallyPaid";
    }
}
