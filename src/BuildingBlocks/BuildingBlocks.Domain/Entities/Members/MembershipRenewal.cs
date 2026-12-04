namespace LMS.BuildingBlocks.Domain.Entities.Members;

public class MembershipRenewal : BaseTenantEntity
{
    public Guid MemberId { get; set; }
    public Guid MembershipTypeId { get; set; }
    public DateTime PreviousExpiryDate { get; set; }
    public DateTime NewExpiryDate { get; set; }
    public DateTime RenewalDate { get; set; } = DateTime.UtcNow;
    public decimal FeePaid { get; set; }
    public string? PaymentReference { get; set; }
    public string? ProcessedBy { get; set; }
    public string? Notes { get; set; }

    public Member? Member { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Membership.MembershipType? MembershipType { get; set; }

    public MembershipRenewal() : base() { }
    public MembershipRenewal(Guid tenantId) : base(tenantId) { }
    public MembershipRenewal(Guid id, Guid tenantId) : base(id, tenantId) { }
}
