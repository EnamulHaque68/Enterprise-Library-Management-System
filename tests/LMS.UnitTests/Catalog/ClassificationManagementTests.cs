using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Infrastructure.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Catalog;

public class ClassificationManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ClassificationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public ClassificationManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Classifications_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "admin" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new ClassificationService(_dbContext, _tenantContext, _currentUser, NullLogger<ClassificationService>.Instance);
    }

    [Fact]
    public async Task CreateClassificationAsync_PreservesLeadingZeros_AndPersists()
    {
        var request = new CreateClassificationRequest
        {
            System = "DDC",
            Code = "005.133",
            Name = "Specific programming languages",
            Description = "C#, Java, Python, C++"
        };

        var result = await _service.CreateClassificationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("005.133");
        result.Value.System.Should().Be("DDC");
    }

    [Fact]
    public async Task CreateClassificationAsync_WithDuplicateCodeAndSystem_ReturnsConflict()
    {
        var existing = new Classification(_tenantId)
        {
            System = "DDC",
            Code = "005",
            Name = "Computer programming"
        };
        await _dbContext.Classifications.AddAsync(existing);
        await _dbContext.SaveChangesAsync();

        var request = new CreateClassificationRequest
        {
            System = "DDC",
            Code = "005",
            Name = "Duplicate Entry"
        };

        var result = await _service.CreateClassificationAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Classification.Duplicate");
    }

    [Fact]
    public async Task DeleteClassificationAsync_WhenHasSubclassifications_ReturnsConflict()
    {
        var parent = new Classification(_tenantId) { System = "DDC", Code = "000", Name = "Generalities" };
        await _dbContext.Classifications.AddAsync(parent);
        await _dbContext.SaveChangesAsync();

        var child = new Classification(_tenantId) { System = "DDC", Code = "005", Name = "Programming", ParentClassificationId = parent.Id };
        await _dbContext.Classifications.AddAsync(child);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteClassificationAsync(parent.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Classification.HasSubclasses");
    }
}
