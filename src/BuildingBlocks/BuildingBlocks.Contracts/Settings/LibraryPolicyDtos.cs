namespace LMS.BuildingBlocks.Contracts.Settings;

public class LibraryPolicyDto
{
    // Borrowing Limits
    public int MaxLoansAllowed { get; set; } = 5;
    public int DefaultLoanDurationDays { get; set; } = 14;
    public int MaxRenewalCount { get; set; } = 2;
    public int RenewalDurationDays { get; set; } = 14;

    // Fines & Charges
    public decimal OverdueFineRatePerDay { get; set; } = 0.50m;
    public int GracePeriodDays { get; set; } = 1;
    public decimal MaxFineAmountCap { get; set; } = 25.00m;
    public decimal BlockBorrowingOnFinesThreshold { get; set; } = 10.00m;

    // Reservations & Holds
    public int MaxActiveReservations { get; set; } = 3;
    public int HoldPickupWindowDays { get; set; } = 3;
    public bool BlockRenewalOnHoldConflict { get; set; } = true;
    public bool AllowDuplicateReservations { get; set; } = false;

    // Scope metadata
    public string Scope { get; set; } = "Tenant";
    public Guid? BranchId { get; set; }
    public DateTime? LastModifiedUtc { get; set; }
}

public class UpdateLibraryPolicyRequest
{
    public int MaxLoansAllowed { get; set; } = 5;
    public int DefaultLoanDurationDays { get; set; } = 14;
    public int MaxRenewalCount { get; set; } = 2;
    public int RenewalDurationDays { get; set; } = 14;
    public decimal OverdueFineRatePerDay { get; set; } = 0.50m;
    public int GracePeriodDays { get; set; } = 1;
    public decimal MaxFineAmountCap { get; set; } = 25.00m;
    public decimal BlockBorrowingOnFinesThreshold { get; set; } = 10.00m;
    public int MaxActiveReservations { get; set; } = 3;
    public int HoldPickupWindowDays { get; set; } = 3;
    public bool BlockRenewalOnHoldConflict { get; set; } = true;
    public bool AllowDuplicateReservations { get; set; } = false;
}
