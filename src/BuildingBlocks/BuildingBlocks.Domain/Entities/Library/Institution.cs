namespace LMS.BuildingBlocks.Domain.Entities.Library;

public class Institution : BaseTenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "University";
    public string? Description { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? StateOrProvince { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? LogoUrl { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
    public bool IsActive { get; set; } = true;

    public ICollection<Library> Libraries { get; set; } = new List<Library>();

    public Institution() : base() { }
    public Institution(Guid tenantId) : base(tenantId) { }
    public Institution(Guid id, Guid tenantId) : base(id, tenantId) { }
}
