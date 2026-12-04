using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.Database;

public class AuditAndSoftDeleteTests
{
    private static LmsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LmsDbContext(options);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldSetCreatedAtUtc_OnNewEntity()
    {
        using var context = CreateContext();
        var category = new Category
        {
            TenantId = Guid.NewGuid(),
            Code = "TEST-CAT",
            Name = "Test Category"
        };

        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        category.CreatedAtUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        category.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldUpdateLastModifiedAtUtc_OnModifiedEntity()
    {
        using var context = CreateContext();
        var category = new Category
        {
            TenantId = Guid.NewGuid(),
            Code = "MOD-CAT",
            Name = "Initial Name"
        };

        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        category.Name = "Updated Name";
        await context.SaveChangesAsync();

        category.LastModifiedAtUtc.Should().NotBeNull();
        category.LastModifiedAtUtc!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldSoftDelete_WhenEntityIsRemoved()
    {
        using var context = CreateContext();
        var category = new Category
        {
            TenantId = Guid.NewGuid(),
            Code = "DEL-CAT",
            Name = "To Delete"
        };

        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        // Perform Remove
        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        // Inspect entity state directly
        category.IsDeleted.Should().BeTrue();
        category.DeletedAtUtc.Should().NotBeNull();
        category.DeletedAtUtc!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
