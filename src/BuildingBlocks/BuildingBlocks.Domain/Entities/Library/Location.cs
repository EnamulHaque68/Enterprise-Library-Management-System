namespace LMS.BuildingBlocks.Domain.Entities.Library;

public class Location : BaseTenantEntity
{
    public Guid BranchId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Aisle { get; set; }
    public string? Room { get; set; }

    public Branch? Branch { get; set; }
    public ICollection<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy> Copies { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy>();

    public Location() : base() { }
    public Location(Guid tenantId) : base(tenantId) { }
    public Location(Guid id, Guid tenantId) : base(id, tenantId) { }
}
