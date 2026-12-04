using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Inventory;

public class StocktakeManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly StocktakeService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public StocktakeManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Stocktake_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "auditor" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new StocktakeService(_dbContext, _tenantContext, _currentUser, NullLogger<StocktakeService>.Instance);
    }

    [Fact]
    public async Task CreateStocktakeAsync_SnapshotsBranchCopiesAsMissing()
    {
        var book = new Book(_tenantId) { Title = "Book 1" };
        await _dbContext.Books.AddAsync(book);

        var branch = new Branch(_tenantId) { Name = "Audit Branch", Code = "AB-01" };
        await _dbContext.Branches.AddAsync(branch);

        var copy1 = new BookCopy(_tenantId) { BookId = book.Id, BranchId = branch.Id, AccessionNumber = "AC-01", Barcode = "BC-01", Status = "Available" };
        var copy2 = new BookCopy(_tenantId) { BookId = book.Id, BranchId = branch.Id, AccessionNumber = "AC-02", Barcode = "BC-02", Status = "Available" };
        await _dbContext.BookCopies.AddRangeAsync(copy1, copy2);
        await _dbContext.SaveChangesAsync();

        var request = new CreateStocktakeRequest
        {
            BranchId = branch.Id,
            Title = "Q4 Physical Inventory Audit"
        };

        var result = await _service.CreateStocktakeAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Q4 Physical Inventory Audit");
        result.Value.TotalExpected.Should().Be(2);
        result.Value.MissingCount.Should().Be(2);
        result.Value.MatchedCount.Should().Be(0);
    }

    [Fact]
    public async Task ScanItemAsync_MatchedLocation_UpdatesStatusToMatched()
    {
        var book = new Book(_tenantId) { Title = "Book 2" };
        await _dbContext.Books.AddAsync(book);

        var branch = new Branch(_tenantId) { Name = "Audit Branch 2", Code = "AB-02" };
        await _dbContext.Branches.AddAsync(branch);

        var location = new Location(_tenantId) { BranchId = branch.Id, Code = "LOC-1", Name = "Shelf 1" };
        await _dbContext.Locations.AddAsync(location);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            LocationId = location.Id,
            AccessionNumber = "AC-SCAN-01",
            Barcode = "BC-SCAN-01",
            Status = "Available"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var sessionRes = await _service.CreateStocktakeAsync(new CreateStocktakeRequest { BranchId = branch.Id, Title = "Scan Audit" });
        var sessionId = sessionRes.Value.Id;

        var scanRes = await _service.ScanItemAsync(sessionId, new ScanStocktakeItemRequest
        {
            Barcode = "BC-SCAN-01",
            CurrentLocationId = location.Id
        });

        scanRes.IsSuccess.Should().BeTrue();
        scanRes.Value.DiscrepancyStatus.Should().Be("Matched");

        var session = await _service.GetByIdAsync(sessionId);
        session.Value.MatchedCount.Should().Be(1);
        session.Value.MissingCount.Should().Be(0);
    }

    [Fact]
    public async Task FinalizeStocktakeAsync_WithMarkMissingAsLost_ReconcilesStatus()
    {
        var book = new Book(_tenantId) { Title = "Book 3" };
        await _dbContext.Books.AddAsync(book);

        var branch = new Branch(_tenantId) { Name = "Audit Branch 3", Code = "AB-03" };
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "AC-LOST-01",
            Barcode = "BC-LOST-01",
            Status = "Available"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var sessionRes = await _service.CreateStocktakeAsync(new CreateStocktakeRequest { BranchId = branch.Id, Title = "Finalize Audit" });
        var sessionId = sessionRes.Value.Id;

        // Finalize without scanning -> mark missing as lost
        var finalizeRes = await _service.FinalizeStocktakeAsync(sessionId, new FinalizeStocktakeRequest
        {
            MarkMissingAsLost = true,
            Notes = "Finalized with missing items written off"
        });

        finalizeRes.IsSuccess.Should().BeTrue();
        finalizeRes.Value.Status.Should().Be("Completed");

        var copyInDb = await _dbContext.BookCopies.FindAsync(copy.Id);
        copyInDb!.Status.Should().Be("Lost");
    }
}
