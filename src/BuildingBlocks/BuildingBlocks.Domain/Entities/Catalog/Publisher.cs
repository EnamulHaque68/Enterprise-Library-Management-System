namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class Publisher : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive

    public ICollection<Book> Books { get; set; } = new List<Book>();

    public Publisher() : base() { }
    public Publisher(Guid tenantId) : base(tenantId) { }
    public Publisher(Guid id, Guid tenantId) : base(id, tenantId) { }
}
