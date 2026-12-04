using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Infrastructure.Catalog;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Catalog;

public class PublicOpacServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly PublicOpacService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public PublicOpacServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_PublicOpac_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST_TENANT", "Metro Library System");

        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new PublicOpacService(_dbContext, _tenantContext, NullLogger<PublicOpacService>.Instance);
    }

    [Fact]
    public async Task GetOpacHomeAsync_ReturnsAggregatedMetricsAndFeaturedBooks()
    {
        // Arrange
        var tenant = new Tenant(_tenantId) { Name = "Metro Library System", Code = "TEST_TENANT" };
        await _dbContext.Tenants.AddAsync(tenant);

        var category = new Category(_tenantId) { Name = "Computer Science", Code = "CS", IsActive = true };
        await _dbContext.Categories.AddAsync(category);

        var author = new Author(_tenantId) { FullName = "Martin Fowler", Status = "Active" };
        await _dbContext.Authors.AddAsync(author);

        var book = new Book(_tenantId)
        {
            Title = "Refactoring",
            Status = "Active",
            IsActive = true,
            Category = category,
            PublicationYear = 2018,
            Language = "English"
        };
        book.BookAuthors.Add(new BookAuthor { Book = book, Author = author, Role = "Primary", OrderIndex = 1 });
        await _dbContext.Books.AddAsync(book);

        var library = new Library(_tenantId) { Name = "Central Library", Status = "Active", IsActive = true };
        var branch = new Branch(_tenantId) { Name = "Main Branch", Library = library, Status = "Active", IsActive = true };
        branch.OperatingHours.Add(new OperatingHour(_tenantId)
        {
            DayOfWeek = DayOfWeek.Monday,
            OpenTime = new TimeSpan(9, 0, 0),
            CloseTime = new TimeSpan(18, 0, 0),
            IsClosed = false
        });
        await _dbContext.Libraries.AddAsync(library);
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            Book = book,
            Branch = branch,
            Barcode = "BC-0001",
            Status = "Available",
            Condition = "Good",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetOpacHomeAsync();

        // Assert
        result.Should().NotBeNull();
        result.TenantName.Should().Be("Metro Library System");
        result.TotalPublishedBooks.Should().Be(1);
        result.TotalAvailableCopies.Should().Be(1);
        result.FeaturedBooks.Should().HaveCount(1);
        result.FeaturedBooks.First().Title.Should().Be("Refactoring");
        result.FeaturedBooks.First().AvailableCopies.Should().Be(1);
        result.PopularCategories.Should().HaveCount(1);
        result.PopularCategories.First().Name.Should().Be("Computer Science");
        result.Libraries.Should().HaveCount(1);
        result.Libraries.First().Branches.Should().HaveCount(1);
        result.Libraries.First().Branches.First().OperatingHours.Should().HaveCount(1);
    }

    [Fact]
    public async Task SearchCatalogAsync_WithMultiFieldTerm_MatchesCorrectBooks()
    {
        // Arrange
        var author1 = new Author(_tenantId) { FullName = "Andrew Hunt", Status = "Active" };
        var author2 = new Author(_tenantId) { FullName = "Donald Knuth", Status = "Active" };
        await _dbContext.Authors.AddRangeAsync(author1, author2);

        var book1 = new Book(_tenantId)
        {
            Title = "The Pragmatic Programmer",
            ISBN13 = "978-0201616224",
            Status = "Active",
            IsActive = true
        };
        book1.BookAuthors.Add(new BookAuthor { Book = book1, Author = author1, Role = "Primary", OrderIndex = 1 });

        var book2 = new Book(_tenantId)
        {
            Title = "The Art of Computer Programming",
            ISBN13 = "978-0201896831",
            Status = "Active",
            IsActive = true
        };
        book2.BookAuthors.Add(new BookAuthor { Book = book2, Author = author2, Role = "Primary", OrderIndex = 1 });

        await _dbContext.Books.AddRangeAsync(book1, book2);
        await _dbContext.SaveChangesAsync();

        // Act - Search by Author
        var searchByAuthor = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { SearchTerm = "Knuth" });
        // Act - Search by Title
        var searchByTitle = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { SearchTerm = "Pragmatic" });
        // Act - Search by ISBN
        var searchByIsbn = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { SearchTerm = "978-0201616224" });

        // Assert
        searchByAuthor.Items.Should().HaveCount(1);
        searchByAuthor.Items.First().Title.Should().Be("The Art of Computer Programming");

        searchByTitle.Items.Should().HaveCount(1);
        searchByTitle.Items.First().Title.Should().Be("The Pragmatic Programmer");

        searchByIsbn.Items.Should().HaveCount(1);
        searchByIsbn.Items.First().Title.Should().Be("The Pragmatic Programmer");
    }

    [Fact]
    public async Task SearchCatalogAsync_FacetedFiltering_AppliesAvailabilityAndCategory()
    {
        // Arrange
        var catA = new Category(_tenantId) { Name = "Physics", Code = "PHY", IsActive = true };
        var catB = new Category(_tenantId) { Name = "Mathematics", Code = "MATH", IsActive = true };
        await _dbContext.Categories.AddRangeAsync(catA, catB);

        var bookAvail = new Book(_tenantId) { Title = "Quantum Mechanics", Category = catA, Status = "Active", IsActive = true, Language = "English", PublicationYear = 2020 };
        var bookLoaned = new Book(_tenantId) { Title = "Linear Algebra", Category = catB, Status = "Active", IsActive = true, Language = "English", PublicationYear = 2021 };
        await _dbContext.Books.AddRangeAsync(bookAvail, bookLoaned);

        var copy1 = new BookCopy(_tenantId) { Book = bookAvail, Barcode = "BC-01", Status = "Available", IsActive = true };
        var copy2 = new BookCopy(_tenantId) { Book = bookLoaned, Barcode = "BC-02", Status = "Issued", IsActive = true };
        await _dbContext.BookCopies.AddRangeAsync(copy1, copy2);
        await _dbContext.SaveChangesAsync();

        // Act 1: Filter AvailableOnly = true
        var resAvail = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { AvailableOnly = true });

        // Act 2: Filter by CategoryId
        var resCat = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { CategoryId = catA.Id });

        // Assert
        resAvail.Items.Should().HaveCount(1);
        resAvail.Items.First().Title.Should().Be("Quantum Mechanics");

        resCat.Items.Should().HaveCount(1);
        resCat.Items.First().Title.Should().Be("Quantum Mechanics");
    }

    [Fact]
    public async Task SearchCatalogAsync_Sorting_AppliesTitleAndYearOrdering()
    {
        // Arrange
        var b1 = new Book(_tenantId) { Title = "Alpha", PublicationYear = 2010, Status = "Active", IsActive = true };
        var b2 = new Book(_tenantId) { Title = "Beta", PublicationYear = 2022, Status = "Active", IsActive = true };
        var b3 = new Book(_tenantId) { Title = "Gamma", PublicationYear = 2018, Status = "Active", IsActive = true };
        await _dbContext.Books.AddRangeAsync(b1, b2, b3);
        await _dbContext.SaveChangesAsync();

        // Act
        var resTitleAsc = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { SortBy = "TitleAsc" });
        var resYearDesc = await _service.SearchCatalogAsync(new PublicCatalogSearchRequest { SortBy = "YearDesc" });

        // Assert
        resTitleAsc.Items.Select(x => x.Title).Should().ContainInOrder("Alpha", "Beta", "Gamma");
        resYearDesc.Items.Select(x => x.Title).Should().ContainInOrder("Beta", "Gamma", "Alpha");
    }

    [Fact]
    public async Task GetBookDetailsAsync_HidesPrivateCirculationAndMemberDetails()
    {
        // Arrange
        var library = new Library(_tenantId) { Name = "City Central Library", Status = "Active", IsActive = true };
        var branch = new Branch(_tenantId) { Name = "North Branch", Library = library, Status = "Active", IsActive = true };
        var loc = new Location(_tenantId) { Branch = branch, Name = "Shelf 4B", Aisle = "Aisle 2" };
        await _dbContext.Libraries.AddAsync(library);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.Locations.AddAsync(loc);

        var book = new Book(_tenantId)
        {
            Title = "Clean Code",
            Status = "Active",
            IsActive = true,
            Description = "A handbook of agile software craftsmanship"
        };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            LocationId = loc.Id,
            Barcode = "CC-001",
            Status = "Available",
            Condition = "Good",
            Price = 45.99m, // Private internal price
            Notes = "Internal staff procurement note", // Private internal note
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        // Act
        var detail = await _service.GetBookDetailsAsync(book.Id);

        // Assert
        detail.Should().NotBeNull();
        detail!.Title.Should().Be("Clean Code");
        detail.Description.Should().Be("A handbook of agile software craftsmanship");
        detail.Branches.Should().HaveCount(1);

        var branchAvail = detail.Branches.First();
        branchAvail.BranchName.Should().Be("North Branch");
        branchAvail.AvailableCopies.Should().Be(1);
        branchAvail.TotalCopies.Should().Be(1);

        var copyItem = branchAvail.Copies.First();
        copyItem.Barcode.Should().Be("CC-001");
        copyItem.LocationShelf.Should().Be("Shelf 4B (Aisle 2)");
        copyItem.Status.Should().Be("Available");
        copyItem.Condition.Should().Be("Good");

        // Verify public DTO does not expose Price or Notes
        detail.GetType().GetProperty("Price").Should().BeNull();
        copyItem.GetType().GetProperty("Price").Should().BeNull();
        copyItem.GetType().GetProperty("Notes").Should().BeNull();
    }

    [Fact]
    public async Task GetBookDetailsAsync_UnpublishedOrInactiveBook_ReturnsNull()
    {
        // Arrange
        var draftBook = new Book(_tenantId) { Title = "Draft Manuscript", Status = "Draft", IsActive = true };
        var archivedBook = new Book(_tenantId) { Title = "Archived Edition", Status = "Archived", IsActive = true };
        var inactiveBook = new Book(_tenantId) { Title = "Inactive Record", Status = "Active", IsActive = false };
        var deletedBook = new Book(_tenantId) { Title = "Deleted Title", Status = "Active", IsActive = true, IsDeleted = true };

        await _dbContext.Books.AddRangeAsync(draftBook, archivedBook, inactiveBook, deletedBook);
        await _dbContext.SaveChangesAsync();

        // Act & Assert
        (await _service.GetBookDetailsAsync(draftBook.Id)).Should().BeNull();
        (await _service.GetBookDetailsAsync(archivedBook.Id)).Should().BeNull();
        (await _service.GetBookDetailsAsync(inactiveBook.Id)).Should().BeNull();
        (await _service.GetBookDetailsAsync(deletedBook.Id)).Should().BeNull();
    }

    [Fact]
    public async Task GetAuthorDetailsAsync_ReturnsAuthorAndPublishedBooks()
    {
        // Arrange
        var author = new Author(_tenantId)
        {
            FullName = "Robert C. Martin",
            Biography = "Software engineer and author",
            Nationality = "American",
            Status = "Active"
        };
        await _dbContext.Authors.AddAsync(author);

        var b1 = new Book(_tenantId) { Title = "Clean Architecture", Status = "Active", IsActive = true };
        b1.BookAuthors.Add(new BookAuthor { Book = b1, Author = author, Role = "Primary", OrderIndex = 1 });

        var b2 = new Book(_tenantId) { Title = "Clean Agile", Status = "Active", IsActive = true };
        b2.BookAuthors.Add(new BookAuthor { Book = b2, Author = author, Role = "Primary", OrderIndex = 1 });

        await _dbContext.Books.AddRangeAsync(b1, b2);
        await _dbContext.SaveChangesAsync();

        // Act
        var res = await _service.GetAuthorDetailsAsync(author.Id);

        // Assert
        res.Should().NotBeNull();
        res!.FullName.Should().Be("Robert C. Martin");
        res.Books.Should().HaveCount(2);
        res.Books.Select(x => x.Title).Should().Contain(new[] { "Clean Architecture", "Clean Agile" });
    }

    [Fact]
    public async Task GetPublisherDetailsAsync_ReturnsPublisherAndBooks()
    {
        // Arrange
        var pub = new Publisher(_tenantId)
        {
            Name = "O'Reilly Media",
            Country = "USA",
            City = "Sebastopol",
            Status = "Active"
        };
        await _dbContext.Publishers.AddAsync(pub);

        var book = new Book(_tenantId)
        {
            Title = "Designing Data-Intensive Applications",
            Publisher = pub,
            Status = "Active",
            IsActive = true
        };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        // Act
        var res = await _service.GetPublisherDetailsAsync(pub.Id);

        // Assert
        res.Should().NotBeNull();
        res!.Name.Should().Be("O'Reilly Media");
        res.Books.Should().HaveCount(1);
        res.Books.First().Title.Should().Be("Designing Data-Intensive Applications");
    }

    [Fact]
    public async Task GetCategoriesAsync_ReturnsCategoriesWithBookCounts()
    {
        // Arrange
        var c1 = new Category(_tenantId) { Name = "Science", Code = "SCI", IsActive = true };
        var c2 = new Category(_tenantId) { Name = "History", Code = "HIST", IsActive = true };
        await _dbContext.Categories.AddRangeAsync(c1, c2);

        var b1 = new Book(_tenantId) { Title = "A Brief History of Time", Category = c1, Status = "Active", IsActive = true };
        await _dbContext.Books.AddAsync(b1);
        await _dbContext.SaveChangesAsync();

        // Act
        var res = await _service.GetCategoriesAsync();

        // Assert
        res.Should().HaveCount(2);
        var sci = res.First(c => c.Code == "SCI");
        sci.BookCount.Should().Be(1);
        var hist = res.First(c => c.Code == "HIST");
        hist.BookCount.Should().Be(0);
    }
}
