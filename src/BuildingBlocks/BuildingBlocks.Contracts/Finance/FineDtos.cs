namespace LMS.BuildingBlocks.Contracts.Finance;

public class FineChargeDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public Guid? LoanId { get; set; }
    public string? BookTitle { get; set; }
    public string? CopyBarcode { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal WaivedAmount { get; set; }
    public decimal RemainingAmount => Math.Max(0m, Amount - PaidAmount - WaivedAmount);
    public string Reason { get; set; } = "Overdue"; // Overdue, Damage, LostBook, CardReplacement, Other
    public string Status { get; set; } = "Unpaid"; // Unpaid, PartiallyPaid, Paid, Waived, Cancelled
    public DateTime ChargeDateUtc { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class FineChargeDetailDto : FineChargeDto
{
    public IReadOnlyList<PaymentAllocationDto> Allocations { get; set; } = new List<PaymentAllocationDto>();
    public IReadOnlyList<FineAdjustmentDto> Adjustments { get; set; } = new List<FineAdjustmentDto>();
}

public class FineAdjustmentDto
{
    public Guid Id { get; set; }
    public Guid FineChargeId { get; set; }
    public string AdjustmentType { get; set; } = "Waiver"; // Waiver, Discount, Correction, Cancellation
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? AdjustedBy { get; set; }
    public DateTime AdjustedAtUtc { get; set; }
}

public class AssessFineRequest
{
    public Guid? MemberId { get; set; }
    public string? MemberBarcodeOrNumber { get; set; }
    public Guid? LoanId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = "Overdue"; // Overdue, Damage, LostBook, CardReplacement, Other
    public string? Description { get; set; }
    public string? Notes { get; set; }
}

public class WaiveFineRequest
{
    public decimal? Amount { get; set; } // Null implies waive entire remaining balance
    public string Reason { get; set; } = "Administrative discretion";
    public string AdjustmentType { get; set; } = "Waiver"; // Waiver, Discount, Correction, Cancellation
}

public class FineFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? MemberId { get; set; }
    public Guid? LoanId { get; set; }
    public string? Reason { get; set; }
    public string? Status { get; set; }
    public bool? UnpaidOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class FineCalculationResultDto
{
    public Guid LoanId { get; set; }
    public int DaysOverdue { get; set; }
    public int GracePeriodDays { get; set; }
    public int ChargeableDays { get; set; }
    public decimal DailyRate { get; set; }
    public decimal MaxFineAmount { get; set; }
    public decimal CalculatedFineAmount { get; set; }
}

public class MemberFinancialSummaryDto
{
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public decimal TotalOutstandingBalance { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal TotalWaivedAmount { get; set; }
    public int UnpaidFinesCount { get; set; }
    public decimal MaxFineThreshold { get; set; }
    public bool CanBorrow => TotalOutstandingBalance <= MaxFineThreshold;
}

public class FinanceStatsDto
{
    public decimal TotalOutstandingFines { get; set; }
    public decimal TotalCollectedToday { get; set; }
    public decimal TotalWaivedToday { get; set; }
    public int TotalUnpaidChargesCount { get; set; }
    public int TotalPaymentsTodayCount { get; set; }
}
