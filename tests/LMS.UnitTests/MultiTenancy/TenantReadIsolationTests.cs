using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.MultiTenancy;

public class TenantReadIsolationTests
{
    private static LmsDbContext CreateContext(TenantContext? tenantContext, string dbName)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task TenantA_CannotRead_TenantB_Records()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        // 1. Seed records using administrative bypass
        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddRangeAsync(
                new Category { TenantId = tenantAId, Code = "CAT-A", Name = "Tenant A Category" },
                new Category { TenantId = tenantBId, Code = "CAT-B", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        // 2. Query as Tenant A
        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var readContextA = CreateContext(contextA, dbName))
        {
            var categories = await readContextA.Categories.ToListAsync();

            categories.Should().HaveCount(1);
            categories[0].TenantId.Should().Be(tenantAId);
            categories[0].Code.Should().Be("CAT-A");
        }
    }

    [Fact]
    public async Task TenantB_CannotRead_TenantA_Records()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        // 1. Seed records using bypass
        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddRangeAsync(
                new Category { TenantId = tenantAId, Code = "CAT-A", Name = "Tenant A Category" },
                new Category { TenantId = tenantBId, Code = "CAT-B", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        // 2. Query as Tenant B
        var contextB = new TenantContext();
        contextB.SetTenant(tenantBId, "TENANT_B", "Tenant B");

        using (var readContextB = CreateContext(contextB, dbName))
        {
            var categories = await readContextB.Categories.ToListAsync();

            categories.Should().HaveCount(1);
            categories[0].TenantId.Should().Be(tenantBId);
            categories[0].Code.Should().Be("CAT-B");
        }
    }

    [Fact]
    public async Task UnresolvedContext_ReturnsZeroTenantRecords()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();

        // 1. Seed records
        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddAsync(
                new Category { TenantId = tenantAId, Code = "CAT-A", Name = "Tenant A Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        // 2. Query with empty/unresolved tenant context
        var unauthContext = new TenantContext();

        using (var readContext = CreateContext(unauthContext, dbName))
        {
            var categories = await readContext.Categories.ToListAsync();

            categories.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task SoftDeletedRecords_AreFilteredOut_ByDefault()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();

        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var setupContext = CreateContext(contextA, dbName))
        {
            var catActive = new Category { TenantId = tenantAId, Code = "ACTIVE", Name = "Active Category" };
            var catDeleted = new Category { TenantId = tenantAId, Code = "DELETED", Name = "Deleted Category", IsDeleted = true, DeletedAtUtc = DateTime.UtcNow };

            await setupContext.Categories.AddRangeAsync(catActive, catDeleted);
            await setupContext.SaveChangesAsync();
        }

        using (var queryContext = CreateContext(contextA, dbName))
        {
            var categories = await queryContext.Categories.ToListAsync();

            categories.Should().HaveCount(1);
            categories[0].Code.Should().Be("ACTIVE");
        }
    }

    [Fact]
    public async Task AdministrativeBypass_CanRead_AllTenantsRecords()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddRangeAsync(
                new Category { TenantId = tenantAId, Code = "CAT-A", Name = "Tenant A Category" },
                new Category { TenantId = tenantBId, Code = "CAT-B", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        using (var queryContext = CreateContext(bypassContext, dbName))
        {
            var categories = await queryContext.Categories.ToListAsync();

            categories.Should().HaveCount(2);
        }
    }

    [Fact]
    public async Task IgnoreQueryFilters_CanRead_AcrossTenants()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantAId = Guid.NewGuid();
        var tenantBId = Guid.NewGuid();

        var bypassContext = new TenantContext();
        bypassContext.EnableBypass();

        using (var seedContext = CreateContext(bypassContext, dbName))
        {
            await seedContext.Categories.AddRangeAsync(
                new Category { TenantId = tenantAId, Code = "CAT-A", Name = "Tenant A Category" },
                new Category { TenantId = tenantBId, Code = "CAT-B", Name = "Tenant B Category" }
            );
            await seedContext.SaveChangesAsync();
        }

        var contextA = new TenantContext();
        contextA.SetTenant(tenantAId, "TENANT_A", "Tenant A");

        using (var queryContext = CreateContext(contextA, dbName))
        {
            var categories = await queryContext.Categories.IgnoreQueryFilters().ToListAsync();

            categories.Should().HaveCount(2);
        }
    }
}
