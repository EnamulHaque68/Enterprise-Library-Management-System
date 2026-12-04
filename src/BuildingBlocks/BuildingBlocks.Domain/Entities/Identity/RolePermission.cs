namespace LMS.BuildingBlocks.Domain.Entities.Identity;

public class RolePermission : IEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }

    public Role? Role { get; set; }
    public Permission? Permission { get; set; }

    public RolePermission() { }
    public RolePermission(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public object? GetId() => (RoleId, PermissionId);
}
