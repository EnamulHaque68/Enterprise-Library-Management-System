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

public class PublisherManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly PublisherService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public PublisherManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Publishers_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "admin" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new PublisherService(_dbContext, _tenantContext, _currentUser, NullLogger<PublisherService>.Instance);
    }

    [Fact]
    public async Task CreatePublisherAsync_WithValidData_ReturnsSuccess()
    {
        var request = new CreatePublisherRequest
        {
            Name = "O'Reilly Media",
            Code = "OREILLY",
            Country = "United States",
            Website = "https://oreilly.com"
        };

        var result = await _service.CreatePublisherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("O'Reilly Media");
        result.Value.Code.Should().Be("OREILLY");
    }

    [Fact]
    public async Task CreatePublisherAsync_WithDuplicateName_ReturnsConflict()
    {
        var existing = new Publisher(_tenantId) { Name = "Addison-Wesley" };
        await _dbContext.Publishers.AddAsync(existing);
        await _dbContext.SaveChangesAsync();

        var request = new CreatePublisherRequest { Name = "addison-wesley" };
        var result = await _service.CreatePublisherAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Publisher.Duplicate");
    }

    [Fact]
    public async Task DeletePublisherAsync_WhenHasBooks_ReturnsConflict()
    {
        var publisher = new Publisher(_tenantId) { Name = "Pragmatic Bookshelf" };
        var book = new Book(_tenantId) { Title = "The Pragmatic Programmer", PublisherId = publisher.Id };
        await _dbContext.Publishers.AddAsync(publisher);
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeletePublisherAsync(publisher.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Publisher.HasBooks");
    }
}
