using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.Inventory;

public class PhysicalLocationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly PhysicalLocationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public PhysicalLocationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Locations_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new PhysicalLocationService(_dbContext, _tenantContext);
    }

    [Fact]
    public async Task CreateLocationAsync_ValidRequest_CreatesLocation()
    {
        var branch = new Branch(_tenantId) { Name = "Science Branch", Code = "SB-01" };
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var request = new CreatePhysicalLocationRequest
        {
            BranchId = branch.Id,
            Code = "SHELF-A1",
            Name = "Computer Science Shelf A1",
            Floor = "2nd Floor",
            Aisle = "Aisle 3",
            Room = "204"
        };

        var result = await _service.CreateLocationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("SHELF-A1");
        result.Value.Floor.Should().Be("2nd Floor");
        result.Value.BranchName.Should().Be("Science Branch");
    }

    [Fact]
    public async Task CreateLocationAsync_DuplicateCodeInBranch_ReturnsConflict()
    {
        var branch = new Branch(_tenantId) { Name = "Arts Branch", Code = "AB-01" };
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var req1 = new CreatePhysicalLocationRequest
        {
            BranchId = branch.Id,
            Code = "SHELF-B1",
            Name = "Arts Shelf B1"
        };
        await _service.CreateLocationAsync(req1);

        var req2 = new CreatePhysicalLocationRequest
        {
            BranchId = branch.Id,
            Code = "SHELF-B1",
            Name = "Duplicate Arts Shelf"
        };
        var result = await _service.CreateLocationAsync(req2);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Location.DuplicateCode");
    }

    [Fact]
    public async Task DeleteLocationAsync_WithAssignedCopies_PreventsDeletion()
    {
        var branch = new Branch(_tenantId) { Name = "Main Branch", Code = "MB-LOC" };
        await _dbContext.Branches.AddAsync(branch);

        var location = new Location(_tenantId)
        {
            BranchId = branch.Id,
            Code = "SHELF-C1",
            Name = "Shelf C1"
        };
        await _dbContext.Locations.AddAsync(location);

        var copy = new BookCopy(_tenantId)
        {
            BookId = Guid.NewGuid(),
            BranchId = branch.Id,
            LocationId = location.Id,
            AccessionNumber = "ACC-LOC-01",
            Barcode = "BC-LOC-01"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteLocationAsync(location.Id);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Location.HasCopies");
    }
}
