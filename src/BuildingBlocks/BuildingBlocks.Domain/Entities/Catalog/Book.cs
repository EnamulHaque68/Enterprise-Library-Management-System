namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Book : BaseTenantEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ISBN13 { get; set; }
    public string? ISBN10 { get; set; }
    public string? Edition { get; set; }
    public int? PublicationYear { get; set; }
    public string Language { get; set; } = "English";
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public Guid? PublisherId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ClassificationId { get; set; }
    public string? ClassificationNumber { get; set; }
    public string Status { get; set; } = "Active"; // Active, Archived, Draft
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Publisher? Publisher { get; set; }
    public Category? Category { get; set; }
    public Classification? Classification { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy> Copies { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy>();

    public Book() : base() { }
    public Book(Guid tenantId) : base(tenantId) { }
    public Book(Guid id, Guid tenantId) : base(id, tenantId) { }
}
