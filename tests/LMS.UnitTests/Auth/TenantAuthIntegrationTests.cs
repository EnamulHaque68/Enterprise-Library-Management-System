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

public class TenantAuthIntegrationTests
{
    private readonly PasswordHasherService _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;
    private readonly EmailService _emailService;

    public TenantAuthIntegrationTests()
    {
        _passwordHasher = new PasswordHasherService(Options.Create(new PasswordPolicyOptions()));
        _jwtTokenService = new JwtTokenService(Options.Create(new JwtOptions()));
        _emailService = new EmailService(NullLogger<EmailService>.Instance);
    }

    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task TenantA_User_CannotAuthenticate_IntoTenantB()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        using (var seedContext = CreateContext(dbName))
        {
            var userA = new User
            {
                TenantId = tenantAId,
                Username = "alice_stanford",
                NormalizedUsername = "ALICE_STANFORD",
                Email = "alice@stanford.edu",
                NormalizedEmail = "ALICE@STANFORD.EDU",
                PasswordHash = _passwordHasher.HashPassword("Password123!"),
                IsActive = true
            };
            await seedContext.Users.AddAsync(userA);
            await seedContext.SaveChangesAsync();
        }

        // Context is Tenant B
        var tenantBContext = new TenantContext();
        tenantBContext.SetTenant(tenantBId, "HARVARD", "Harvard University");

        using (var testContext = CreateContext(dbName, tenantBContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                tenantBContext,
                Options.Create(new LockoutOptions()),
                NullLogger<AuthService>.Instance);

            // Attempt login of Tenant A user while under Tenant B
            var response = await authService.LoginAsync(
                new LoginRequest("alice@stanford.edu", "Password123!"));

            response.Succeeded.Should().BeFalse();
            response.AccessToken.Should().BeNull();
            response.Message.Should().Contain("Invalid username/email or password");
        }
    }

    [Fact]
    public async Task PlatformSuperAdmin_CanAuthenticate_WithoutTenantContext()
    {
        var dbName = Guid.NewGuid().ToString();

        using (var seedContext = CreateContext(dbName))
        {
            var superAdmin = new User
            {
                TenantId = null, // Global platform scope
                Username = "superadmin",
                NormalizedUsername = "SUPERADMIN",
                Email = "superadmin@platform.com",
                NormalizedEmail = "SUPERADMIN@PLATFORM.COM",
                PasswordHash = _passwordHasher.HashPassword("MasterP@ssw0rd2026!"),
                IsActive = true
            };
            await seedContext.Users.AddAsync(superAdmin);
            await seedContext.SaveChangesAsync();
        }

        var emptyContext = new TenantContext();

        using (var testContext = CreateContext(dbName, emptyContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                emptyContext,
                Options.Create(new LockoutOptions()),
                NullLogger<AuthService>.Instance);

            var response = await authService.LoginAsync(
                new LoginRequest("superadmin@platform.com", "MasterP@ssw0rd2026!"));

            response.Succeeded.Should().BeTrue();
            response.AccessToken.Should().NotBeNullOrWhiteSpace();
            response.User.Should().NotBeNull();
            response.User!.TenantId.Should().BeNull();
        }
    }

    [Fact]
    public async Task LoginAsync_RejectsAccess_WhenTenantIsSuspended()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();

        using (var seedContext = CreateContext(dbName))
        {
            var user = new User
            {
                TenantId = tenantId,
                Username = "librarian",
                NormalizedUsername = "LIBRARIAN",
                Email = "lib@suspended.edu",
                NormalizedEmail = "LIB@SUSPENDED.EDU",
                PasswordHash = _passwordHasher.HashPassword("Password123!"),
                IsActive = true
            };
            await seedContext.Users.AddAsync(user);
            await seedContext.SaveChangesAsync();
        }

        var tenantStore = new TestTenantStore();
        tenantStore.Add(new TenantInfo(tenantId, "SUSPENDED", "Suspended University", "Suspended"));

        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "SUSPENDED", "Suspended University");

        using (var testContext = CreateContext(dbName, tenantContext))
        {
            var authService = new AuthService(
                testContext,
                _passwordHasher,
                _jwtTokenService,
                _emailService,
                tenantContext,
                Options.Create(new LockoutOptions()),
                NullLogger<AuthService>.Instance,
                tenantStore);

            var response = await authService.LoginAsync(
                new LoginRequest("lib@suspended.edu", "Password123!"));

            response.Succeeded.Should().BeFalse();
            response.Message.Should().Contain("suspended");
        }
    }

    private class TestTenantStore : ITenantStore
    {
        private readonly List<TenantInfo> _tenants = new();
        public void Add(TenantInfo t) => _tenants.Add(t);
        public Task<TenantInfo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Id == id));
        public Task<TenantInfo?> GetByCodeAsync(string code, CancellationToken ct = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Code.Equals(code, StringComparison.OrdinalIgnoreCase)));
        public Task<TenantInfo?> GetByDomainAsync(string domain, CancellationToken ct = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Code.Equals(domain, StringComparison.OrdinalIgnoreCase)));
    }
}
