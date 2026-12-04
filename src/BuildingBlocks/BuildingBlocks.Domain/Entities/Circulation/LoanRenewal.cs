namespace LMS.BuildingBlocks.Domain.Entities.Circulation;

public class LoanRenewal : BaseTenantEntity
{
    public Guid LoanId { get; set; }
    public DateTime RenewalDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime OldDueDateUtc { get; set; }
    public DateTime NewDueDateUtc { get; set; }
    public string? RenewedBy { get; set; }
    public string? Notes { get; set; }

    public Loan? Loan { get; set; }

    public LoanRenewal() : base() { }
    public LoanRenewal(Guid tenantId) : base(tenantId) { }
    public LoanRenewal(Guid id, Guid tenantId) : base(id, tenantId) { }
}
