namespace LMS.BuildingBlocks.Domain.Entities.Library;

public class Library : BaseTenantEntity
{
    public Guid InstitutionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Central"; // Central, Departmental, Digital, Branch, Research
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
    public bool IsActive { get; set; } = true;

    public Institution? Institution { get; set; }
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public Library() : base() { }
    public Library(Guid tenantId) : base(tenantId) { }
    public Library(Guid id, Guid tenantId) : base(id, tenantId) { }
}
