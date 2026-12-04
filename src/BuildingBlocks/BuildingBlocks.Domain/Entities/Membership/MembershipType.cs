namespace LMS.BuildingBlocks.Domain.Entities.Membership;

public class MembershipType : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int DurationMonths { get; set; } = 12;
    public decimal MembershipFee { get; set; } = 0.00m;
    public int MaxSimultaneousLoans { get; set; } = 5;
    public int LoanPeriodDays { get; set; } = 14;
    public int GracePeriodDays { get; set; } = 0;
    public int MaxRenewalCount { get; set; } = 2;
    public decimal DailyFineAmount { get; set; } = 0.50m;
    public decimal MaxFineThreshold { get; set; } = 20.00m;
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[]? RowVersion { get; set; }

    public ICollection<LMS.BuildingBlocks.Domain.Entities.Members.Member> Members { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Members.Member>();
    public ICollection<BorrowingPolicy> BorrowingPolicies { get; set; } = new List<BorrowingPolicy>();

    public MembershipType() : base() { }
    public MembershipType(Guid tenantId) : base(tenantId) { }
    public MembershipType(Guid id, Guid tenantId) : base(id, tenantId) { }
}
