using System.Security.Cryptography;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Roles;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ILogger<UserService> _logger;

    public UserService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IPasswordHasherService _passwordHasher,
        ILogger<UserService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        this._passwordHasher = _passwordHasher;
        _logger = logger;
    }

    public async Task<Result<PagedList<UserSummaryDto>>> GetUsersAsync(UserFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(u => u.TenantId == _tenantContext.TenantId);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term) ||
                u.Username.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term));
        }

        if (request.RoleId.HasValue)
        {
            query = query.Where(u => u.UserRoles.Any(ur => ur.RoleId == request.RoleId.Value));
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        if (request.BranchId.HasValue)
        {
            query = query.Where(u => u.BranchId == request.BranchId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderByDescending(u => u.CreatedAtUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = users.Select(u => new UserSummaryDto
        {
            Id = u.Id,
            TenantId = u.TenantId,
            BranchId = u.BranchId,
            Username = u.Username,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            PhoneNumber = u.PhoneNumber,
            IsActive = u.IsActive,
            EmailConfirmed = u.EmailConfirmed,
            CreatedAtUtc = u.CreatedAtUtc,
            LastLoginAtUtc = u.LastLoginAtUtc,
            Roles = u.UserRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.Name)
                .ToList()
        }).ToList();

        return Result.Success(new PagedList<UserSummaryDto>(dtos, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<UserDetailDto>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(r => r!.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(u => u.TenantId == _tenantContext.TenantId);
        }

        var user = await query.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null)
        {
            return Result.Failure<UserDetailDto>(Error.NotFound("User.NotFound", "User not found or access denied."));
        }

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role!.Name)
            .Distinct()
            .ToList();

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null)
            .SelectMany(ur => ur.Role!.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission!.Code)
            .Distinct()
            .ToList();

        var dto = new UserDetailDto
        {
            Id = user.Id,
            TenantId = user.TenantId,
            BranchId = user.BranchId,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            AccessFailedCount = user.AccessFailedCount,
            LockoutEnabled = user.LockoutEnabled,
            LockoutEndUtc = user.LockoutEndUtc,
            LastLoginAtUtc = user.LastLoginAtUtc,
            CreatedAtUtc = user.CreatedAtUtc,
            LastModifiedAtUtc = user.LastModifiedAtUtc,
            Roles = roles,
            Permissions = permissions
        };

        return Result.Success(dto);
    }

    public async Task<Result<UserDetailDto>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("User.UsernameRequired", "Username is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("User.EmailRequired", "Email is required."));
        }

        if (!_passwordHasher.ValidatePasswordPolicy(request.Password, out var errors))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("User.WeakPassword", string.Join(" ", errors)));
        }

        var tenantId = _tenantContext.IsBypassEnabled ? null : _tenantContext.TenantId;
        var normalizedUsername = request.Username.Trim().ToUpperInvariant();
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        // Check uniqueness within the tenant
        var usernameExists = await _context.Users
            .AnyAsync(u => u.TenantId == tenantId && u.NormalizedUsername == normalizedUsername, cancellationToken);
        if (usernameExists)
        {
            return Result.Failure<UserDetailDto>(Error.Conflict("User.UsernameExists", "Username is already in use within this institution."));
        }

        var emailExists = await _context.Users
            .AnyAsync(u => u.TenantId == tenantId && u.NormalizedEmail == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            return Result.Failure<UserDetailDto>(Error.Conflict("User.EmailExists", "Email is already registered within this institution."));
        }

        var user = new User
        {
            TenantId = tenantId,
            BranchId = request.BranchId,
            Username = request.Username.Trim(),
            NormalizedUsername = normalizedUsername,
            Email = request.Email.Trim().ToLowerInvariant(),
            NormalizedEmail = normalizedEmail,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            IsActive = true,
            EmailConfirmed = true,
            LockoutEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Assign Roles
        if (request.RoleIds != null && request.RoleIds.Count > 0)
        {
            foreach (var roleId in request.RoleIds)
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
                if (role == null)
                {
                    return Result.Failure<UserDetailDto>(Error.NotFound("Role.NotFound", $"Role '{roleId}' does not exist."));
                }

                // Verify tenant role isolation
                if (!_tenantContext.IsBypassEnabled)
                {
                    if (role.TenantId.HasValue && role.TenantId != _tenantContext.TenantId)
                    {
                        return Result.Failure<UserDetailDto>(Error.Forbidden("Role.CrossTenantAssignment", "Cannot assign a role belonging to another institution."));
                    }
                    if (role.Scope == "Platform")
                    {
                        return Result.Failure<UserDetailDto>(Error.Forbidden("Role.PlatformScopeForbidden", "Tenant users cannot be assigned Platform scope roles."));
                    }
                }

                user.UserRoles.Add(new UserRole(user.Id, role.Id, tenantId));
            }
        }

        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User created: {Username} (ID: {UserId}, Tenant: {TenantId})", user.Username, user.Id, user.TenantId);

        return await GetUserByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result<UserDetailDto>> UpdateUserAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            return Result.Failure<UserDetailDto>(Error.NotFound("User.NotFound", "User not found."));
        }

        if (!_tenantContext.IsBypassEnabled && user.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<UserDetailDto>(Error.Forbidden("User.CrossTenantAccess", "Access denied."));
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.BranchId = request.BranchId;
        user.LastModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetUserByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result<bool>> UpdateUserStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null)
        {
            return Result.Failure<bool>(Error.NotFound("User.NotFound", "User not found."));
        }

        if (!_tenantContext.IsBypassEnabled && user.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("User.CrossTenantAccess", "Access denied."));
        }

        if (_currentUser.UserId.HasValue && _currentUser.UserId.Value == id && !isActive)
        {
            return Result.Failure<bool>(Error.Conflict("User.CannotDeactivateSelf", "Administrators cannot deactivate their own account."));
        }

        user.IsActive = isActive;
        user.LastModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("User status updated: ID {UserId}, IsActive: {IsActive}", user.Id, isActive);

        return Result.Success(true);
    }

    public async Task<Result<bool>> AssignRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return Result.Failure<bool>(Error.NotFound("User.NotFound", "User not found."));
        }

        if (!_tenantContext.IsBypassEnabled && user.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("User.CrossTenantAccess", "Access denied."));
        }

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
        if (role == null)
        {
            return Result.Failure<bool>(Error.NotFound("Role.NotFound", "Role not found."));
        }

        if (!_tenantContext.IsBypassEnabled)
        {
            if (role.TenantId.HasValue && role.TenantId != _tenantContext.TenantId)
            {
                return Result.Failure<bool>(Error.Forbidden("Role.CrossTenantAssignment", "Cannot assign a role belonging to another institution."));
            }
            if (role.Scope == "Platform")
            {
                return Result.Failure<bool>(Error.Forbidden("Role.PlatformScopeForbidden", "Tenant users cannot be assigned Platform scope roles."));
            }
        }

        if (user.UserRoles.Any(ur => ur.RoleId == roleId))
        {
            return Result.Success(true); // Already assigned
        }

        var userRole = new UserRole(userId, roleId, user.TenantId);
        await _context.UserRoles.AddAsync(userRole, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role {RoleId} assigned to User {UserId}", roleId, userId);
        return Result.Success(true);
    }

    public async Task<Result<bool>> RemoveRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<bool>(Error.NotFound("User.NotFound", "User not found."));
        }

        if (!_tenantContext.IsBypassEnabled && user.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("User.CrossTenantAccess", "Access denied."));
        }

        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);

        if (userRole == null)
        {
            return Result.Success(true);
        }

        _context.UserRoles.Remove(userRole);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role {RoleId} removed from User {UserId}", roleId, userId);
        return Result.Success(true);
    }

    public async Task<Result<IReadOnlyCollection<string>>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(r => r!.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return Result.Failure<IReadOnlyCollection<string>>(Error.NotFound("User.NotFound", "User not found."));
        }

        if (!_tenantContext.IsBypassEnabled && user.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<IReadOnlyCollection<string>>(Error.Forbidden("User.CrossTenantAccess", "Access denied."));
        }

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null && ur.Role.IsActive)
            .SelectMany(ur => ur.Role!.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission!.Code)
            .Distinct()
            .ToList();

        return Result.Success<IReadOnlyCollection<string>>(permissions);
    }
}
