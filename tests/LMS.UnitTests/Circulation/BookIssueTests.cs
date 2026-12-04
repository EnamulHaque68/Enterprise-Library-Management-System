using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Circulation;

public class BookIssueTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public BookIssueTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Circ_Issue_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "circulation_staff" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new CirculationService(_dbContext, _tenantContext, _currentUser, NullLogger<CirculationService>.Instance);

        // Seed Branch & MembershipType
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Central Library", Code = "CEN-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            MaxSimultaneousLoans = 3,
            LoanPeriodDays = 14,
            MaxRenewalCount = 2,
            MaxFineThreshold = 25.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, BookCopy copy)> SeedMemberAndCopyAsync(string copyStatus = "Available", int activeLoans = 0, decimal fineBalance = 0)
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@analytical.org",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11),
            TotalActiveLoans = activeLoans,
            OverdueLoansCount = 0,
            OutstandingFineBalance = fineBalance
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "Sketch of the Analytical Engine",
            ISBN13 = "9780123456789"
        };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            AccessionNumber = "ACC-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            Status = copyStatus,
            Condition = "Good",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        return (member, copy);
    }

    [Fact]
    public async Task IssueBookAsync_WhenEligibleAndCopyAvailable_SucceedsAndAtomicallyUpdatesCopyStatusAndMemberLoans()
    {
        var (member, copy) = await SeedMemberAndCopyAsync("Available", activeLoans: 0);

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId,
            Notes = "Standard issue"
        };

        var result = await _service.IssueBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Active");
        result.Value.MemberName.Should().Be("Ada Lovelace");
        result.Value.CopyBarcode.Should().Be(copy.Barcode);
        result.Value.DueDateUtc.Should().BeAfter(DateTime.UtcNow.AddDays(13));

        // Verify copy status
        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Issued");

        // Verify member loans count
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.TotalActiveLoans.Should().Be(1);

        // Verify audit logs
        var history = await _dbContext.CopyStatusHistories.FirstOrDefaultAsync(h => h.BookCopyId == copy.Id);
        history.Should().NotBeNull();
        history!.FromStatus.Should().Be("Available");
        history.ToStatus.Should().Be("Issued");

        var invTx = await _dbContext.InventoryTransactions.FirstOrDefaultAsync(t => t.BookCopyId == copy.Id);
        invTx.Should().NotBeNull();
        invTx!.NewStatus.Should().Be("Issued");
    }

    [Fact]
    public async Task IssueBookAsync_WhenCopyStatusIsNotAvailable_ReturnsConflict()
    {
        var (member, copy) = await SeedMemberAndCopyAsync("Issued", activeLoans: 0);

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id
        };

        var result = await _service.IssueBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("BookCopy.NotAvailable");
    }

    [Fact]
    public async Task IssueBookAsync_WhenMemberBorrowingCapReached_FailsEligibility()
    {
        // MaxSimultaneousLoans is 3
        var (member, copy) = await SeedMemberAndCopyAsync("Available", activeLoans: 3);

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id
        };

        var result = await _service.IssueBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.LoanCapReached");
    }

    [Fact]
    public async Task IssueBookAsync_WhenMemberFineExceedsThreshold_FailsEligibility()
    {
        // MaxFineThreshold is 25.00m
        var (member, copy) = await SeedMemberAndCopyAsync("Available", activeLoans: 0, fineBalance: 30.00m);

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id
        };

        var result = await _service.IssueBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.FineExceeded");
    }

    [Fact]
    public async Task IssueBookAsync_WhenMemberHasOverdueLoans_FailsEligibility()
    {
        var (member, copy) = await SeedMemberAndCopyAsync("Available", activeLoans: 1);
        member.OverdueLoansCount = 1;
        await _dbContext.SaveChangesAsync();

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id
        };

        var result = await _service.IssueBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.HasOverdueLoans");
    }

    [Fact]
    public async Task IssueBookAsync_WhenDueDateOverrideProvided_UsesSpecifiedDueDate()
    {
        var (member, copy) = await SeedMemberAndCopyAsync("Available");
        var customDueDate = DateTime.UtcNow.AddDays(30);

        var request = new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            DueDateOverride = customDueDate
        };

        var result = await _service.IssueBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.DueDateUtc.Date.Should().Be(customDueDate.Date);
    }

    [Fact]
    public async Task IssueBookAsync_WhenScanningCardBarcodeAndCopyBarcode_ResolvesCorrectly()
    {
        var (member, copy) = await SeedMemberAndCopyAsync("Available");
        var cardBarcode = "CARD-" + Guid.NewGuid().ToString("N")[..6];
        var card = new LibraryCard(_tenantId)
        {
            MemberId = member.Id,
            Barcode = cardBarcode,
            Status = "Active",
            ExpiryDate = DateTime.UtcNow.AddYears(1)
        };
        await _dbContext.LibraryCards.AddAsync(card);
        await _dbContext.SaveChangesAsync();

        var request = new IssueBookRequest
        {
            MemberBarcodeOrNumber = cardBarcode,
            CopyBarcode = copy.Barcode
        };

        var result = await _service.IssueBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.MemberId.Should().Be(member.Id);
        result.Value.BookCopyId.Should().Be(copy.Id);
    }
}
