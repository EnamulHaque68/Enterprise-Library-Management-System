namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class AccessionSequence : BaseTenantEntity
{
    public string Prefix { get; set; } = "ACC";
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public long LastNumber { get; set; } = 0;
    public byte[]? RowVersion { get; set; }

    public AccessionSequence() : base() { }
    public AccessionSequence(Guid tenantId) : base(tenantId) { }
    public AccessionSequence(Guid id, Guid tenantId) : base(id, tenantId) { }
}
