namespace LMS.BuildingBlocks.Domain.Entities.Membership;

public class BorrowingPolicy : BaseTenantEntity
{
    public Guid MembershipTypeId { get; set; }
    public string ItemCategory { get; set; } = string.Empty;
    public int LoanPeriodDays { get; set; } = 14;
    public int MaxLoans { get; set; } = 5;
    public decimal DailyFineRate { get; set; } = 0.50m;
    public int MaxRenewals { get; set; } = 2;
    public bool IsRenewable { get; set; } = true;
}
