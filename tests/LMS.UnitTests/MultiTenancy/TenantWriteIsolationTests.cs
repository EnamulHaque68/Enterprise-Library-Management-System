using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Exceptions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.MultiTenancy;

public class TenantWriteIsolationTests
{
    private static LmsDbContext CreateContext(TenantContext? tenantContext, string dbName)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldAutoAssign_TenantId_WhenEmpty()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();

        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using var context = CreateContext(contextA, dbName);
        var category = new Category
        {
            Code = "AUTO-TENANT",
            Name = "Auto Assigned Category"
        };

        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        category.TenantId.Should().Be(tenantAId);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrowCrossTenantAccessException_WhenSavingEntityWithDifferentTenantId()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using var context = CreateContext(contextA, dbName);
        var category = new Category
        {
            TenantId = tenantBId, // Intentionally spoofing Tenant B's ID while in Tenant A
            Code = "SPOOFED-CAT",
            Name = "Cross Tenant Attempt"
        };

        await context.Categories.AddAsync(category);

        var act = async () => await context.SaveChangesAsync();
        await act.Should().ThrowAsync<CrossTenantAccessException>()
            .Where(e => e.TargetTenantId == tenantBId && e.CurrentTenantId == tenantAId);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrowTenantIsolationException_WhenSavingWithoutTenantContextAndEmptyTenantId()
    {
        var dbName = Guid.NewGuid().ToString();
        var emptyContext = new TenantContext(); // Unresolved

        using var context = CreateContext(emptyContext, dbName);
        var category = new Category
        {
            Code = "NO-CONTEXT",
            Name = "No Context Entity"
        };

        await context.Categories.AddAsync(category);

        var act = async () => await context.SaveChangesAsync();
        await act.Should().ThrowAsync<TenantIsolationException>();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrowTenantIdImmutableException_WhenTenantIdIsModified()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var initialContext = CreateContext(contextA, dbName))
        {
            var category = new Category
            {
                Code = "IMMUTABLE-TEST",
                Name = "Original Tenant Record"
            };
            await initialContext.Categories.AddAsync(category);
            await initialContext.SaveChangesAsync();
        }

        using (var updateContext = CreateContext(contextA, dbName))
        {
            var category = await updateContext.Categories.FirstAsync(c => c.Code == "IMMUTABLE-TEST");
            category.TenantId = tenantBId; // Attempting to reassign record to Tenant B

            var act = async () => await updateContext.SaveChangesAsync();
            await act.Should().ThrowAsync<TenantIdImmutableException>()
                .Where(e => e.OriginalTenantId == tenantAId && e.AttemptedTenantId == tenantBId);
        }
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrowCrossTenantAccessException_WhenModifyingRecordOfAnotherTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        // Seed Tenant B record
        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddAsync(
                new Category { TenantId = tenantBId, Code = "TENANT-B-REC", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        // Attempt to modify as Tenant A
        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var modContext = CreateContext(contextA, dbName))
        {
            // Attach entity belonging to Tenant B and mark modified
            var targetEntity = new Category
            {
                TenantId = tenantBId,
                Code = "TENANT-B-REC",
                Name = "Tampered Name"
            };

            modContext.Categories.Attach(targetEntity);
            modContext.Entry(targetEntity).State = EntityState.Modified;

            var act = async () => await modContext.SaveChangesAsync();
            await act.Should().ThrowAsync<CrossTenantAccessException>()
                .Where(e => e.TargetTenantId == tenantBId && e.CurrentTenantId == tenantAId);
        }
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldThrowCrossTenantAccessException_WhenDeletingRecordOfAnotherTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        // Seed Tenant B record
        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddAsync(
                new Category { TenantId = tenantBId, Code = "TO-DELETE-B", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        // Attempt to delete as Tenant A
        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var delContext = CreateContext(contextA, dbName))
        {
            var targetEntity = new Category
            {
                TenantId = tenantBId,
                Code = "TO-DELETE-B",
                Name = "Tenant B Category"
            };

            delContext.Categories.Attach(targetEntity);
            delContext.Categories.Remove(targetEntity);

            var act = async () => await delContext.SaveChangesAsync();
            await act.Should().ThrowAsync<CrossTenantAccessException>()
                .Where(e => e.TargetTenantId == tenantBId && e.CurrentTenantId == tenantAId);
        }
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldSucceed_WhenBypassIsEnabled_ForDifferentTenants()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantBId = Guid.NewGuid();

        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using var context = CreateContext(bypassContext, dbName);
        var category = new Category
        {
            TenantId = tenantBId,
            Code = "BYPASS-CAT",
            Name = "Admin Created"
        };

        await context.Categories.AddAsync(category);
        var saveCount = await context.SaveChangesAsync();

        saveCount.Should().BeGreaterThan(0);
        category.TenantId.Should().Be(tenantBId);
    }
}
