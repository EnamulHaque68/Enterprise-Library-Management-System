namespace LMS.BuildingBlocks.Domain.Entities.Platform;

public class Subscription : BaseTenantEntity
{
    public string PlanType { get; set; } = "Standard";
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public string Status { get; set; } = "Active";
    public decimal Price { get; set; }
    public string BillingCycle { get; set; } = "Annual";
}
