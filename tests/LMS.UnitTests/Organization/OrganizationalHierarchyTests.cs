using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Organization;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Organization;

public class OrganizationalHierarchyTests
{
    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task GetHierarchyAsync_ShouldReturnFullTree_ForCurrentTenantOnly()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var tenantAContext = new TenantContext();
        tenantAContext.SetTenant(tenantA, "STANFORD", "Stanford University");

        using (var seedContext = CreateContext(dbName))
        {
            // Tenant A data
            var instA = new Institution(tenantA) { Code = "STAN", Name = "Stanford University" };
            var libA = new Library(tenantA) { InstitutionId = instA.Id, Code = "GREEN", Name = "Green Library" };
            var brA = new Branch(tenantA) { LibraryId = libA.Id, InstitutionId = instA.Id, Code = "BR-A", Name = "Main Floor", IsMainBranch = true };
            instA.Libraries.Add(libA);
            libA.Branches.Add(brA);
            await seedContext.Institutions.AddAsync(instA);

            // Tenant B data
            var instB = new Institution(tenantB) { Code = "MIT", Name = "MIT University" };
            var libB = new Library(tenantB) { InstitutionId = instB.Id, Code = "BARKER", Name = "Barker Library" };
            instB.Libraries.Add(libB);
            await seedContext.Institutions.AddAsync(instB);

            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantAContext);
        var hierarchyService = new OrganizationHierarchyService(context, tenantAContext, NullLogger<OrganizationHierarchyService>.Instance);

        var result = await hierarchyService.GetHierarchyAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.TenantId.Should().Be(tenantA);
        result.Value.Institutions.Should().HaveCount(1);
        result.Value.Institutions[0].Code.Should().Be("STAN");
        result.Value.Institutions[0].Libraries.Should().HaveCount(1);
        result.Value.Institutions[0].Libraries[0].Code.Should().Be("GREEN");
        result.Value.Institutions[0].Libraries[0].Branches.Should().HaveCount(1);
        result.Value.Institutions[0].Libraries[0].Branches[0].Code.Should().Be("BR-A");

        // Verify Tenant B records are absent
        result.Value.Institutions.Any(i => i.Code == "MIT").Should().BeFalse();
    }
}
