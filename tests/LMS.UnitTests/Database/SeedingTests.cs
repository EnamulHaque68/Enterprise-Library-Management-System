using FluentAssertions;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.Database;

public class SeedingTests
{
    private static LmsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LmsDbContext(options);
    }

    [Fact]
    public async Task SeedAsync_ShouldPopulateSystemPermissionsRolesAndCategories()
    {
        using var context = CreateContext();

        await LmsDbContextSeeder.SeedAsync(context);

        var permissionsCount = await context.Permissions.CountAsync();
        permissionsCount.Should().BeGreaterThan(10);

        var rolesCount = await context.Roles.CountAsync();
        rolesCount.Should().Be(4); // SuperAdmin, InstitutionAdmin, Librarian, Member

        var categoriesCount = await context.Categories.CountAsync();
        categoriesCount.Should().BeGreaterThan(5);

        var membershipTypesCount = await context.MembershipTypes.CountAsync();
        membershipTypesCount.Should().Be(3);

        var classificationsCount = await context.Classifications.CountAsync();
        classificationsCount.Should().Be(10);
    }

    [Fact]
    public async Task SeedAsync_ShouldBeIdempotent_WhenExecutedMultipleTimes()
    {
        using var context = CreateContext();

        // Run seed first time
        await LmsDbContextSeeder.SeedAsync(context);
        var firstRunPermissions = await context.Permissions.CountAsync();
        var firstRunRoles = await context.Roles.CountAsync();
        var firstRunCategories = await context.Categories.CountAsync();

        // Run seed second time (should not throw and counts should remain identical)
        await LmsDbContextSeeder.SeedAsync(context);
        var secondRunPermissions = await context.Permissions.CountAsync();
        var secondRunRoles = await context.Roles.CountAsync();
        var secondRunCategories = await context.Categories.CountAsync();

        secondRunPermissions.Should().Be(firstRunPermissions);
        secondRunRoles.Should().Be(firstRunRoles);
        secondRunCategories.Should().Be(firstRunCategories);
    }
}
