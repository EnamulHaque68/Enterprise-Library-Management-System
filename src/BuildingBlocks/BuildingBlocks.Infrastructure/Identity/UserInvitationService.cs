using System.Security.Cryptography;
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

public class UserInvitationService : IUserInvitationService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ILogger<UserInvitationService> _logger;

    public UserInvitationService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IPasswordHasherService passwordHasher,
        ILogger<UserInvitationService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyCollection<UserInvitationDto>>> GetInvitationsAsync(CancellationToken cancellationToken = default)
    {
        var query = _context.UserInvitations
            .AsNoTracking()
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(ui => ui.TenantId == _tenantContext.TenantId);
        }

        var invitations = await query
            .OrderByDescending(ui => ui.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var roleIds = invitations.Select(ui => ui.RoleId).Distinct().ToList();
        var roles = await _context.Roles
            .AsNoTracking()
            .Where(r => roleIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken);

        var dtos = invitations.Select(ui => new UserInvitationDto
        {
            Id = ui.Id,
            TenantId = ui.TenantId,
            BranchId = ui.BranchId,
            Email = ui.Email,
            RoleId = ui.RoleId,
            RoleName = roles.TryGetValue(ui.RoleId, out var roleName) ? roleName : "Unknown",
            Token = ui.Token,
            ExpiresAtUtc = ui.ExpiresAtUtc,
            IsAccepted = ui.IsAccepted,
            AcceptedAtUtc = ui.AcceptedAtUtc,
            IsRevoked = ui.IsRevoked,
            RevokedAtUtc = ui.RevokedAtUtc,
            InvitedByUserId = ui.InvitedByUserId,
            CreatedAtUtc = ui.CreatedAtUtc,
            IsValid = ui.IsValid
        }).ToList();

        return Result.Success<IReadOnlyCollection<UserInvitationDto>>(dtos);
    }

    public async Task<Result<UserInvitationDto>> CreateInvitationAsync(CreateInvitationRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result.Failure<UserInvitationDto>(Error.Validation("Invitation.EmailRequired", "Email is required."));
        }

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);
        if (role == null)
        {
            return Result.Failure<UserInvitationDto>(Error.NotFound("Role.NotFound", "The specified role does not exist."));
        }

        if (!_tenantContext.IsBypassEnabled)
        {
            if (role.TenantId.HasValue && role.TenantId != _tenantContext.TenantId)
            {
                return Result.Failure<UserInvitationDto>(Error.Forbidden("Role.CrossTenantAccess", "Cannot invite a user to a role from another institution."));
            }
            if (role.Scope == "Platform")
            {
                return Result.Failure<UserInvitationDto>(Error.Forbidden("Role.PlatformScopeForbidden", "Tenant users cannot be invited into Platform roles."));
            }
        }

        var tenantId = _tenantContext.IsBypassEnabled ? null : _tenantContext.TenantId;
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        // Check if active user already exists with this email
        var userExists = await _context.Users
            .AnyAsync(u => u.TenantId == tenantId && u.NormalizedEmail == normalizedEmail, cancellationToken);
        if (userExists)
        {
            return Result.Failure<UserInvitationDto>(Error.Conflict("Invitation.UserAlreadyExists", "A user with this email already exists in this institution."));
        }

        // Check if an unexpired, unaccepted, unrevoked invitation exists
        var pendingInvite = await _context.UserInvitations
            .AnyAsync(ui => ui.TenantId == tenantId &&
                            ui.NormalizedEmail == normalizedEmail &&
                            !ui.IsAccepted &&
                            !ui.IsRevoked &&
                            ui.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);
        if (pendingInvite)
        {
            return Result.Failure<UserInvitationDto>(Error.Conflict("Invitation.PendingInviteExists", "An active invitation has already been sent to this email address."));
        }

        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToHexString(tokenBytes).ToLowerInvariant();

        var invitation = new UserInvitation
        {
            TenantId = tenantId,
            BranchId = request.BranchId,
            Email = request.Email.Trim().ToLowerInvariant(),
            NormalizedEmail = normalizedEmail,
            RoleId = request.RoleId,
            Token = token,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            IsAccepted = false,
            IsRevoked = false,
            InvitedByUserId = _currentUser.UserId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.UserInvitations.AddAsync(invitation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Invitation created for {Email} with role {RoleId} in Tenant {TenantId}", invitation.Email, invitation.RoleId, invitation.TenantId);

        var dto = new UserInvitationDto
        {
            Id = invitation.Id,
            TenantId = invitation.TenantId,
            BranchId = invitation.BranchId,
            Email = invitation.Email,
            RoleId = invitation.RoleId,
            RoleName = role.Name,
            Token = invitation.Token,
            ExpiresAtUtc = invitation.ExpiresAtUtc,
            IsAccepted = false,
            IsRevoked = false,
            InvitedByUserId = invitation.InvitedByUserId,
            CreatedAtUtc = invitation.CreatedAtUtc,
            IsValid = true
        };

        return Result.Success(dto);
    }

    public async Task<Result<UserDetailDto>> AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("Invitation.TokenRequired", "Invitation token is required."));
        }

        var invitation = await _context.UserInvitations
            .FirstOrDefaultAsync(ui => ui.Token == request.Token.Trim(), cancellationToken);

        if (invitation == null || !invitation.IsValid)
        {
            return Result.Failure<UserDetailDto>(Error.Validation("Invitation.Invalid", "Invitation token is invalid, expired, or has already been used."));
        }

        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("User.UsernameRequired", "Username is required."));
        }

        if (!_passwordHasher.ValidatePasswordPolicy(request.Password, out var errors))
        {
            return Result.Failure<UserDetailDto>(Error.Validation("User.WeakPassword", string.Join(" ", errors)));
        }

        var normalizedUsername = request.Username.Trim().ToUpperInvariant();
        var usernameExists = await _context.Users
            .AnyAsync(u => u.TenantId == invitation.TenantId && u.NormalizedUsername == normalizedUsername, cancellationToken);
        if (usernameExists)
        {
            return Result.Failure<UserDetailDto>(Error.Conflict("User.UsernameExists", "Username is already taken in this institution."));
        }

        var user = new User
        {
            TenantId = invitation.TenantId,
            BranchId = invitation.BranchId,
            Username = request.Username.Trim(),
            NormalizedUsername = normalizedUsername,
            Email = invitation.Email,
            NormalizedEmail = invitation.NormalizedEmail,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            IsActive = true,
            EmailConfirmed = true,
            LockoutEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        user.UserRoles.Add(new UserRole(user.Id, invitation.RoleId, invitation.TenantId));

        invitation.IsAccepted = true;
        invitation.AcceptedAtUtc = DateTime.UtcNow;
        invitation.LastModifiedAtUtc = DateTime.UtcNow;

        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Invitation accepted: User {UserId} created from token {Token}", user.Id, invitation.Token);

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == invitation.RoleId, cancellationToken);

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
            CreatedAtUtc = user.CreatedAtUtc,
            Roles = role != null ? new List<string> { role.Name } : new List<string>()
        };

        return Result.Success(dto);
    }

    public async Task<Result<bool>> RevokeInvitationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invitation = await _context.UserInvitations.FirstOrDefaultAsync(ui => ui.Id == id, cancellationToken);
        if (invitation == null)
        {
            return Result.Failure<bool>(Error.NotFound("Invitation.NotFound", "Invitation not found."));
        }

        if (!_tenantContext.IsBypassEnabled && invitation.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Invitation.CrossTenantAccess", "Access denied."));
        }

        if (invitation.IsAccepted)
        {
            return Result.Failure<bool>(Error.Conflict("Invitation.AlreadyAccepted", "Cannot revoke an invitation that has already been accepted."));
        }

        invitation.IsRevoked = true;
        invitation.RevokedAtUtc = DateTime.UtcNow;
        invitation.LastModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Invitation {InvitationId} revoked", id);

        return Result.Success(true);
    }
}
