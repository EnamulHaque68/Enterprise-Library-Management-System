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

public class CategoryManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CategoryService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public CategoryManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Categories_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "admin" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new CategoryService(_dbContext, _tenantContext, _currentUser, NullLogger<CategoryService>.Instance);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithValidData_ReturnsSuccess()
    {
        var request = new CreateCategoryRequest
        {
            Name = "Computer Science",
            Code = "CS",
            Description = "Computing and algorithmic sciences"
        };

        var result = await _service.CreateCategoryAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Computer Science");
        result.Value.Code.Should().Be("CS");
    }

    [Fact]
    public async Task CreateCategoryAsync_WithDuplicateCode_ReturnsConflict()
    {
        var existing = new Category(_tenantId) { Name = "Science", Code = "SCI" };
        await _dbContext.Categories.AddAsync(existing);
        await _dbContext.SaveChangesAsync();

        var request = new CreateCategoryRequest { Name = "Natural Science", Code = "sci" };
        var result = await _service.CreateCategoryAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Category.DuplicateCode");
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithCircularDependency_ReturnsValidationError()
    {
        var catA = new Category(_tenantId) { Name = "Category A", Code = "A" };
        await _dbContext.Categories.AddAsync(catA);
        await _dbContext.SaveChangesAsync();

        var catB = new Category(_tenantId) { Name = "Category B", Code = "B", ParentCategoryId = catA.Id };
        await _dbContext.Categories.AddAsync(catB);
        await _dbContext.SaveChangesAsync();

        // Try to make catA's parent catB (forming A -> B -> A)
        var updateRequest = new UpdateCategoryRequest
        {
            Name = "Category A",
            Code = "A",
            ParentCategoryId = catB.Id
        };

        var result = await _service.UpdateCategoryAsync(catA.Id, updateRequest);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Category.CircularHierarchy");
    }

    [Fact]
    public async Task DeleteCategoryAsync_WhenHasSubcategories_ReturnsConflict()
    {
        var parent = new Category(_tenantId) { Name = "Parent", Code = "P" };
        await _dbContext.Categories.AddAsync(parent);
        await _dbContext.SaveChangesAsync();

        var child = new Category(_tenantId) { Name = "Child", Code = "C", ParentCategoryId = parent.Id };
        await _dbContext.Categories.AddAsync(child);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteCategoryAsync(parent.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Category.HasSubcategories");
    }
}
