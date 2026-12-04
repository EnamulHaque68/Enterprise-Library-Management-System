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
using Xunit;

namespace LMS.UnitTests.Inventory;

public class InventoryTransactionTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly InventoryTransactionService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public InventoryTransactionTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_InvTrans_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "inventory_admin" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new InventoryTransactionService(_dbContext, _tenantContext, _currentUser);
    }

    [Fact]
    public async Task RecordAdjustmentAsync_LostAdjustment_UpdatesCopyAndLogsTransaction()
    {
        var book = new Book(_tenantId) { Title = "Practical Vim" };
        var branch = new Branch(_tenantId) { Name = "Tech Branch", Code = "TB-02" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-ADJ-01",
            Barcode = "BC-ADJ-01",
            Status = "Available",
            Condition = "Good"
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        var request = new CreateInventoryAdjustmentRequest
        {
            BookCopyId = copy.Id,
            AdjustmentType = "Lost",
            NewStatus = "Lost",
            Reason = "Item not found during annual inventory audit",
            Notes = "Reconciled with patron report"
        };

        var result = await _service.RecordAdjustmentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.NewStatus.Should().Be("Lost");
        result.Value.TransactionType.Should().Be("Lost");

        var copyInDb = await _dbContext.BookCopies.FindAsync(copy.Id);
        copyInDb!.Status.Should().Be("Lost");

        var histories = await _dbContext.CopyStatusHistories.Where(h => h.BookCopyId == copy.Id).ToListAsync();
        histories.Should().ContainSingle(h => h.ToStatus == "Lost");
    }

    [Fact]
    public async Task GetInventorySummaryAsync_CalculatesCorrectAggregates()
    {
        var branch1 = new Branch(_tenantId) { Name = "Branch 1", Code = "B1" };
        var branch2 = new Branch(_tenantId) { Name = "Branch 2", Code = "B2" };
        await _dbContext.Branches.AddRangeAsync(branch1, branch2);

        // Add 3 copies: 2 Available, 1 Issued
        var c1 = new BookCopy(_tenantId) { BookId = Guid.NewGuid(), BranchId = branch1.Id, AccessionNumber = "A1", Barcode = "B1", Status = "Available" };
        var c2 = new BookCopy(_tenantId) { BookId = Guid.NewGuid(), BranchId = branch1.Id, AccessionNumber = "A2", Barcode = "B2", Status = "Available" };
        var c3 = new BookCopy(_tenantId) { BookId = Guid.NewGuid(), BranchId = branch2.Id, AccessionNumber = "A3", Barcode = "B3", Status = "Issued" };

        await _dbContext.BookCopies.AddRangeAsync(c1, c2, c3);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetInventorySummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCopies.Should().Be(3);
        result.Value.AvailableCopies.Should().Be(2);
        result.Value.IssuedCopies.Should().Be(1);
        result.Value.BranchSummaries.Should().HaveCount(2);
    }
}
