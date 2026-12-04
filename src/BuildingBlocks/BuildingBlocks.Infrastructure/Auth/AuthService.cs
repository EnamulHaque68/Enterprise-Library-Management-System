using System.Security.Cryptography;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LMS.BuildingBlocks.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly LmsDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantStore? _tenantStore;
    private readonly LockoutOptions _lockoutOptions;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        LmsDbContext context,
        IPasswordHasherService passwordHasher,
        ITokenService tokenService,
        IEmailService emailService,
        ITenantContext tenantContext,
        IOptions<LockoutOptions> lockoutOptions,
        ILogger<AuthService> logger,
        ITenantStore? tenantStore = null)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _emailService = emailService;
        _tenantContext = tenantContext;
        _tenantStore = tenantStore;
        _lockoutOptions = lockoutOptions.Value;
        _logger = logger;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.UsernameOrEmail) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new AuthResponse(false, null, null, null, null, "Username/email and password are required.");
        }

        var normalized = request.UsernameOrEmail.Trim().ToUpperInvariant();
        var targetTenantId = request.TenantId ?? _tenantContext.TenantId;

        // 1. Query User matching credentials within tenant scope or platform SuperAdmin
        User? user = null;

        if (targetTenantId.HasValue && targetTenantId.Value != Guid.Empty)
        {
            // Verify tenant is not suspended
            if (_tenantStore != null)
            {
                var tenantInfo = await _tenantStore.GetByIdAsync(targetTenantId.Value, cancellationToken);
                if (tenantInfo != null && 
                    (string.Equals(tenantInfo.Status, "Suspended", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(tenantInfo.Status, "Inactive", StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogWarning("Login rejected: Target tenant '{TenantId}' is suspended.", targetTenantId.Value);
                    return new AuthResponse(false, null, null, null, null, "The tenant organization is suspended. Access is prohibited.");
                }
            }

            user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => 
                    (u.NormalizedEmail == normalized || u.NormalizedUsername == normalized) && 
                    u.TenantId == targetTenantId.Value, cancellationToken);

            // Allow platform SuperAdmin (TenantId == null) to authenticate even if a tenant is resolved
            if (user == null)
            {
                user = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => 
                        (u.NormalizedEmail == normalized || u.NormalizedUsername == normalized) && 
                        u.TenantId == null, cancellationToken);
            }
        }
        else
        {
            // First check for Platform SuperAdmin (TenantId == null)
            user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => 
                    (u.NormalizedEmail == normalized || u.NormalizedUsername == normalized) && 
                    u.TenantId == null, cancellationToken);

            // If not found as SuperAdmin and exactly one tenant account matches across the platform
            if (user == null)
            {
                var matchingUsers = await _context.Users
                    .Include(u => u.UserRoles)
                    .Where(u => u.NormalizedEmail == normalized || u.NormalizedUsername == normalized)
                    .Take(2)
                    .ToListAsync(cancellationToken);

                if (matchingUsers.Count == 1)
                {
                    user = matchingUsers[0];
                }
                else if (matchingUsers.Count > 1)
                {
                    _logger.LogInformation("Multiple tenant memberships detected for identifier '{Identifier}'. Tenant selection required.", normalized);
                    return new AuthResponse(false, null, null, null, null, "Multiple institutional accounts found. Please provide your institutional tenant identifier.");
                }
            }
        }

        if (user == null)
        {
            _logger.LogWarning("Login failed: User '{Identifier}' not found.", normalized);
            return new AuthResponse(false, null, null, null, null, "Invalid username/email or password.");
        }

        // 2. Validate Account Status
        if (!user.IsActive)
        {
            _logger.LogWarning("Login failed: Account '{UserId}' is deactivated.", user.Id);
            return new AuthResponse(false, null, null, null, null, "Account is deactivated. Please contact your administrator.");
        }

        // 3. Validate Account Lockout
        if (user.LockoutEnabled && user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > DateTime.UtcNow)
        {
            var remaining = Math.Ceiling((user.LockoutEndUtc.Value - DateTime.UtcNow).TotalMinutes);
            _logger.LogWarning("Login failed: Account '{UserId}' is locked until {LockoutEnd}.", user.Id, user.LockoutEndUtc.Value);
            return new AuthResponse(false, null, null, null, null, $"Account is temporarily locked. Please try again in {remaining} minute(s).");
        }

        // 4. Validate Password
        var passwordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
        if (!passwordValid)
        {
            _logger.LogWarning("Login failed: Invalid password for user '{UserId}'.", user.Id);

            if (user.LockoutEnabled)
            {
                user.AccessFailedCount++;
                if (user.AccessFailedCount >= _lockoutOptions.MaxFailedAccessAttempts)
                {
                    user.LockoutEndUtc = DateTime.UtcNow.AddMinutes(_lockoutOptions.DefaultLockoutTimeSpanMinutes);
                    _logger.LogWarning("Account '{UserId}' locked out due to {Count} failed attempts.", user.Id, user.AccessFailedCount);
                    await _emailService.SendAccountLockedAlertAsync(user.Email, cancellationToken);
                }
                await _context.SaveChangesAsync(cancellationToken);
            }

            return new AuthResponse(false, null, null, null, null, "Invalid username/email or password.");
        }

        // 5. Successful Login: Reset lockout counters
        user.AccessFailedCount = 0;
        user.LockoutEndUtc = null;
        user.LastLoginAtUtc = DateTime.UtcNow;

        // 6. Fetch Roles & Permissions
        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var roles = await _context.Roles
            .Where(r => roleIds.Contains(r.Id))
            .Select(r => r.Name)
            .ToListAsync(cancellationToken);

        var permissions = await _context.RolePermissions
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Join(_context.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p.Code)
            .Distinct()
            .ToListAsync(cancellationToken);

        // 7. Generate JWT and Refresh Token
        var accessToken = _tokenService.GenerateAccessToken(
            user.Id,
            user.Username,
            user.Email,
            user.TenantId,
            user.BranchId,
            null,
            roles,
            permissions);

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TenantId = user.TenantId,
            Token = _tokenService.GenerateRefreshTokenString(),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_lockoutOptions.DefaultLockoutTimeSpanMinutes > 0 ? 7 : 7),
            CreatedByIp = ipAddress,
            IsRevoked = false
        };

        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User '{UserId}' authenticated successfully. TenantId: '{TenantId}'.", user.Id, user.TenantId);

        var userDto = new UserDto(
            user.Id,
            user.TenantId,
            user.BranchId,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            roles,
            permissions);

        return new AuthResponse(true, accessToken, refreshToken.Token, refreshToken.ExpiresAtUtc, userDto, "Authentication successful.");
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new AuthResponse(false, null, null, null, null, "Email and password are required.");
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return new AuthResponse(false, null, null, null, null, "First name and last name are required.");
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var emailExists = await _context.Users.IgnoreQueryFilters()
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            return new AuthResponse(false, null, null, null, null, "An account with this email address already exists.");
        }

        var username = !string.IsNullOrWhiteSpace(request.Username) ? request.Username.Trim() : request.Email.Split('@')[0].Trim();
        var normalizedUsername = username.ToUpperInvariant();

        var usernameExists = await _context.Users.IgnoreQueryFilters()
            .AnyAsync(u => u.NormalizedUsername == normalizedUsername, cancellationToken);

        if (usernameExists)
        {
            username = $"{username}{new Random().Next(100, 999)}";
            normalizedUsername = username.ToUpperInvariant();
        }

        var targetTenantId = request.TenantId ?? _tenantContext.TenantId ?? Guid.Parse("00000000-0000-0000-0000-000000000001");
        var userId = Guid.NewGuid();

        var user = new User(userId)
        {
            TenantId = targetTenantId,
            Username = username,
            NormalizedUsername = normalizedUsername,
            Email = request.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = !string.IsNullOrWhiteSpace(request.PhoneNumber) ? request.PhoneNumber.Trim() : "+880 1712-000000",
            EmailConfirmed = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(request.Password);
        await _context.Users.AddAsync(user, cancellationToken);

        // Assign Member / Patron role
        var patronRole = await _context.Roles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.NormalizedName == "MEMBER" || r.NormalizedName == "PATRON", cancellationToken);

        if (patronRole != null)
        {
            await _context.UserRoles.AddAsync(new UserRole(user.Id, patronRole.Id, targetTenantId), cancellationToken);
        }

        // Provision library Member record & digital card
        var defaultBranch = await _context.Branches.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.TenantId == targetTenantId && !b.IsDeleted, cancellationToken)
            ?? await _context.Branches.IgnoreQueryFilters().FirstOrDefaultAsync(b => !b.IsDeleted, cancellationToken);
        var defaultInst = await _context.Institutions.IgnoreQueryFilters().FirstOrDefaultAsync(i => i.TenantId == targetTenantId && !i.IsDeleted, cancellationToken)
            ?? await _context.Institutions.IgnoreQueryFilters().FirstOrDefaultAsync(i => !i.IsDeleted, cancellationToken);
        var standardType = await _context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(mt => mt.Code == "STANDARD" && !mt.IsDeleted, cancellationToken)
            ?? await _context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(mt => !mt.IsDeleted, cancellationToken);

        if (standardType != null)
        {
            var newMember = new Member(Guid.NewGuid(), targetTenantId)
            {
                UserId = user.Id,
                InstitutionId = defaultInst?.Id,
                BranchId = defaultBranch?.Id,
                MembershipTypeId = standardType.Id,
                MembershipNumber = $"MEM-BD-{new Random().Next(1000, 9999)}",
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = !string.IsNullOrWhiteSpace(request.Address) ? request.Address.Trim() : "Dhaka, Bangladesh",
                MemberCategory = "Student",
                Status = "Active",
                MembershipStartDate = DateTime.UtcNow,
                MembershipExpiryDate = DateTime.UtcNow.AddYears(1),
                CreatedAtUtc = DateTime.UtcNow
            };

            var card = new LibraryCard(Guid.NewGuid(), targetTenantId)
            {
                MemberId = newMember.Id,
                CardNumber = $"CARD-BD-{new Random().Next(1000, 9999)}",
                Barcode = $"BC-BD-{new Random().Next(1000, 9999)}",
                IssueDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddYears(1),
                Status = "Active",
                IsPrimary = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.Members.AddAsync(newMember, cancellationToken);
            await _context.LibraryCards.AddAsync(card, cancellationToken);
        }

        // Generate tokens
        var roles = patronRole != null ? new List<string> { patronRole.Name } : new List<string> { "Member" };
        var permissions = new List<string>();

        var accessToken = _tokenService.GenerateAccessToken(
            user.Id,
            user.Username,
            user.Email,
            user.TenantId,
            user.BranchId,
            null,
            roles,
            permissions);

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TenantId = user.TenantId,
            Token = _tokenService.GenerateRefreshTokenString(),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            CreatedByIp = ipAddress,
            IsRevoked = false
        };

        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("New user registered successfully: '{UserId}' ({Email})", user.Id, user.Email);

        var userDto = new UserDto(
            user.Id,
            user.TenantId,
            user.BranchId,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            roles,
            permissions);

        return new AuthResponse(true, accessToken, refreshToken.Token, refreshToken.ExpiresAtUtc, userDto, "Registration successful.");
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return new AuthResponse(false, null, null, null, null, "Refresh token is required.");
        }

        var existingToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken);

        if (existingToken == null)
        {
            _logger.LogWarning("Token refresh failed: token not found.");
            return new AuthResponse(false, null, null, null, null, "Invalid refresh token.");
        }

        // Replay Attack Detection: if token is revoked or already replaced, revoke all tokens for this user!
        if (existingToken.IsRevoked)
        {
            _logger.LogWarning("Potential refresh token replay detected for UserId '{UserId}'! Revoking all tokens.", existingToken.UserId);

            var activeTokens = await _context.RefreshTokens
                .Where(r => r.UserId == existingToken.UserId && !r.IsRevoked)
                .ToListAsync(cancellationToken);

            foreach (var token in activeTokens)
            {
                token.IsRevoked = true;
                token.RevokedAtUtc = DateTime.UtcNow;
                token.RevokedReason = "Revoked due to token family reuse detection";
            }

            await _context.SaveChangesAsync(cancellationToken);
            return new AuthResponse(false, null, null, null, null, "Compromised or already rotated refresh token. All sessions revoked.");
        }

        if (existingToken.IsExpired)
        {
            _logger.LogWarning("Token refresh failed: token is expired for UserId '{UserId}'.", existingToken.UserId);
            return new AuthResponse(false, null, null, null, null, "Refresh token has expired. Please log in again.");
        }

        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == existingToken.UserId, cancellationToken);

        if (user == null || !user.IsActive)
        {
            _logger.LogWarning("Token refresh failed: user not found or inactive.");
            return new AuthResponse(false, null, null, null, null, "User account is inactive or not found.");
        }

        // Rotate Refresh Token
        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            TenantId = user.TenantId,
            Token = _tokenService.GenerateRefreshTokenString(),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            CreatedByIp = ipAddress,
            IsRevoked = false
        };

        existingToken.IsRevoked = true;
        existingToken.RevokedAtUtc = DateTime.UtcNow;
        existingToken.RevokedReason = "Replaced by token rotation";
        existingToken.ReplacedByToken = newRefreshToken.Token;

        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var roles = await _context.Roles
            .Where(r => roleIds.Contains(r.Id))
            .Select(r => r.Name)
            .ToListAsync(cancellationToken);

        var permissions = await _context.RolePermissions
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Join(_context.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p.Code)
            .Distinct()
            .ToListAsync(cancellationToken);

        var newAccessToken = _tokenService.GenerateAccessToken(
            user.Id,
            user.Username,
            user.Email,
            user.TenantId,
            user.BranchId,
            null,
            roles,
            permissions);

        await _context.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token rotated successfully for user '{UserId}'.", user.Id);

        var userDto = new UserDto(
            user.Id,
            user.TenantId,
            user.BranchId,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            roles,
            permissions);

        return new AuthResponse(true, newAccessToken, newRefreshToken.Token, newRefreshToken.ExpiresAtUtc, userDto, "Token rotated successfully.");
    }

    public async Task<bool> RevokeTokenAsync(RevokeTokenRequest request, Guid? currentUserId = null, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken);

            if (token != null && !token.IsRevoked)
            {
                token.IsRevoked = true;
                token.RevokedAtUtc = DateTime.UtcNow;
                token.RevokedReason = "Revoked by user logout";
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
        }
        else if (currentUserId.HasValue)
        {
            return await RevokeAllTokensAsync(currentUserId.Value, cancellationToken);
        }

        return false;
    }

    public async Task<bool> RevokeAllTokensAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(r => r.UserId == userId && !r.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = DateTime.UtcNow;
            token.RevokedReason = "Revoked by user logout-all";
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("All active refresh tokens revoked for user '{UserId}'.", userId);
        return true;
    }

    public async Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return true; // Generic response to prevent enumeration
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail && 
                (request.TenantId == null || u.TenantId == request.TenantId), cancellationToken);

        if (user != null && user.IsActive)
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToHexString(tokenBytes);

            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiresAtUtc = DateTime.UtcNow.AddHours(1);

            await _context.SaveChangesAsync(cancellationToken);
            await _emailService.SendPasswordResetEmailAsync(user.Email, token, cancellationToken);

            _logger.LogInformation("Password reset token generated for user '{UserId}'.", user.Id);
        }

        return true;
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || 
            string.IsNullOrWhiteSpace(request.Token) || 
            string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return false;
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail && 
                u.PasswordResetToken == request.Token && 
                u.PasswordResetTokenExpiresAtUtc > DateTime.UtcNow, cancellationToken);

        if (user == null || !user.IsActive)
        {
            _logger.LogWarning("Password reset rejected: Invalid or expired reset token for '{Email}'.", request.Email);
            return false;
        }

        if (!_passwordHasher.ValidatePasswordPolicy(request.NewPassword, out _))
        {
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAtUtc = null;
        user.PasswordChangedAtUtc = DateTime.UtcNow;
        user.AccessFailedCount = 0;
        user.LockoutEndUtc = null;

        // Invalidate all active refresh tokens upon password reset
        await RevokeAllTokensAsync(user.Id, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Password reset successfully completed for user '{UserId}'.", user.Id);
        return true;
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null || !user.IsActive)
        {
            return false;
        }

        if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            _logger.LogWarning("Change password rejected: Current password incorrect for user '{UserId}'.", userId);
            return false;
        }

        if (!_passwordHasher.ValidatePasswordPolicy(request.NewPassword, out _))
        {
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.PasswordChangedAtUtc = DateTime.UtcNow;

        // Invalidate active sessions
        await RevokeAllTokensAsync(user.Id, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Password changed successfully for user '{UserId}'.", userId);
        return true;
    }

    public async Task<bool> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token))
        {
            return false;
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail && 
                u.EmailVerificationToken == request.Token && 
                u.EmailVerificationTokenExpiresAtUtc > DateTime.UtcNow, cancellationToken);

        if (user == null)
        {
            return false;
        }

        user.EmailConfirmed = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiresAtUtc = null;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Email verified successfully for user '{UserId}'.", user.Id);
        return true;
    }

    public async Task<bool> ResendVerificationAsync(ResendVerificationRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return true;
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail && 
                (request.TenantId == null || u.TenantId == request.TenantId), cancellationToken);

        if (user != null && !user.EmailConfirmed && user.IsActive)
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToHexString(tokenBytes);

            user.EmailVerificationToken = token;
            user.EmailVerificationTokenExpiresAtUtc = DateTime.UtcNow.AddDays(1);

            await _context.SaveChangesAsync(cancellationToken);
            await _emailService.SendEmailVerificationAsync(user.Email, token, cancellationToken);

            _logger.LogInformation("Verification token resent for user '{UserId}'.", user.Id);
        }

        return true;
    }
}
