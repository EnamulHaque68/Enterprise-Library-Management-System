namespace LMS.BuildingBlocks.Domain.Entities.Platform;

public class Tenant : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = "Standard";
    public string Status { get; set; } = "Active";
    public string AdminEmail { get; set; } = string.Empty;
    public string? CustomDomain { get; set; }
    public string? ContactPhone { get; set; }
    public int MaxBranchesAllowed { get; set; } = 5;
    public int MaxMembersAllowed { get; set; } = 5000;

    public Tenant() : base() { }
    public Tenant(Guid id) : base(id) { }
}
