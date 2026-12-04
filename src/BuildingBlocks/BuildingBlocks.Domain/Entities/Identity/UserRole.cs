namespace LMS.BuildingBlocks.Domain.Entities.Identity;

public class UserRole : IEntity
{
    public Guid? TenantId { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }

    public User? User { get; set; }
    public Role? Role { get; set; }

    public UserRole() { }
    public UserRole(Guid userId, Guid roleId, Guid? tenantId = null)
    {
        UserId = userId;
        RoleId = roleId;
        TenantId = tenantId;
    }

    public object? GetId() => (UserId, RoleId);
}
