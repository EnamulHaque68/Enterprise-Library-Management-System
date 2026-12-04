namespace LMS.BuildingBlocks.Domain.Entities.Circulation;

public class ReturnInspection : BaseTenantEntity
{
    public Guid LoanId { get; set; }
    public Guid BookCopyId { get; set; }
    public DateTime InspectedAtUtc { get; set; } = DateTime.UtcNow;
    public string? InspectedBy { get; set; }
    public string ConditionOnReturn { get; set; } = "Good";
    public bool DamageNoted { get; set; }
    public decimal DamageFeeCharged { get; set; }
    public string? Notes { get; set; }

    public Loan? Loan { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy? BookCopy { get; set; }

    public ReturnInspection() : base() { }
    public ReturnInspection(Guid tenantId) : base(tenantId) { }
    public ReturnInspection(Guid id, Guid tenantId) : base(id, tenantId) { }
}
