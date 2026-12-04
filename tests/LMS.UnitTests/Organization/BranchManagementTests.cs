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

public class BranchManagementTests
{
    private LmsDbContext CreateContext(string dbName, TenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new LmsDbContext(options, tenantContext);
    }

    [Fact]
    public async Task CreateBranchAsync_ShouldSucceed_AndInheritInstitutionId()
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
            await seedContext.Libraries.AddAsync(new Library(libId, tenantId) { InstitutionId = instId, Code = "GREEN", Name = "Green Library" });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new BranchService(context, tenantContext, mockUser, NullLogger<BranchService>.Instance);

        var request = new CreateBranchRequest
        {
            LibraryId = libId,
            Code = "EAST-WING",
            Name = "East Wing Reading Room",
            IsMainBranch = true,
            OperatingHours = new List<CreateOperatingHourRequest>
            {
                new() { DayOfWeek = DayOfWeek.Monday, OpenTime = TimeSpan.FromHours(8), CloseTime = TimeSpan.FromHours(22), IsClosed = false },
                new() { DayOfWeek = DayOfWeek.Sunday, OpenTime = TimeSpan.Zero, CloseTime = TimeSpan.Zero, IsClosed = true, SpecialNotes = "Closed on Sunday" }
            }
        };

        var result = await service.CreateBranchAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("EAST-WING");
        result.Value.Name.Should().Be("East Wing Reading Room");
        result.Value.LibraryId.Should().Be(libId);
        result.Value.InstitutionId.Should().Be(instId);
        result.Value.IsMainBranch.Should().BeTrue();
        result.Value.OperatingHours.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateBranchAsync_ShouldEnsureOnlySingleMainBranchPerLibrary()
    {
        var dbName = Guid.NewGuid().ToString();
        var tenantId = Guid.NewGuid();
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId, "STANFORD", "Stanford University");

        var instId = Guid.NewGuid();
        var libId = Guid.NewGuid();
        var branch1Id = Guid.NewGuid();

        using (var seedContext = CreateContext(dbName))
        {
            await seedContext.Institutions.AddAsync(new Institution(instId, tenantId) { Code = "STAN", Name = "Stanford" });
            await seedContext.Libraries.AddAsync(new Library(libId, tenantId) { InstitutionId = instId, Code = "GREEN", Name = "Green Library" });
            await seedContext.Branches.AddAsync(new Branch(branch1Id, tenantId)
            {
                LibraryId = libId,
                InstitutionId = instId,
                Code = "BR-01",
                Name = "Original Main Branch",
                IsMainBranch = true
            });
            await seedContext.SaveChangesAsync();
        }

        using var context = CreateContext(dbName, tenantContext);
        var mockUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin" };
        var service = new BranchService(context, tenantContext, mockUser, NullLogger<BranchService>.Instance);

        var request = new CreateBranchRequest
        {
            LibraryId = libId,
            Code = "BR-02",
            Name = "New Main Branch",
            IsMainBranch = true
        };

        var result = await service.CreateBranchAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsMainBranch.Should().BeTrue();

        // Verify previous main branch was unset
        var previousMain = await context.Branches.FirstOrDefaultAsync(b => b.Id == branch1Id);
        previousMain!.IsMainBranch.Should().BeFalse();
    }
}
