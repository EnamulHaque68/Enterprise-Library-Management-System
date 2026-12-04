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

public class BookCopyManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly AccessionService _accessionService;
    private readonly BookCopyService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public BookCopyManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Copies_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "librarian" };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _accessionService = new AccessionService(_dbContext, _tenantContext, _currentUser, NullLogger<AccessionService>.Instance);
        _service = new BookCopyService(_dbContext, _tenantContext, _currentUser, _accessionService, NullLogger<BookCopyService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesCopyAndInitialAudit()
    {
        var book = new Book(_tenantId) { Title = "Clean Architecture" };
        var branch = new Branch(_tenantId) { Name = "Main Branch", Code = "MB-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var request = new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00001",
            Barcode = "BC123456",
            Condition = "New",
            Price = 39.99m,
            Notes = "First batch"
        };

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessionNumber.Should().Be("ACC-2026-00001");
        result.Value.Barcode.Should().Be("BC123456");
        result.Value.Status.Should().Be("Available");
        result.Value.Condition.Should().Be("New");

        var copyInDb = await _dbContext.BookCopies.FirstOrDefaultAsync(bc => bc.Id == result.Value.Id);
        copyInDb.Should().NotBeNull();
        copyInDb!.TenantId.Should().Be(_tenantId);

        var transactions = await _dbContext.InventoryTransactions.Where(t => t.BookCopyId == result.Value.Id).ToListAsync();
        transactions.Should().ContainSingle(t => t.TransactionType == "InitialRegistration");

        var statusHistory = await _dbContext.CopyStatusHistories.Where(h => h.BookCopyId == result.Value.Id).ToListAsync();
        statusHistory.Should().ContainSingle();
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateAccessionNumber_ReturnsConflict()
    {
        var book = new Book(_tenantId) { Title = "Design Patterns" };
        var branch = new Branch(_tenantId) { Name = "North Branch", Code = "NB-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var req1 = new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00099",
            Barcode = "BC0001"
        };
        await _service.CreateAsync(req1);

        var req2 = new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00099",
            Barcode = "BC0002"
        };
        var result = await _service.CreateAsync(req2);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("AccessionNumber.Duplicate");
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateBarcode_ReturnsConflict()
    {
        var book = new Book(_tenantId) { Title = "Refactoring" };
        var branch = new Branch(_tenantId) { Name = "South Branch", Code = "SB-01" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var req1 = new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00101",
            Barcode = "BC-DUPLICATE"
        };
        await _service.CreateAsync(req1);

        var req2 = new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00102",
            Barcode = "BC-DUPLICATE"
        };
        var result = await _service.CreateAsync(req2);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Barcode.Duplicate");
    }

    [Fact]
    public async Task UpdateStatusAsync_ValidTransitions_SucceedsAndAudits()
    {
        var book = new Book(_tenantId) { Title = "TDD By Example" };
        var branch = new Branch(_tenantId) { Name = "Main Branch", Code = "MB-02" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var createRes = await _service.CreateAsync(new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00201",
            Barcode = "BC-STATUS-01"
        });
        var copyId = createRes.Value.Id;

        // Available -> UnderRepair
        var res1 = await _service.UpdateStatusAsync(copyId, new UpdateCopyStatusRequest { Status = "UnderRepair", Reason = "Damaged binding" });
        res1.IsSuccess.Should().BeTrue();
        res1.Value.Status.Should().Be("UnderRepair");

        // UnderRepair -> Available
        var res2 = await _service.UpdateStatusAsync(copyId, new UpdateCopyStatusRequest { Status = "Available", Reason = "Repaired" });
        res2.IsSuccess.Should().BeTrue();
        res2.Value.Status.Should().Be("Available");

        var histories = await _service.GetStatusHistoryAsync(copyId);
        histories.Value.Count.Should().BeGreaterThanOrEqualTo(3);
    }

    [Fact]
    public async Task UpdateStatusAsync_InvalidTransition_ReturnsValidationFailure()
    {
        var book = new Book(_tenantId) { Title = "Patterns of Enterprise App Architecture" };
        var branch = new Branch(_tenantId) { Name = "Main Branch", Code = "MB-03" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var createRes = await _service.CreateAsync(new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00301",
            Barcode = "BC-STATUS-02"
        });
        var copyId = createRes.Value.Id;

        // Withdraw copy
        await _service.WithdrawCopyAsync(copyId, new WithdrawCopyRequest { Reason = "Discarded" });

        // Try transitioning Withdrawn -> Available (forbidden)
        var invalidRes = await _service.UpdateStatusAsync(copyId, new UpdateCopyStatusRequest { Status = "Available" });
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Code.Should().Be("StatusTransition.Invalid");
    }

    [Fact]
    public async Task MoveCopyAsync_ValidBranch_UpdatesBranchAndLogsTransfer()
    {
        var book = new Book(_tenantId) { Title = "Domain Modeling" };
        var branch1 = new Branch(_tenantId) { Name = "Branch 1", Code = "B-01" };
        var branch2 = new Branch(_tenantId) { Name = "Branch 2", Code = "B-02" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddRangeAsync(branch1, branch2);
        await _dbContext.SaveChangesAsync();

        var createRes = await _service.CreateAsync(new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch1.Id,
            AccessionNumber = "ACC-2026-00401",
            Barcode = "BC-MOVE-01"
        });
        var copyId = createRes.Value.Id;

        var moveRes = await _service.MoveCopyAsync(copyId, new MoveCopyRequest
        {
            DestinationBranchId = branch2.Id,
            Reason = "Inter-library loan transfer"
        });

        moveRes.IsSuccess.Should().BeTrue();
        moveRes.Value.BranchId.Should().Be(branch2.Id);

        var transactions = await _service.GetTransactionsAsync(copyId);
        transactions.Value.Should().Contain(t => t.TransactionType == "LocationTransfer" && t.DestinationBranchId == branch2.Id);
    }

    [Fact]
    public async Task DeleteAsync_WhenIssued_PreventsDeletion()
    {
        var book = new Book(_tenantId) { Title = "Concurrency in C#" };
        var branch = new Branch(_tenantId) { Name = "Branch", Code = "B-03" };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.Branches.AddAsync(branch);
        await _dbContext.SaveChangesAsync();

        var createRes = await _service.CreateAsync(new CreateBookCopyRequest
        {
            BookId = book.Id,
            BranchId = branch.Id,
            AccessionNumber = "ACC-2026-00501",
            Barcode = "BC-DEL-01"
        });
        var copyId = createRes.Value.Id;

        // Set status to Issued
        await _service.UpdateStatusAsync(copyId, new UpdateCopyStatusRequest { Status = "Issued" });

        var delRes = await _service.DeleteAsync(copyId);
        delRes.IsSuccess.Should().BeFalse();
        delRes.Error.Code.Should().Be("BookCopy.Issued");
    }
}
