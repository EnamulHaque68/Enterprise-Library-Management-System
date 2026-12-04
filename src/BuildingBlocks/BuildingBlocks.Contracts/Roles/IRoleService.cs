using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Roles;

public interface IRoleService
{
    Task<Result<IReadOnlyCollection<RoleSummaryDto>>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<Result<RoleDetailDto>> GetRoleByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<RoleDetailDto>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<RoleDetailDto>> UpdateRoleAsync(Guid id, UpdateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteRoleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateRolePermissionsAsync(Guid roleId, List<Guid> permissionIds, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<PermissionDto>>> GetPermissionsAsync(CancellationToken cancellationToken = default);
}
