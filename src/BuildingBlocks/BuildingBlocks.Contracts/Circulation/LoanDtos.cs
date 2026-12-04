namespace LMS.BuildingBlocks.Contracts.Circulation;

public class LoanDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public Guid BookCopyId { get; set; }
    public string CopyBarcode { get; set; } = string.Empty;
    public string? AccessionNumber { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? BookIsbn { get; set; }
    public string? BookCoverImageUrl { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public DateTime? ReturnDateUtc { get; set; }
    public int RenewalCount { get; set; }
    public int MaxRenewalsAllowed { get; set; }
    public string Status { get; set; } = "Active"; // Active, Returned, Overdue, Lost, ClaimedReturned
    public bool IsOverdue => Status == "Active" && DateTime.UtcNow > DueDateUtc;
    public int OverdueDays => IsOverdue ? (int)Math.Ceiling((DateTime.UtcNow - DueDateUtc).TotalDays) : 0;
    public string IssuedBy { get; set; } = string.Empty;
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class LoanDetailDto : LoanDto
{
    public IReadOnlyList<LoanRenewalDto> Renewals { get; set; } = new List<LoanRenewalDto>();
    public ReturnInspectionDto? ReturnInspection { get; set; }
}

public class LoanRenewalDto
{
    public Guid Id { get; set; }
    public Guid LoanId { get; set; }
    public DateTime OldDueDateUtc { get; set; }
    public DateTime NewDueDateUtc { get; set; }
    public DateTime RenewalDateUtc { get; set; }
    public string RenewedBy { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ReturnInspectionDto
{
    public Guid Id { get; set; }
    public Guid LoanId { get; set; }
    public Guid BookCopyId { get; set; }
    public string ConditionOnReturn { get; set; } = "Good";
    public bool DamageNoted { get; set; }
    public decimal DamageFee { get; set; }
    public string InspectedBy { get; set; } = string.Empty;
    public DateTime InspectedAtUtc { get; set; }
    public string? Notes { get; set; }
}

public class LoanFilterRequest
{
    public string? SearchTerm { get; set; }
    public Guid? MemberId { get; set; }
    public Guid? BookCopyId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
    public bool? IsOverdue { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class IssueBookRequest
{
    public Guid? MemberId { get; set; }
    public string? MemberBarcodeOrNumber { get; set; }
    public Guid? BookCopyId { get; set; }
    public string? CopyBarcode { get; set; }
    public Guid? BranchId { get; set; }
    public DateTime? DueDateOverride { get; set; }
    public string? Notes { get; set; }
}

public class ReturnBookRequest
{
    public Guid? LoanId { get; set; }
    public Guid? BookCopyId { get; set; }
    public string? CopyBarcode { get; set; }
    public string ConditionOnReturn { get; set; } = "Good"; // Good, Fair, Damaged, Lost
    public bool DamageNoted { get; set; }
    public decimal DamageFee { get; set; }
    public string? Notes { get; set; }
}

public class RenewLoanRequest
{
    public Guid? LoanId { get; set; }
    public string? CopyBarcode { get; set; }
    public DateTime? NewDueDateOverride { get; set; }
    public string? Notes { get; set; }
}

public class CirculationStatsDto
{
    public int TotalActiveLoans { get; set; }
    public int TotalOverdueLoans { get; set; }
    public int TotalReturnedToday { get; set; }
    public int TotalIssuedToday { get; set; }
    public int TotalRenewedToday { get; set; }
}
