namespace LMS.BuildingBlocks.Domain.Entities;

public abstract class BaseTenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }

    protected BaseTenantEntity(Guid id, Guid tenantId) : base(id)
    {
        TenantId = tenantId;
    }

    protected BaseTenantEntity(Guid tenantId) : base()
    {
        TenantId = tenantId;
    }

    protected BaseTenantEntity() : base()
    {
    }
}
