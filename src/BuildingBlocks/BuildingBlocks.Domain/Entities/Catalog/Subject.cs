namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Subject : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Subject() : base() { }
    public Subject(Guid tenantId) : base(tenantId) { }
    public Subject(Guid id, Guid tenantId) : base(id, tenantId) { }
}
