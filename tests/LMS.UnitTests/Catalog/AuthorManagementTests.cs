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

public class AuthorManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly AuthorService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public AuthorManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Authors_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "admin" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new AuthorService(_dbContext, _tenantContext, _currentUser, NullLogger<AuthorService>.Instance);
    }

    [Fact]
    public async Task CreateAuthorAsync_WithValidData_ReturnsSuccess()
    {
        var request = new CreateAuthorRequest
        {
            FullName = "Eric Evans",
            Nationality = "American",
            Biography = "Author of Domain-Driven Design"
        };

        var result = await _service.CreateAuthorAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.FullName.Should().Be("Eric Evans");
        result.Value.Nationality.Should().Be("American");
    }

    [Fact]
    public async Task CreateAuthorAsync_WithDuplicateNameInSameTenant_ReturnsConflict()
    {
        var existing = new Author(_tenantId) { FullName = "Eric Evans" };
        await _dbContext.Authors.AddAsync(existing);
        await _dbContext.SaveChangesAsync();

        var request = new CreateAuthorRequest { FullName = "eric evans" };
        var result = await _service.CreateAuthorAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Author.Duplicate");
    }

    [Fact]
    public async Task DeleteAuthorAsync_WhenAssociatedWithBook_ReturnsConflict()
    {
        var author = new Author(_tenantId) { FullName = "Vaughn Vernon" };
        var book = new Book(_tenantId) { Title = "Implementing Domain-Driven Design" };
        await _dbContext.Authors.AddAsync(author);
        await _dbContext.Books.AddAsync(book);
        await _dbContext.BookAuthors.AddAsync(new BookAuthor { AuthorId = author.Id, BookId = book.Id });
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteAuthorAsync(author.Id);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Author.HasBooks");
    }

    [Fact]
    public async Task DeleteAuthorAsync_WhenNoBooks_SoftDeletesAuthor()
    {
        var author = new Author(_tenantId) { FullName = "Unassociated Author" };
        await _dbContext.Authors.AddAsync(author);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteAuthorAsync(author.Id);

        result.IsSuccess.Should().BeTrue();
        var deleted = await _dbContext.Authors.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.Id == author.Id);
        deleted!.IsDeleted.Should().BeTrue();
        deleted.DeletedBy.Should().Be(_userId.ToString());
    }
}
