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

public class PublicCatalogMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly PublicOpacService _serviceA;
    private readonly PublicOpacService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public PublicCatalogMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_Opac_TenantSec_{Guid.NewGuid()}";
        var optionsA = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var optionsB = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        _tenantContextA = new TenantContext();
        _tenantContextA.SetTenant(_tenantA, "TENANT_A", "Alpha University Library");

        _tenantContextB = new TenantContext();
        _tenantContextB.SetTenant(_tenantB, "TENANT_B", "Beta Municipal Library");

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        _serviceA = new PublicOpacService(_dbContextTenantA, _tenantContextA, NullLogger<PublicOpacService>.Instance);
        _serviceB = new PublicOpacService(_dbContextTenantB, _tenantContextB, NullLogger<PublicOpacService>.Instance);
    }

    [Fact]
    public async Task PublicOpac_TenantIsolation_SearchOnlyReturnsCurrentTenantBooks()
    {
        // Arrange
        var bookA = new Book(_tenantA) { Title = "Calculus Alpha Edition", Status = "Active", IsActive = true };
        var bookB = new Book(_tenantB) { Title = "Calculus Beta Edition", Status = "Active", IsActive = true };

        await _dbContextTenantA.Books.AddAsync(bookA);
        await _dbContextTenantA.SaveChangesAsync();

        await _dbContextTenantB.Books.AddAsync(bookB);
        await _dbContextTenantB.SaveChangesAsync();

        // Act - Query with Tenant A
        var resultsA = await _serviceA.SearchCatalogAsync(new PublicCatalogSearchRequest { SearchTerm = "Calculus" });

        // Act - Query with Tenant B
        var resultsB = await _serviceB.SearchCatalogAsync(new PublicCatalogSearchRequest { SearchTerm = "Calculus" });

        // Assert
        resultsA.Items.Should().HaveCount(1);
        resultsA.Items.First().Title.Should().Be("Calculus Alpha Edition");

        resultsB.Items.Should().HaveCount(1);
        resultsB.Items.First().Title.Should().Be("Calculus Beta Edition");
    }

    [Fact]
    public async Task PublicOpac_TenantIsolation_DirectBookIdLookup_ReturnsNullForForeignTenant()
    {
        // Arrange
        var bookB = new Book(_tenantB) { Title = "Confidential Beta Research", Status = "Active", IsActive = true };
        await _dbContextTenantB.Books.AddAsync(bookB);
        await _dbContextTenantB.SaveChangesAsync();

        // Act - Attempt to access Tenant B's book via Tenant A's OPAC service
        var resultFromA = await _serviceA.GetBookDetailsAsync(bookB.Id);

        // Assert
        resultFromA.Should().BeNull("Tenant A should never be able to discover or load Tenant B's catalog record by ID.");
    }

    [Fact]
    public async Task PublicOpac_TenantIsolation_HomeMetrics_OnlyAggregatesCurrentTenantData()
    {
        // Arrange
        var tenantA = new Tenant(_tenantA) { Name = "Alpha University Library", Code = "TENANT_A" };
        var tenantB = new Tenant(_tenantB) { Name = "Beta Municipal Library", Code = "TENANT_B" };
        await _dbContextTenantA.Tenants.AddRangeAsync(tenantA, tenantB);

        var bookA = new Book(_tenantA) { Title = "Book 1 in Alpha", Status = "Active", IsActive = true };
        var copyA = new BookCopy(_tenantA) { Book = bookA, Barcode = "BC-A1", Status = "Available", IsActive = true };
        await _dbContextTenantA.Books.AddAsync(bookA);
        await _dbContextTenantA.BookCopies.AddAsync(copyA);
        await _dbContextTenantA.SaveChangesAsync();

        var bookB1 = new Book(_tenantB) { Title = "Book 1 in Beta", Status = "Active", IsActive = true };
        var bookB2 = new Book(_tenantB) { Title = "Book 2 in Beta", Status = "Active", IsActive = true };
        var copyB1 = new BookCopy(_tenantB) { Book = bookB1, Barcode = "BC-B1", Status = "Available", IsActive = true };
        var copyB2 = new BookCopy(_tenantB) { Book = bookB2, Barcode = "BC-B2", Status = "Available", IsActive = true };
        await _dbContextTenantB.Books.AddRangeAsync(bookB1, bookB2);
        await _dbContextTenantB.BookCopies.AddRangeAsync(copyB1, copyB2);
        await _dbContextTenantB.SaveChangesAsync();

        // Act
        var homeA = await _serviceA.GetOpacHomeAsync();
        var homeB = await _serviceB.GetOpacHomeAsync();

        // Assert
        homeA.TenantName.Should().Be("Alpha University Library");
        homeA.TotalPublishedBooks.Should().Be(1);
        homeA.TotalAvailableCopies.Should().Be(1);

        homeB.TenantName.Should().Be("Beta Municipal Library");
        homeB.TotalPublishedBooks.Should().Be(2);
        homeB.TotalAvailableCopies.Should().Be(2);
    }

    [Fact]
    public async Task PublicOpac_TenantIsolation_BranchCopies_OnlyAggregatesCurrentTenantBranches()
    {
        // Arrange
        var libA = new Library(_tenantA) { Name = "Alpha Central Library", Status = "Active", IsActive = true };
        var branchA = new Branch(_tenantA) { Name = "Alpha Central Branch", Library = libA, Status = "Active", IsActive = true };
        var bookA = new Book(_tenantA) { Title = "Distributed Systems", Status = "Active", IsActive = true };

        await _dbContextTenantA.Libraries.AddAsync(libA);
        await _dbContextTenantA.Branches.AddAsync(branchA);
        await _dbContextTenantA.Books.AddAsync(bookA);
        await _dbContextTenantA.SaveChangesAsync();

        var copyA = new BookCopy(_tenantA) { BookId = bookA.Id, BranchId = branchA.Id, Barcode = "DS-A", Status = "Available", IsActive = true };
        await _dbContextTenantA.BookCopies.AddAsync(copyA);
        await _dbContextTenantA.SaveChangesAsync();

        // Act
        var details = await _serviceA.GetBookDetailsAsync(bookA.Id);

        // Assert
        details.Should().NotBeNull();
        details!.Branches.Should().HaveCount(1);
        details.Branches.First().BranchName.Should().Be("Alpha Central Branch");
        details.Branches.First().Copies.Should().HaveCount(1);
        details.Branches.First().Copies.First().Barcode.Should().Be("DS-A");
    }
}
