namespace LMS.BuildingBlocks.Domain.Entities.Library;

public class Branch : BaseTenantEntity
{
    public Guid LibraryId { get; set; }
    public Guid InstitutionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }
    public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
    public bool IsActive { get; set; } = true;

    public Library? Library { get; set; }
    public Institution? Institution { get; set; }
    public ICollection<OperatingHour> OperatingHours { get; set; } = new List<OperatingHour>();
    public ICollection<Location> Locations { get; set; } = new List<Location>();
    public ICollection<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy> Copies { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy>();
    public ICollection<LMS.BuildingBlocks.Domain.Entities.Inventory.StocktakeSession> StocktakeSessions { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Inventory.StocktakeSession>();
    public ICollection<LMS.BuildingBlocks.Domain.Entities.Members.Member> Members { get; set; } = new List<LMS.BuildingBlocks.Domain.Entities.Members.Member>();

    public Branch() : base() { }
    public Branch(Guid tenantId) : base(tenantId) { }
    public Branch(Guid id, Guid tenantId) : base(id, tenantId) { }
}
