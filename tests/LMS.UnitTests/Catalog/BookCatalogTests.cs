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

public class BookCatalogTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly IIsbnValidator _isbnValidator = new IsbnValidator();
    private readonly BookService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public BookCatalogTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Books_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "admin" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new BookService(_dbContext, _tenantContext, _currentUser, _isbnValidator, NullLogger<BookService>.Instance);
    }

    [Fact]
    public async Task CreateBookAsync_WithValidData_ReturnsSuccessAndPersists()
    {
        var author = new Author(_tenantId) { FullName = "Martin Fowler" };
        await _dbContext.Authors.AddAsync(author);
        await _dbContext.SaveChangesAsync();

        var request = new CreateBookRequest
        {
            Title = "Refactoring",
            Subtitle = "Improving the Design of Existing Code",
            ISBN13 = "978-0-13-475759-9",
            Edition = "2nd Edition",
            PublicationYear = 2018,
            Language = "English",
            Authors = new List<AssignAuthorRequest>
            {
                new() { AuthorId = author.Id, Role = "Primary", OrderIndex = 1 }
            }
        };

        var result = await _service.CreateBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Refactoring");
        result.Value.ISBN13.Should().Be("9780134757599");
        result.Value.Authors.Should().HaveCount(1);
        result.Value.Authors[0].AuthorName.Should().Be("Martin Fowler");
    }

    [Fact]
    public async Task CreateBookAsync_WithInvalidIsbn_ReturnsValidationError()
    {
        var request = new CreateBookRequest
        {
            Title = "Invalid Book",
            ISBN13 = "978-0-13-475759-0" // bad check digit
        };

        var result = await _service.CreateBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Book.InvalidISBN13");
    }

    [Fact]
    public async Task CreateBookAsync_WithDuplicateIsbn_ReturnsConflictError()
    {
        var existingBook = new Book(_tenantId)
        {
            Title = "Existing Book",
            ISBN13 = "9780134757599"
        };
        await _dbContext.Books.AddAsync(existingBook);
        await _dbContext.SaveChangesAsync();

        var request = new CreateBookRequest
        {
            Title = "Another Book",
            ISBN13 = "978-0-13-475759-9"
        };

        var result = await _service.CreateBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Book.Duplicate");
    }

    [Fact]
    public async Task ArchiveAndRestoreBook_TransitionsStatusCorrectly()
    {
        var book = new Book(_tenantId) { Title = "Status Test Book", Status = "Active", IsActive = true };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        // Archive
        var archiveResult = await _service.ArchiveBookAsync(book.Id);
        archiveResult.IsSuccess.Should().BeTrue();

        var archivedBook = await _dbContext.Books.FindAsync(book.Id);
        archivedBook!.Status.Should().Be("Archived");
        archivedBook.IsActive.Should().BeFalse();

        // Restore
        var restoreResult = await _service.RestoreBookAsync(book.Id);
        restoreResult.IsSuccess.Should().BeTrue();

        var restoredBook = await _dbContext.Books.FindAsync(book.Id);
        restoredBook!.Status.Should().Be("Active");
        restoredBook.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteBookAsync_SoftDeletesBook()
    {
        var book = new Book(_tenantId) { Title = "To Delete Book" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        var result = await _service.DeleteBookAsync(book.Id);

        result.IsSuccess.Should().BeTrue();
        var deletedBook = await _dbContext.Books.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.Id == book.Id);
        deletedBook!.IsDeleted.Should().BeTrue();
        deletedBook.DeletedBy.Should().Be(_userId.ToString());
    }
}
