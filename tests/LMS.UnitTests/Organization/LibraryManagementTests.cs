using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Organization;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Organization;

public class LibraryManagementTests
{
    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateLibraryAsync_ShouldSucceed_UnderValidInstitution()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        var instId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Institutions.AddAsync(new Institution(instId, tenantId)
            {
                Code = "STAN-01",
                Name = "Stanford University"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new LibraryService(context, tenantContext, mockUser, NullLogger<LibraryService>.Instance);

        var request = new CreateLibraryRequest
        {
            InstitutionId = instId,
            Code = "MAIN-LIB",
            Name = "Green Main Library",
            Type = "Central"
        };

        var result = await service.CreateLibraryAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("MAIN-LIB");
        result.Value.Name.Should().Be("Green Main Library");
        result.Value.InstitutionId.Should().Be(instId);
        result.Value.TenantId.Should().Be(tenantId);
    }

    [Fact]
    public async Task CreateLibraryAsync_ShouldFail_WhenParentInstitutionBelongsToAnotherTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var tenantAContext = new TenantContext();
        tenantAContext.SetTenant(tenantA, "TENANT_A", "Tenant A");

        var instBId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Institutions.AddAsync(new Institution(instBId, tenantB)
            {
                Code = "INST-B",
                Name = "Institution in Tenant B"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantAContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new LibraryService(context, tenantAContext, mockUser, NullLogger<LibraryService>.Instance);

        var request = new CreateLibraryRequest
        {
            InstitutionId = instBId,
            Code = "CROSS-LIB",
            Name = "Cross Tenant Library"
        };

        var result = await service.CreateLibraryAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().BeOneOf("Institution.NotFound", "Institution.CrossTenantAccess");
    }

    [Fact]
    public async Task DeleteLibraryAsync_ShouldFail_WhenActiveBranchesExist()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        var instId = Guid.NewGuid();
        var libId = Guid.NewGuid();
        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Institutions.AddAsync(new Institution(instId, tenantId) { Code = "STAN", Name = "Stanford" });
            await seedContext.Libraries.AddAsync(new Library(libId, tenantId) { InstitutionId = instId, Code = "LIB1", Name = "Library 1" });
            await seedContext.Branches.AddAsync(new Branch(tenantId) { LibraryId = libId, InstitutionId = instId, Code = "BR1", Name = "Branch 1" });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var service = new LibraryService(context, tenantContext, mockUser, NullLogger<LibraryService>.Instance);

        var result = await service.DeleteLibraryAsync(libId);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Library.HasDependentBranches");
    }
}
