using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Search;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Search;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Search;

public class GlobalSearchServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly GlobalSearchService _searchService;
    private readonly Guid _tenantA = Guid.Parse("11111111-aaaa-bbbb-cccc-111111111111");
    private readonly Guid _tenantB = Guid.Parse("22222222-aaaa-bbbb-cccc-222222222222");

    public GlobalSearchServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Search_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "librarian@alpha.org",
            Username = "librarian",
            Role = "Librarian",
            Permissions = new List<string> { Permissions.Search.Global, Permissions.Search.Advanced }
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _searchService = new GlobalSearchService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<GlobalSearchService>.Instance);
    }

    [Fact]
    public async Task SearchAsync_WithMatchingBookTitle_ReturnsBookResult()
    {
        // Arrange
        var book = new Book(_tenantA)
        {
            Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
            ISBN13 = "9780132350884",
            Edition = "1st",
            Language = "English",
            PublicationYear = 2008,
            Status = "Active"
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "Clean Code",
            EntityType = "All",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Results.Should().Contain(r => r.EntityType == "Book" && r.Title.Contains("Clean Code"));
        result.Value.FacetCounts.ContainsKey("Books").Should().BeTrue();
        result.Value.FacetCounts["Books"].Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task SearchAsync_WithMatchingAuthorName_ReturnsAuthorResult()
    {
        // Arrange
        var author = new Author(_tenantA)
        {
            FullName = "Martin Fowler",
            Nationality = "British",
            Biography = "Software engineer and author"
        };
        _dbContext.Authors.Add(author);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "Fowler",
            EntityType = "Authors"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().Contain(r => r.EntityType == "Author" && r.Title == "Martin Fowler");
    }

    [Fact]
    public async Task SearchAsync_WithMatchingBarcode_ReturnsBookCopyResult()
    {
        // Arrange
        var book = new Book(_tenantA)
        {
            Title = "Refactoring",
            ISBN13 = "9780201485677",
            PublicationYear = 2018
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var copy = new BookCopy(_tenantA)
        {
            BookId = book.Id,
            Barcode = "BARCODE-REF-9999",
            AccessionNumber = "ACC-9999",
            Price = 59.99m,
            Status = "Available",
            Condition = "New"
        };
        _dbContext.BookCopies.Add(copy);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "BARCODE-REF-9999",
            EntityType = "Copies"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().Contain(r => r.EntityType == "Copy" && r.Title.Contains("BARCODE-REF-9999"));
    }

    [Fact]
    public async Task SearchAsync_WithMatchingEventTitle_ReturnsEventResult()
    {
        // Arrange
        var ev = new LibraryEvent(_tenantA)
        {
            Title = "Advanced C# Architecture Workshop",
            Description = "Deep dive into modular monoliths and clean architecture.",
            Category = "Technology",
            EventType = "Hybrid",
            Venue = "Main Hall & Online",
            StartDateTimeUtc = DateTime.UtcNow.AddDays(3),
            EndDateTimeUtc = DateTime.UtcNow.AddDays(3).AddHours(2),
            MaxCapacity = 50,
            Status = "Published"
        };
        _dbContext.LibraryEvents.Add(ev);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "Architecture Workshop",
            EntityType = "Events"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().Contain(r => r.EntityType == "Event" && r.Title.Contains("Architecture Workshop"));
    }

    [Fact]
    public async Task SearchAsync_WithMatchingDigitalResource_ReturnsDigitalResult()
    {
        // Arrange
        var digital = new DigitalResource(_tenantA)
        {
            Title = "Domain-Driven Design eBook",
            Description = "Reference guide for tactical DDD patterns.",
            ResourceType = "EBook",
            AuthorName = "Eric Evans",
            FileFormat = "PDF",
            FileSizeBytes = 1048576,
            StorageKey = "storage/ddd.pdf",
            ContentType = "application/pdf"
        };
        _dbContext.DigitalResources.Add(digital);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "Domain-Driven Design",
            EntityType = "Digital"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().Contain(r => r.EntityType == "Digital" && r.Title.Contains("Domain-Driven Design"));
    }

    [Fact]
    public async Task SearchAsync_WhenUserLacksMemberViewPermission_HidesMemberResults()
    {
        // Arrange - user has only basic permissions
        _currentUser.Role = "Patron";
        _currentUser.Permissions = new List<string> { Permissions.Search.Global };

        var member = new Member(Guid.NewGuid(), _tenantA)
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@secret.org",
            MembershipNumber = "MEM-SECRET-001",
            Status = "Active"
        };
        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "John Doe",
            EntityType = "All"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert: Privacy preservation - Member info must NOT be returned
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().NotContain(r => r.EntityType == "Member");
        result.Value.FacetCounts.GetValueOrDefault("Members", 0).Should().Be(0);
    }

    [Fact]
    public async Task SearchAsync_WhenUserHasMemberViewPermission_ReturnsMemberResults()
    {
        // Arrange - user has explicit Members.View permission
        _currentUser.Permissions = new List<string> { Permissions.Search.Global, Permissions.Members.View };

        var member = new Member(Guid.NewGuid(), _tenantA)
        {
            FirstName = "Alice",
            LastName = "Smith",
            Email = "alice.smith@university.edu",
            MembershipNumber = "MEM-ALICE-100",
            Status = "Active"
        };
        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();

        var request = new GlobalSearchRequest
        {
            Query = "Alice",
            EntityType = "Members"
        };

        // Act
        var result = await _searchService.SearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().Contain(r => r.EntityType == "Member" && r.Title.Contains("Alice"));
    }

    [Fact]
    public async Task SearchAsync_EnforcesTenantIsolation_DoesNotReturnOtherTenantRecords()
    {
        // Arrange: Book belonging to Tenant B (seeded under Tenant B context)
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        var bookB = new Book(_tenantB)
        {
            Title = "Tenant B Proprietary Manual",
            ISBN13 = "9789999000001",
            PublicationYear = 2024
        };
        _dbContext.Books.Add(bookB);
        await _dbContext.SaveChangesAsync();

        // Switch context back to Tenant A
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        var request = new GlobalSearchRequest
        {
            Query = "Proprietary Manual",
            EntityType = "All"
        };

        // Act (current tenant is Tenant A)
        var result = await _searchService.SearchAsync(request);

        // Assert: Zero leakage of Tenant B data
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().NotContain(r => r.Title.Contains("Proprietary Manual"));
    }

    [Fact]
    public async Task AdvancedSearchAsync_WithFilters_ReturnsFilteredCatalog()
    {
        // Arrange
        var book1 = new Book(_tenantA)
        {
            Title = "Distributed Systems with .NET",
            ISBN13 = "9781491950357",
            Language = "English",
            PublicationYear = 2021
        };
        var book2 = new Book(_tenantA)
        {
            Title = "Patterns of Enterprise Architecture",
            ISBN13 = "9780321127426",
            Language = "English",
            PublicationYear = 2002
        };
        _dbContext.Books.AddRange(book1, book2);
        await _dbContext.SaveChangesAsync();

        var request = new AdvancedSearchRequest
        {
            Title = "Distributed Systems",
            YearFrom = 2020,
            YearTo = 2023,
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _searchService.AdvancedSearchAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Results.Should().HaveCount(1);
        result.Value.Results.First().Title.Should().Contain("Distributed Systems");
    }
}
