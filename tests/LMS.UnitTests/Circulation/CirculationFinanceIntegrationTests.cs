using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Circulation;

public class CirculationFinanceIntegrationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _circulationService;
    private readonly FinanceService _financeService;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public CirculationFinanceIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Circ_Fin_Integration_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian_cashier" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        _circulationService = new CirculationService(_dbContext, _tenantContext, _currentUser, NullLogger<CirculationService>.Instance);
        _financeService = new FinanceService(_dbContext, _tenantContext, _currentUser, NullLogger<FinanceService>.Instance);

        // Seed Branch & MembershipType
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Main Branch", Code = "MB-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            DailyFineAmount = 1.00m,
            GracePeriodDays = 0,
            MaxFineThreshold = 20.00m,
            MaxSimultaneousLoans = 5,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, BookCopy copy)> SeedMemberAndBookCopyAsync()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Alan",
            LastName = "Turing",
            Email = "alan@bletchley.gov.uk",
            MembershipNumber = "MEM-TURING-01",
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(12),
            OutstandingFineBalance = 0m
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId) { Title = "Computing Machinery and Intelligence", ISBN13 = "9780198642190" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-TURING-01",
            AccessionNumber = "ACC-TURING-01",
            Status = "Available",
            Condition = "Good",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        return (member, copy);
    }

    [Fact]
    public async Task ReturnBookAsync_WhenOverdue_AutomaticallyAssessesOverdueFineCharge()
    {
        var (member, copy) = await SeedMemberAndBookCopyAsync();

        // 1. Issue book
        var issueResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });
        issueResult.IsSuccess.Should().BeTrue();

        // 2. Backdate due date by 5 days
        var loan = await _dbContext.Loans.FindAsync(issueResult.Value.Id);
        loan!.DueDateUtc = DateTime.UtcNow.Date.AddDays(-5);
        loan.Status = "Overdue";
        await _dbContext.SaveChangesAsync();

        // 3. Return book
        var returnResult = await _circulationService.ReturnBookAsync(new ReturnBookRequest
        {
            LoanId = loan.Id,
            ConditionOnReturn = "Good"
        });
        returnResult.IsSuccess.Should().BeTrue();

        // 4. Verify FineCharge was automatically generated
        var fine = await _dbContext.FineCharges.FirstOrDefaultAsync(f => f.LoanId == loan.Id);
        fine.Should().NotBeNull();
        fine!.Reason.Should().Be("Overdue");
        fine.Status.Should().Be("Unpaid");
        fine.Amount.Should().Be(5.00m); // 5 days @ $1.00/day

        // 5. Verify member outstanding fine balance is updated
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(5.00m);
    }

    [Fact]
    public async Task ReturnBookAsync_WhenDamageAssessed_AutomaticallyCreatesDamageFineCharge()
    {
        var (member, copy) = await SeedMemberAndBookCopyAsync();

        var issueResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });

        var returnResult = await _circulationService.ReturnBookAsync(new ReturnBookRequest
        {
            LoanId = issueResult.Value.Id,
            ConditionOnReturn = "Damaged",
            DamageNoted = true,
            DamageFee = 12.50m
        });

        returnResult.IsSuccess.Should().BeTrue();

        // Verify FineCharge created for damage
        var damageFine = await _dbContext.FineCharges.FirstOrDefaultAsync(f => f.LoanId == issueResult.Value.Id && f.Reason == "Damage");
        damageFine.Should().NotBeNull();
        damageFine!.Amount.Should().Be(12.50m);
        damageFine.Status.Should().Be("Unpaid");

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(12.50m);
    }

    [Fact]
    public async Task RecordPaymentAsync_WhenBalanceReducedBelowThreshold_AllowsMemberToBorrowAgain()
    {
        var (member, copy) = await SeedMemberAndBookCopyAsync();

        // Put member in excessive fine standing ($25 > $20 threshold)
        await _financeService.AssessFineAsync(new AssessFineRequest
        {
            MemberId = member.Id,
            Amount = 25.00m,
            Reason = "Damage"
        });

        // Verify borrowing is blocked due to fine threshold
        var issueAttempt1 = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });
        issueAttempt1.IsFailure.Should().BeTrue();
        issueAttempt1.Error.Code.Should().Be("Member.FineExceeded");

        // Pay $15 (balance reduces from $25 to $10, which is below the $20 threshold)
        var payResult = await _financeService.RecordPaymentAsync(new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 15.00m,
            PaymentMethod = "Cash"
        });
        payResult.IsSuccess.Should().BeTrue();

        // Verify member can now borrow book successfully
        var issueAttempt2 = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });
        issueAttempt2.IsSuccess.Should().BeTrue();
        issueAttempt2.Value.Status.Should().Be("Active");
    }
}
