namespace LMS.BuildingBlocks.Domain.Entities.Finance;

public class PaymentAllocation : BaseTenantEntity
{
    public Guid PaymentId { get; set; }
    public Guid FineChargeId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public DateTime AllocatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigations
    public Payment? Payment { get; set; }
    public FineCharge? FineCharge { get; set; }

    public PaymentAllocation() : base() { }
    public PaymentAllocation(Guid tenantId) : base(tenantId) { }
    public PaymentAllocation(Guid id, Guid tenantId) : base(id, tenantId) { }
}
