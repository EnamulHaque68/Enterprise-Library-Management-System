using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Identity;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.UnitTests.Identity;

public class MockCurrentUser : ICurrentUser
{
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public Guid? BranchId { get; set; }
    public bool IsAuthenticated { get; set; } = true;
    public IReadOnlyCollection<string> Permissions { get; set; } = new List<string>();
}

public class UserManagementTests
{
    private readonly PasswordHasherService _passwordHasher;

    public UserManagementTests()
    {
        var passwordOptions = Options.Create(new PasswordPolicyOptions());
        _passwordHasher = new PasswordHasherService(passwordOptions);
    }

    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldSucceed_AndAssignRoleWithinTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var roleId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleId)
            {
                Name = "Librarian",
                NormalizedName = "LIBRARIAN",
                Scope = "Branch",
                TenantId = tenantId
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var userService = new UserService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserService>.Instance);

        var request = new CreateUserRequest
        {
            Username = "john.doe",
            Email = "john.doe@inst.edu",
            Password = "Password123!",
            FirstName = "John",
            LastName = "Doe",
            PhoneNumber = "+1555123456",
            RoleIds = new List<Guid> { roleId }
        };

        var result = await userService.CreateUserAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Username.Should().Be("john.doe");
        result.Value.Email.Should().Be("john.doe@inst.edu");
        result.Value.TenantId.Should().Be(tenantId);
        result.Value.Roles.Should().Contain("Librarian");
    }

    [Fact]
    public async Task CreateUserAsync_ShouldFail_WhenUsernameAlreadyExistsInSameTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Users.AddAsync(new User
            {
                TenantId = tenantId,
                Username = "alice",
                NormalizedUsername = "ALICE",
                Email = "alice1@inst.edu",
                NormalizedEmail = "ALICE1@INST.EDU",
                PasswordHash = "hashed",
                FirstName = "Alice",
                LastName = "Smith"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var userService = new UserService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserService>.Instance);

        var request = new CreateUserRequest
        {
            Username = "alice",
            Email = "alice2@inst.edu",
            Password = "Password123!",
            FirstName = "Alice",
            LastName = "Smith"
        };

        var result = await userService.CreateUserAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("User.UsernameExists");
    }

    [Fact]
    public async Task CreateUserAsync_ShouldPreventCrossTenantRoleAssignment()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var tenantAContext = new TenantContext();
        tenantAContext.SetTenant(tenantA, "TENANT_A", "Tenant A");

        var roleBId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleBId)
            {
                Name = "RoleB",
                NormalizedName = "ROLEB",
                Scope = "Tenant",
                TenantId = tenantB
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantAContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var userService = new UserService(context, tenantAContext, mockUser, _passwordHasher, NullLogger<UserService>.Instance);

        var request = new CreateUserRequest
        {
            Username = "user.a",
            Email = "user.a@tenanta.com",
            Password = "Password123!",
            FirstName = "User",
            LastName = "A",
            RoleIds = new List<Guid> { roleBId }
        };

        var result = await userService.CreateUserAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Role.CrossTenantAssignment");
    }

    [Fact]
    public async Task UpdateUserStatusAsync_ShouldPreventAdminSelfDeactivation()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var adminUserId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Users.AddAsync(new User(adminUserId)
            {
                TenantId = tenantId,
                Username = "admin",
                NormalizedUsername = "ADMIN",
                Email = "admin@inst.edu",
                NormalizedEmail = "ADMIN@INST.EDU",
                PasswordHash = "hashed",
                FirstName = "Admin",
                LastName = "User",
                IsActive = true
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = adminUserId };
        var userService = new UserService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserService>.Instance);

        var result = await userService.UpdateUserStatusAsync(adminUserId, false);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("User.CannotDeactivateSelf");
    }

    [Fact]
    public async Task GetUsersAsync_ShouldFilterBySearchTermAndPaginate()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        using (var seedContext = CreateContext(dbName))
        {
            for (int i = 1; i <= 25; i++)
            {
                await seedContext.Users.AddAsync(new User
                {
                    TenantId = tenantId,
                    Username = $"member_{i:D2}",
                    NormalizedUsername = $"MEMBER_{i:D2}",
                    Email = $"member_{i:D2}@inst.edu",
                    NormalizedEmail = $"MEMBER_{i:D2}@INST.EDU",
                    PasswordHash = "hash",
                    FirstName = i <= 5 ? "Special" : "Standard",
                    LastName = $"User_{i}",
                    IsActive = true
                });
            }
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var userService = new UserService(context, tenantContext, mockUser, _passwordHasher, NullLogger<UserService>.Instance);

        // Filter search "special"
        var searchResult = await userService.GetUsersAsync(new UserFilterRequest { SearchTerm = "special", PageSize = 10 });
        searchResult.IsSuccess.Should().BeTrue();
        searchResult.Value.TotalCount.Should().Be(5);
        searchResult.Value.Items.Should().HaveCount(5);

        // Pagination page 2
        var page2Result = await userService.GetUsersAsync(new UserFilterRequest { PageNumber = 2, PageSize = 10 });
        page2Result.IsSuccess.Should().BeTrue();
        page2Result.Value.TotalCount.Should().Be(25);
        page2Result.Value.Items.Should().HaveCount(10);
        page2Result.Value.PageNumber.Should().Be(2);
        page2Result.Value.TotalPages.Should().Be(3);
    }
}
