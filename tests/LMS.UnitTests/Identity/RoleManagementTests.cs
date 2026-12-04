using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Roles;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Identity;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Identity;

public class RoleManagementTests
{
    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateRoleAsync_ShouldCreateCustomRoleWithinTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var permId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Permissions.AddAsync(new Permission(permId)
            {
                Code = "Catalog.View",
                Name = "View Catalog",
                Module = "Catalog"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var roleService = new RoleService(context, tenantContext, mockUser, NullLogger<RoleService>.Instance);

        var request = new CreateRoleRequest
        {
            Name = "Assistant Librarian",
            Description = "Assists lead librarians with circulation",
            Scope = "Branch",
            PermissionIds = new List<Guid> { permId }
        };

        var result = await roleService.CreateRoleAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Assistant Librarian");
        result.Value.TenantId.Should().Be(tenantId);
        result.Value.IsSystemRole.Should().BeFalse();
        result.Value.Permissions.Should().ContainSingle(p => p.Code == "Catalog.View");
    }

    [Fact]
    public async Task DeleteRoleAsync_ShouldFail_ForSystemRole()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var systemRoleId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(systemRoleId)
            {
                Name = "Librarian",
                NormalizedName = "LIBRARIAN",
                Scope = "Branch",
                IsSystemRole = true,
                TenantId = null
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var roleService = new RoleService(context, tenantContext, mockUser, NullLogger<RoleService>.Instance);

        var result = await roleService.DeleteRoleAsync(systemRoleId);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Role.SystemRoleCannotBeDeleted");
    }

    [Fact]
    public async Task DeleteRoleAsync_ShouldFail_WhenRoleIsAssignedToUsers()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var customRoleId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(customRoleId)
            {
                Name = "CustomArchivist",
                NormalizedName = "CUSTOMARCHIVIST",
                Scope = "Tenant",
                IsSystemRole = false,
                TenantId = tenantId
            });

            await seedContext.UserRoles.AddAsync(new UserRole(userId, customRoleId, tenantId));
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var roleService = new RoleService(context, tenantContext, mockUser, NullLogger<RoleService>.Instance);

        var result = await roleService.DeleteRoleAsync(customRoleId);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Role.InUse");
    }

    [Fact]
    public async Task UpdateRolePermissionsAsync_ShouldSynchronizePermissions()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "INST01", "Institution 1");

        var roleId = Guid.NewGuid();
        var perm1Id = Guid.NewGuid();
        var perm2Id = Guid.NewGuid();

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Roles.AddAsync(new Role(roleId)
            {
                Name = "CustomClerk",
                NormalizedName = "CUSTOMCLERK",
                Scope = "Branch",
                IsSystemRole = false,
                TenantId = tenantId
            });

            await seedContext.Permissions.AddRangeAsync(
                new Permission(perm1Id) { Code = "Catalog.View", Name = "View", Module = "Catalog" },
                new Permission(perm2Id) { Code = "Inventory.View", Name = "Inv View", Module = "Inventory" }
            );

            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var roleService = new RoleService(context, tenantContext, mockUser, NullLogger<RoleService>.Instance);

        var updateResult = await roleService.UpdateRolePermissionsAsync(roleId, new List<Guid> { perm1Id, perm2Id });
        updateResult.IsSuccess.Should().BeTrue();

        var roleDetail = await roleService.GetRoleByIdAsync(roleId);
        roleDetail.Value.Permissions.Should().HaveCount(2);
        roleDetail.Value.Permissions.Select(p => p.Code).Should().Contain(new[] { "Catalog.View", "Inventory.View" });
    }
}
