namespace LMS.BuildingBlocks.Domain.Entities.Members;

public class MemberSequence : BaseTenantEntity
{
    public string Prefix { get; set; } = "MEM";
    public int Year { get; set; }
    public int LastSequence { get; set; }
    public byte[]? RowVersion { get; set; }

    public MemberSequence() : base() { }
    public MemberSequence(Guid tenantId) : base(tenantId) { }
    public MemberSequence(Guid id, Guid tenantId) : base(id, tenantId) { }
}
