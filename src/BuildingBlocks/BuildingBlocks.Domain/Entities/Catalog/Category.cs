namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Category : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public ICollection<Book> Books { get; set; } = new List<Book>();

    public Category() : base() { }
    public Category(Guid tenantId) : base(tenantId) { }
    public Category(Guid id, Guid tenantId) : base(id, tenantId) { }
}
