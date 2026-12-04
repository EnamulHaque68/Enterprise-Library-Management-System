using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Roles;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Identity;

public class RoleService : IRoleService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<RoleService> _logger;

    public RoleService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<RoleService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyCollection<RoleSummaryDto>>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        var query = _context.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            // Tenant sees tenant-specific roles + non-platform system roles
            query = query.Where(r => r.TenantId == _tenantContext.TenantId || (r.TenantId == null && r.Scope != "Platform"));
        }

        var roles = await query.OrderBy(r => r.Name).ToListAsync(cancellationToken);

        // Fetch user count per role
        var roleIds = roles.Select(r => r.Id).ToList();
        var userCounts = await _context.UserRoles
            .Where(ur => roleIds.Contains(ur.RoleId))
            .GroupBy(ur => ur.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count, cancellationToken);

        var dtos = roles.Select(r => new RoleSummaryDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            Name = r.Name,
            Description = r.Description,
            Scope = r.Scope,
            IsSystemRole = r.IsSystemRole,
            IsActive = r.IsActive,
            UserCount = userCounts.TryGetValue(r.Id, out var count) ? count : 0,
            PermissionCount = r.RolePermissions.Count
        }).ToList();

        return Result.Success<IReadOnlyCollection<RoleSummaryDto>>(dtos);
    }

    public async Task<Result<RoleDetailDto>> GetRoleByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (role == null)
        {
            return Result.Failure<RoleDetailDto>(Error.NotFound("Role.NotFound", "Role not found."));
        }

        if (!_tenantContext.IsBypassEnabled)
        {
            if (role.TenantId.HasValue && role.TenantId != _tenantContext.TenantId)
            {
                return Result.Failure<RoleDetailDto>(Error.NotFound("Role.NotFound", "Role not found."));
            }
            if (role.Scope == "Platform")
            {
                return Result.Failure<RoleDetailDto>(Error.Forbidden("Role.PlatformAccessForbidden", "Platform roles cannot be accessed by tenant administrators."));
            }
        }

        var userCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == id, cancellationToken);

        var dto = new RoleDetailDto
        {
            Id = role.Id,
            TenantId = role.TenantId,
            Name = role.Name,
            Description = role.Description,
            Scope = role.Scope,
            IsSystemRole = role.IsSystemRole,
            IsActive = role.IsActive,
            UserCount = userCount,
            Permissions = role.RolePermissions
                .Where(rp => rp.Permission != null)
                .Select(rp => new PermissionDto
                {
                    Id = rp.Permission!.Id,
                    Code = rp.Permission.Code,
                    Name = rp.Permission.Name,
                    Module = rp.Permission.Module,
                    Description = rp.Permission.Description
                })
                .OrderBy(p => p.Module)
                .ThenBy(p => p.Code)
                .ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<RoleDetailDto>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<RoleDetailDto>(Error.Validation("Role.NameRequired", "Role name is required."));
        }

        var tenantId = _tenantContext.IsBypassEnabled ? null : _tenantContext.TenantId;
        var normalizedName = request.Name.Trim().ToUpperInvariant();

        var exists = await _context.Roles
            .AnyAsync(r => r.TenantId == tenantId && r.NormalizedName == normalizedName, cancellationToken);
        if (exists)
        {
            return Result.Failure<RoleDetailDto>(Error.Conflict("Role.NameExists", "A role with this name already exists in this institution."));
        }

        var scope = string.IsNullOrWhiteSpace(request.Scope) ? "Tenant" : request.Scope.Trim();
        if (!_tenantContext.IsBypassEnabled && scope == "Platform")
        {
            return Result.Failure<RoleDetailDto>(Error.Forbidden("Role.PlatformScopeForbidden", "Tenant users cannot create Platform-scoped roles."));
        }

        var role = new Role
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            NormalizedName = normalizedName,
            Description = request.Description?.Trim() ?? string.Empty,
            Scope = scope,
            IsSystemRole = false,
            IsActive = true
        };

        if (request.PermissionIds != null && request.PermissionIds.Count > 0)
        {
            var validPermissions = await _context.Permissions
                .Where(p => request.PermissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            foreach (var perm in validPermissions)
            {
                role.RolePermissions.Add(new RolePermission(role.Id, perm.Id));
            }
        }

        await _context.Roles.AddAsync(role, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role created: {RoleName} (ID: {RoleId}, Tenant: {TenantId})", role.Name, role.Id, role.TenantId);

        return await GetRoleByIdAsync(role.Id, cancellationToken);
    }

    public async Task<Result<RoleDetailDto>> UpdateRoleAsync(Guid id, UpdateRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (role == null)
        {
            return Result.Failure<RoleDetailDto>(Error.NotFound("Role.NotFound", "Role not found."));
        }

        if (!_tenantContext.IsBypassEnabled && role.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<RoleDetailDto>(Error.Forbidden("Role.CrossTenantAccess", "Access denied."));
        }

        if (role.IsSystemRole)
        {
            return Result.Failure<RoleDetailDto>(Error.Conflict("Role.SystemRoleCannotBeRenamed", "System roles cannot be modified."));
        }

        var normalizedName = request.Name.Trim().ToUpperInvariant();
        var nameConflict = await _context.Roles
            .AnyAsync(r => r.Id != id && r.TenantId == role.TenantId && r.NormalizedName == normalizedName, cancellationToken);
        if (nameConflict)
        {
            return Result.Failure<RoleDetailDto>(Error.Conflict("Role.NameExists", "A role with this name already exists in this institution."));
        }

        role.Name = request.Name.Trim();
        role.NormalizedName = normalizedName;
        role.Description = request.Description?.Trim() ?? string.Empty;
        role.Scope = request.Scope;
        role.IsActive = request.IsActive;
        role.LastModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetRoleByIdAsync(role.Id, cancellationToken);
    }

    public async Task<Result<bool>> DeleteRoleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (role == null)
        {
            return Result.Failure<bool>(Error.NotFound("Role.NotFound", "Role not found."));
        }

        if (role.IsSystemRole)
        {
            return Result.Failure<bool>(Error.Conflict("Role.SystemRoleCannotBeDeleted", "System roles cannot be deleted."));
        }

        if (!_tenantContext.IsBypassEnabled && role.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Role.CrossTenantAccess", "Access denied."));
        }

        var inUse = await _context.UserRoles.AnyAsync(ur => ur.RoleId == id, cancellationToken);
        if (inUse)
        {
            return Result.Failure<bool>(Error.Conflict("Role.InUse", "Cannot delete a role that is currently assigned to users. Revoke assignments first."));
        }

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role deleted: {RoleName} (ID: {RoleId})", role.Name, role.Id);
        return Result.Success(true);
    }

    public async Task<Result<bool>> UpdateRolePermissionsAsync(Guid roleId, List<Guid> permissionIds, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
        {
            return Result.Failure<bool>(Error.NotFound("Role.NotFound", "Role not found."));
        }

        if (!_tenantContext.IsBypassEnabled && role.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Role.CrossTenantAccess", "Access denied."));
        }

        // Remove existing permissions
        _context.RolePermissions.RemoveRange(role.RolePermissions);

        // Add new permissions
        if (permissionIds != null && permissionIds.Count > 0)
        {
            var validPermissions = await _context.Permissions
                .Where(p => permissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            foreach (var perm in validPermissions)
            {
                await _context.RolePermissions.AddAsync(new RolePermission(roleId, perm.Id), cancellationToken);
            }
        }

        role.LastModifiedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role permissions updated for Role {RoleId} ({Count} permissions)", roleId, permissionIds?.Count ?? 0);
        return Result.Success(true);
    }

    public async Task<Result<IReadOnlyCollection<PermissionDto>>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        var permissions = await _context.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Code)
            .Select(p => new PermissionDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Module = p.Module,
                Description = p.Description
            })
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyCollection<PermissionDto>>(permissions);
    }
}
