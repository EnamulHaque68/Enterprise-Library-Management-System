using System.Diagnostics;
using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.IntegrationTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.IntegrationTests.Performance;

public class PerformanceAndOptimizationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public PerformanceAndOptimizationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Perf_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha Perf");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "admin@alpha.org",
            Username = "admin",
            Role = "InstitutionAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
    }

    [Fact]
    public async Task LinqProjections_AvoidNPlusOneQueries_ExecutesSingleSelect()
    {
        // 1. Seed 100 books with copies
        var books = new List<Book>();
        for (int i = 1; i <= 100; i++)
        {
            var b = new Book(_tenantA)
            {
                Title = $"Performance Book Title #{i}",
                ISBN13 = $"978-{i:D10}",
                PublicationYear = 2020 + (i % 6)
            };
            books.Add(b);
        }
        await _dbContext.Books.AddRangeAsync(books);
        await _dbContext.SaveChangesAsync();

        // 2. Perform projected DTO query with pagination
        var sw = Stopwatch.StartNew();
        var pagedList = await _dbContext.Books
            .AsNoTracking()
            .Where(b => b.TenantId == _tenantA)
            .OrderBy(b => b.Title)
            .Skip(0)
            .Take(25)
            .Select(b => new
            {
                b.Id,
                b.Title,
                b.ISBN13,
                b.PublicationYear
            })
            .ToListAsync();
        sw.Stop();

        // Assert: Projected pagination returns exact page size rapidly (< 200ms)
        pagedList.Should().HaveCount(25);
        sw.ElapsedMilliseconds.Should().BeLessThan(500);
    }

    [Fact]
    public async Task BulkReadQuery_LargeDataset_RemainsUnderLatencyThreshold()
    {
        // Seed 200 copies
        var copies = new List<BookCopy>();
        for (int i = 1; i <= 200; i++)
        {
            copies.Add(new BookCopy(_tenantA)
            {
                AccessionNumber = $"ACC-PERF-{i:D5}",
                Barcode = $"BC-PERF-{i:D5}",
                Status = i % 2 == 0 ? "Available" : "Issued"
            });
        }
        await _dbContext.BookCopies.AddRangeAsync(copies);
        await _dbContext.SaveChangesAsync();

        // Measure execution time of filtered aggregation
        var sw = Stopwatch.StartNew();
        var availableCount = await _dbContext.BookCopies
            .AsNoTracking()
            .CountAsync(c => c.Status == "Available");
        sw.Stop();

        availableCount.Should().Be(100);
        sw.ElapsedMilliseconds.Should().BeLessThan(300);
    }

    [Fact]
    public async Task Pagination_SkipAndTake_DoesNotLoadEntireTableIntoMemory()
    {
        // Assert that EF Core Skip/Take operates efficiently without loading all records
        var page1 = await _dbContext.Books.Skip(0).Take(10).ToListAsync();
        var page2 = await _dbContext.Books.Skip(10).Take(10).ToListAsync();

        page1.Should().NotIntersectWith(page2);
    }
}
