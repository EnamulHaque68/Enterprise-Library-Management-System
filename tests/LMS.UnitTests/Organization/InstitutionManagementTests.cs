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

public class InstitutionManagementTests
{
    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateInstitutionAsync_ShouldSucceed_WithValidData()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new InstitutionService(context, tenantContext, mockUser, NullLogger<InstitutionService>.Instance);

        var request = new CreateInstitutionRequest
        {
            Code = "STAN-MAIN",
            Name = "Stanford Central Campus",
            Type = "University",
            City = "Stanford",
            Country = "USA",
            ContactEmail = "contact@stanford.edu"
        };

        var result = await service.CreateInstitutionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("STAN-MAIN");
        result.Value.Name.Should().Be("Stanford Central Campus");
        result.Value.TenantId.Should().Be(tenantId);
        result.Value.Status.Should().Be("Active");
        result.Value.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateInstitutionAsync_ShouldFail_WhenCodeAlreadyExistsInSameTenant()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Institutions.AddAsync(new Institution(tenantId)
            {
                Code = "STAN-MAIN",
                Name = "Existing Stanford",
                Type = "University"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var service = new InstitutionService(context, tenantContext, mockUser, NullLogger<InstitutionService>.Instance);

        var request = new CreateInstitutionRequest
        {
            Code = "STAN-MAIN",
            Name = "Duplicate Stanford",
            Type = "University"
        };

        var result = await service.CreateInstitutionAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Institution.CodeExists");
    }

    [Fact]
    public async Task DeleteInstitutionAsync_ShouldFail_WhenDependentLibrariesExist()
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
                Code = "STAN-INST",
                Name = "Stanford Parent",
                Type = "University"
            });
            await seedContext.Libraries.AddAsync(new Library(tenantId)
            {
                InstitutionId = instId,
                Code = "GREEN-LIB",
                Name = "Green Library"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid() };
        var service = new InstitutionService(context, tenantContext, mockUser, NullLogger<InstitutionService>.Instance);

        var result = await service.DeleteInstitutionAsync(instId);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Institution.HasDependentLibraries");
    }

    [Fact]
    public async Task DeleteInstitutionAsync_ShouldSucceed_WhenNoDependentLibrariesExist()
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
                Code = "EMPTY-INST",
                Name = "Empty Institution"
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new InstitutionService(context, tenantContext, mockUser, NullLogger<InstitutionService>.Instance);

        var result = await service.DeleteInstitutionAsync(instId);

        result.IsSuccess.Should().BeTrue();

        var deleted = await context.Institutions.IgnoreQueryFilters().FirstOrDefaultAsync(i => i.Id == instId);
        deleted!.IsDeleted.Should().BeTrue();
    }
}
