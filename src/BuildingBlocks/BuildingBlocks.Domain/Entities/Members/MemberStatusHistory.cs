namespace LMS.BuildingBlocks.Domain.Entities.Members;

public class MemberStatusHistory : BaseTenantEntity
{
    public Guid MemberId { get; set; }
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ChangedBy { get; set; }

    public Member? Member { get; set; }

    public MemberStatusHistory() : base() { }
    public MemberStatusHistory(Guid tenantId) : base(tenantId) { }
    public MemberStatusHistory(Guid id, Guid tenantId) : base(id, tenantId) { }
}
