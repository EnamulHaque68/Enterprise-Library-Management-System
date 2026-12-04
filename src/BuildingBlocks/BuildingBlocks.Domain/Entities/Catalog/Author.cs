namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Author : BaseTenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Nationality { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Website { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

    public Author() : base() { }
    public Author(Guid tenantId) : base(tenantId) { }
    public Author(Guid id, Guid tenantId) : base(id, tenantId) { }
}
