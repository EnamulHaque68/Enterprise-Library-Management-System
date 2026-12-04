namespace LMS.BuildingBlocks.Contracts.Members;

public class MembershipTypeDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int DurationMonths { get; set; }
    public decimal MembershipFee { get; set; }
    public int MaxSimultaneousLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public int GracePeriodDays { get; set; }
    public int MaxRenewalCount { get; set; }
    public decimal DailyFineAmount { get; set; }
    public decimal MaxFineThreshold { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; }
    public int ActiveMemberCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateMembershipTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; } = "General";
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
}

public class UpdateMembershipTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int DurationMonths { get; set; } = 12;
    public decimal MembershipFee { get; set; }
    public int MaxSimultaneousLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public int GracePeriodDays { get; set; }
    public int MaxRenewalCount { get; set; }
    public decimal DailyFineAmount { get; set; }
    public decimal MaxFineThreshold { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; } = true;
}
