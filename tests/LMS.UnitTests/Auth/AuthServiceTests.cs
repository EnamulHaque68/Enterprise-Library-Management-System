using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.UnitTests.Auth;

public class AuthServiceTests
{
    private readonly PasswordHasherService _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;
    private readonly EmailService _emailService;
    private readonly LockoutOptions _lockoutOptions;

    public AuthServiceTests()
    {
        var passwordOptions = Options.Create(new PasswordPolicyOptions());
        _passwordHasher = new PasswordHasherService(passwordOptions);

        var jwtOptions = Options.Create(new JwtOptions
        {
            Issuer = "LMS.TestPlatform",
            Audience = "LMS.TestPlatform.Client",
            SigningKey = "A_Very_Long_And_Secure_Key_For_Testing_Only_32_Chars!"
        });
        _jwtTokenService = new JwtTokenService(jwtOptions);
        _emailService = new EmailService(NullLogger<EmailService>.Instance);

        _lockoutOptions = new LockoutOptions
        {
            MaxFailedAccessAttempts = 3,
            DefaultLockoutTimeSpanMinutes = 15
        };
    }

    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task LoginAsync_ShouldSucceed_WithValidCredentials()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "librarian1",
                NormalizedUsername = "LIBRARIAN1",
                Email = "librarian@stanford.edu",
                NormalizedEmail = "LIBRARIAN@STANFORD.EDU",
                PasswordHash = _passwordHasher.HashPassword("Password123!"),
                FirstName = "Jane",
                LastName = "Doe",
                IsActive = true
            };
            await seedContext.Users.AddAsync(user);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName, tenantContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                tenantContext,
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            var response = await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "Password123!"));

            response.Succeeded.Should().BeTrue();
            response.AccessToken.Should().NotBeNullOrWhiteSpace();
            response.RefreshToken.Should().NotBeNullOrWhiteSpace();
            response.User.Should().NotBeNull();
            response.User!.Email.Should().Be("librarian@stanford.edu");
        }
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WithInvalidPassword_AndIncrementFailedCount()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "librarian1",
                NormalizedUsername = "LIBRARIAN1",
                Email = "librarian@stanford.edu",
                NormalizedEmail = "LIBRARIAN@STANFORD.EDU",
                PasswordHash = _passwordHasher.HashPassword("CorrectPassword123!"),
                FirstName = "Jane",
                LastName = "Doe",
                IsActive = true
            };
            await seedContext.Users.AddAsync(user);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName, tenantContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                tenantContext,
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            var response = await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "WrongPassword!"));

            response.Succeeded.Should().BeFalse();
            response.AccessToken.Should().BeNull();

            var updatedUser = await testContext.Users.FirstAsync(u => u.Email == "librarian@stanford.edu");
            updatedUser.AccessFailedCount.Should().Be(1);
            updatedUser.LockoutEndUtc.Should().BeNull();
        }
    }

    [Fact]
    public async Task LoginAsync_ShouldTriggerLockout_AfterMaxFailedAttempts()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "librarian1",
                NormalizedUsername = "LIBRARIAN1",
                Email = "librarian@stanford.edu",
                NormalizedEmail = "LIBRARIAN@STANFORD.EDU",
                PasswordHash = _passwordHasher.HashPassword("CorrectPassword123!"),
                FirstName = "Jane",
                LastName = "Doe",
                IsActive = true,
                LockoutEnabled = true
            };
            await seedContext.Users.AddAsync(user);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName, tenantContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                tenantContext,
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            // Attempt 1
            await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "WrongPassword!"));
            // Attempt 2
            await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "WrongPassword!"));
            // Attempt 3 -> triggers lockout (MaxFailedAccessAttempts = 3)
            var response = await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "WrongPassword!"));

            response.Succeeded.Should().BeFalse();

            var lockedUser = await testContext.Users.FirstAsync(u => u.Email == "librarian@stanford.edu");
            lockedUser.AccessFailedCount.Should().Be(3);
            lockedUser.LockoutEndUtc.Should().NotBeNull();
            lockedUser.LockoutEndUtc!.Value.Should().BeAfter(DateTime.UtcNow.AddMinutes(10));

            // Attempt with correct password while locked should still fail
            var lockedResponse = await authService.LoginAsync(new LoginRequest("librarian@stanford.edu", "CorrectPassword123!"));
            lockedResponse.Succeeded.Should().BeFalse();
            lockedResponse.Message.Should().Contain("temporarily locked");
        }
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldRotateToken_AndRevokeOldToken()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var initialRefreshToken = "valid-refresh-token-123456";

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "member1",
                NormalizedUsername = "MEMBER1",
                Email = "member@domain.com",
                NormalizedEmail = "MEMBER@DOMAIN.COM",
                PasswordHash = _passwordHasher.HashPassword("Password123!"),
                IsActive = true
            };
            userId = user.Id;

            var refreshToken = new RefreshToken
            {
                UserId = userId,
                TenantId = tenantId,
                Token = initialRefreshToken,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await seedContext.Users.AddAsync(user);
            await seedContext.RefreshTokens.AddAsync(refreshToken);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                new TenantContext(),
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            var response = await authService.RefreshTokenAsync(new RefreshTokenRequest(initialRefreshToken));

            response.Succeeded.Should().BeTrue();
            response.AccessToken.Should().NotBeNullOrWhiteSpace();
            response.RefreshToken.Should().NotBeNullOrWhiteSpace();
            response.RefreshToken.Should().NotBe(initialRefreshToken);

            // Verify old token is revoked
            var oldToken = await testContext.RefreshTokens.FirstAsync(r => r.Token == initialRefreshToken);
            oldToken.IsRevoked.Should().BeTrue();
            oldToken.ReplacedByToken.Should().Be(response.RefreshToken);
        }
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldDetectReplay_AndRevokeAllUserTokens()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var compromisedToken = "compromised-token-123";
        var legitimateActiveToken = "legitimate-token-456";

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "member1",
                NormalizedUsername = "MEMBER1",
                Email = "member@domain.com",
                NormalizedEmail = "MEMBER@DOMAIN.COM",
                PasswordHash = _passwordHasher.HashPassword("Password123!"),
                IsActive = true
            };
            userId = user.Id;

            // Compromised token is already revoked
            var oldRevokedToken = new RefreshToken
            {
                UserId = userId,
                TenantId = tenantId,
                Token = compromisedToken,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                IsRevoked = true,
                RevokedReason = "Replaced by new token"
            };

            // Active legitimate session token
            var activeToken = new RefreshToken
            {
                UserId = userId,
                TenantId = tenantId,
                Token = legitimateActiveToken,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await seedContext.Users.AddAsync(user);
            await seedContext.RefreshTokens.AddRangeAsync(oldRevokedToken, activeToken);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                new TenantContext(),
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            // Attacker presents the already revoked token
            var response = await authService.RefreshTokenAsync(new RefreshTokenRequest(compromisedToken));

            response.Succeeded.Should().BeFalse();
            response.Message.Should().Contain("Compromised or already rotated");

            // Verify family revocation: the previously active token is now revoked too!
            var activeSession = await testContext.RefreshTokens.FirstAsync(r => r.Token == legitimateActiveToken);
            activeSession.IsRevoked.Should().BeTrue();
            activeSession.RevokedReason.Should().Contain("token family reuse detection");
        }
    }

    [Fact]
    public async Task ResetPasswordAsync_WithValidToken_ShouldUpdatePassword_AndRevokeTokens()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var resetToken = "valid-reset-token-xyz";

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "member1",
                NormalizedUsername = "MEMBER1",
                Email = "member@domain.com",
                NormalizedEmail = "MEMBER@DOMAIN.COM",
                PasswordHash = _passwordHasher.HashPassword("OldPassword123!"),
                PasswordResetToken = resetToken,
                PasswordResetTokenExpiresAtUtc = DateTime.UtcNow.AddHours(1),
                IsActive = true
            };
            userId = user.Id;

            var activeToken = new RefreshToken
            {
                UserId = userId,
                TenantId = tenantId,
                Token = "session-to-revoke",
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await seedContext.Users.AddAsync(user);
            await seedContext.RefreshTokens.AddAsync(activeToken);
            await seedContext.SaveChangesAsync();
        }

        using (var testContext = CreateContext(dbName))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                new TenantContext(),
                Options.Create(_lockoutOptions),
                NullLogger<AuthService>.Instance);

            var result = await authService.ResetPasswordAsync(
                new ResetPasswordRequest("member@domain.com", resetToken, "BrandNewP@ssw0rd!"));

            result.Should().BeTrue();

            var updatedUser = await testContext.Users.FirstAsync(u => u.Email == "member@domain.com");
            _passwordHasher.VerifyPassword("BrandNewP@ssw0rd!", updatedUser.PasswordHash).Should().BeTrue();
            updatedUser.PasswordResetToken.Should().BeNull();
            updatedUser.PasswordResetTokenExpiresAtUtc.Should().BeNull();
            updatedUser.PasswordChangedAtUtc.Should().NotBeNull();

            // Session revoked
            var session = await testContext.RefreshTokens.FirstAsync(r => r.Token == "session-to-revoke");
            session.IsRevoked.Should().BeTrue();
        }
    }
}
