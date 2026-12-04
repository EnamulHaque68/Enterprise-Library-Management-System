namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Classification : BaseTenantEntity
{
    public string System { get; set; } = "DDC"; // DDC, LCC, UDC
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentClassificationId { get; set; }
    public bool IsActive { get; set; } = true;

    public Classification? ParentClassification { get; set; }
    public ICollection<Classification> SubClassifications { get; set; } = new List<Classification>();
    public ICollection<Book> Books { get; set; } = new List<Book>();

    public Classification() : base() { }
    public Classification(Guid tenantId) : base(tenantId) { }
    public Classification(Guid id, Guid tenantId) : base(id, tenantId) { }
}
