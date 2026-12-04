using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Finance;

public class FineAssessmentAndCalculationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FinanceService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public FineAssessmentAndCalculationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Fine_Calc_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "finance_officer" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new FinanceService(_dbContext, _tenantContext, _currentUser, NullLogger<FinanceService>.Instance);

        // Seed Branch & MembershipType
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Main Branch", Code = "MB-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            DailyFineAmount = 0.50m,
            GracePeriodDays = 2,
            MaxFineThreshold = 20.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, BookCopy copy, Loan loan)> SeedLoanFixturesAsync(int daysOverdue = 5)
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@analytical.org",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(12),
            OutstandingFineBalance = 0m
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId) { Title = "Computational Dynamics", ISBN13 = "9781234567890" };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-FIN-01",
            AccessionNumber = "ACC-FIN-01",
            Status = "Issued",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);

        var loan = new Loan(_tenantId)
        {
            MemberId = member.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId,
            LoanDateUtc = DateTime.UtcNow.AddDays(-20),
            DueDateUtc = DateTime.UtcNow.Date.AddDays(-daysOverdue),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        return (member, copy, loan);
    }

    [Fact]
    public async Task AssessFineAsync_WhenValidData_CreatesChargeAndIncrementsMemberBalance()
    {
        var (member, _, loan) = await SeedLoanFixturesAsync();

        var request = new AssessFineRequest
        {
            MemberId = member.Id,
            LoanId = loan.Id,
            Amount = 15.00m,
            Reason = "Overdue",
            Description = "Overdue return fine"
        };

        var result = await _service.AssessFineAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(15.00m);
        result.Value.RemainingAmount.Should().Be(15.00m);
        result.Value.Status.Should().Be("Unpaid");

        // Verify database and member balance
        var chargeInDb = await _dbContext.FineCharges.FindAsync(result.Value.Id);
        chargeInDb.Should().NotBeNull();
        chargeInDb!.Amount.Should().Be(15.00m);

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(15.00m);
    }

    [Fact]
    public async Task AssessFineAsync_WhenInvalidAmount_ReturnsValidationError()
    {
        var (member, _, _) = await SeedLoanFixturesAsync();

        var request = new AssessFineRequest
        {
            MemberId = member.Id,
            Amount = -5.00m,
            Reason = "Damage"
        };

        var result = await _service.AssessFineAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Fine.InvalidAmount");
    }

    [Fact]
    public async Task AssessFineAsync_WhenLoanDoesNotBelongToMember_ReturnsValidationFailure()
    {
        var (member1, _, loan1) = await SeedLoanFixturesAsync();
        var (member2, _, _) = await SeedLoanFixturesAsync();

        var request = new AssessFineRequest
        {
            MemberId = member2.Id, // Member 2 attempting to assess fine against Member 1's loan
            LoanId = loan1.Id,
            Amount = 10.00m,
            Reason = "Overdue"
        };

        var result = await _service.AssessFineAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Loan.MemberMismatch");
    }

    [Fact]
    public async Task CalculateOverdueFineAsync_WithinGracePeriod_ReturnsZeroFine()
    {
        // Loan overdue by 1 day, grace period is 2 days
        var (_, _, loan) = await SeedLoanFixturesAsync(daysOverdue: 1);

        var result = await _service.CalculateOverdueFineAsync(loan.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.DaysOverdue.Should().Be(1);
        result.Value.GracePeriodDays.Should().Be(2);
        result.Value.ChargeableDays.Should().Be(0);
        result.Value.CalculatedFineAmount.Should().Be(0m);
    }

    [Fact]
    public async Task CalculateOverdueFineAsync_ExceedingGracePeriod_CalculatesDailyFine()
    {
        // Loan overdue by 5 days, grace period is 2 days -> 3 chargeable days @ $0.50/day = $1.50
        var (_, _, loan) = await SeedLoanFixturesAsync(daysOverdue: 5);

        var result = await _service.CalculateOverdueFineAsync(loan.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.DaysOverdue.Should().Be(5);
        result.Value.GracePeriodDays.Should().Be(2);
        result.Value.ChargeableDays.Should().Be(3);
        result.Value.DailyRate.Should().Be(0.50m);
        result.Value.CalculatedFineAmount.Should().Be(1.50m);
    }

    [Fact]
    public async Task CalculateOverdueFineAsync_ExceedingMaxCap_CapsAtMembershipThreshold()
    {
        // Loan overdue by 100 days -> would be 98 * 0.50 = $49.00, but cap is $20.00
        var (_, _, loan) = await SeedLoanFixturesAsync(daysOverdue: 100);

        var result = await _service.CalculateOverdueFineAsync(loan.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.CalculatedFineAmount.Should().Be(20.00m);
    }
}
