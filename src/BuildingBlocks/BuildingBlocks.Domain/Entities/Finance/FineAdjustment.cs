namespace LMS.BuildingBlocks.Domain.Entities.Finance;

public class FineAdjustment : BaseTenantEntity
{
    public Guid FineChargeId { get; set; }
    public string AdjustmentType { get; set; } = "Waiver"; // Waiver, Discount, Correction, Cancellation
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? AdjustedBy { get; set; }
    public DateTime AdjustedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation
    public FineCharge? FineCharge { get; set; }

    public FineAdjustment() : base() { }
    public FineAdjustment(Guid tenantId) : base(tenantId) { }
    public FineAdjustment(Guid id, Guid tenantId) : base(id, tenantId) { }
}
