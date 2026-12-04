namespace LMS.BuildingBlocks.Domain.Entities.Identity;

public class Role : BaseEntity
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Scope { get; set; } = "Tenant"; // Platform, Tenant, Branch
    public bool IsSystemRole { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public Role() : base() { }
    public Role(Guid id) : base(id) { }
}
