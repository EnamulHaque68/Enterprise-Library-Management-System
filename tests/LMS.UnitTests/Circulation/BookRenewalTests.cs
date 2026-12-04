using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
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

public class BookRenewalTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public BookRenewalTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Circ_Renew_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "circulation_staff" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new CirculationService(_dbContext, _tenantContext, _currentUser, NullLogger<CirculationService>.Instance);

        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Central Library", Code = "CEN-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            MaxSimultaneousLoans = 5,
            LoanPeriodDays = 14,
            MaxRenewalCount = 2,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, BookCopy copy, Loan loan)> SeedLoanForRenewalAsync(int renewalCount = 0, bool isOverdue = false, string memberStatus = "Active")
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Margaret",
            LastName = "Hamilton",
            Email = "margaret@apollo.mit.edu",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = memberStatus,
            MembershipStartDate = DateTime.UtcNow.AddMonths(-3),
            MembershipExpiryDate = memberStatus == "Expired" ? DateTime.UtcNow.AddDays(-1) : DateTime.UtcNow.AddMonths(9),
            TotalActiveLoans = 1,
            OverdueLoansCount = isOverdue ? 1 : 0
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "Apollo Guidance Computer Software Design",
            ISBN13 = "9789999888877"
        };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            Status = "Issued",
            Condition = "Good",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);

        var loan = new Loan(_tenantId)
        {
            BookCopyId = copy.Id,
            MemberId = member.Id,
            BranchId = _branchId,
            LoanDateUtc = DateTime.UtcNow.AddDays(-10),
            DueDateUtc = isOverdue ? DateTime.UtcNow.AddDays(-2) : DateTime.UtcNow.AddDays(4),
            RenewalCount = renewalCount,
            Status = isOverdue ? "Overdue" : "Active",
            IssuedBy = "circulation_staff"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        return (member, copy, loan);
    }

    [Fact]
    public async Task RenewLoanAsync_WhenWithinLimit_IncrementsRenewalCountAndExtendsDueDate()
    {
        var (_, _, loan) = await SeedLoanForRenewalAsync(renewalCount: 0);
        var oldDueDate = loan.DueDateUtc;

        var request = new RenewLoanRequest
        {
            LoanId = loan.Id,
            Notes = "Patron phoned in"
        };

        var result = await _service.RenewLoanAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.RenewalCount.Should().Be(1);
        result.Value.DueDateUtc.Should().BeAfter(oldDueDate);

        var renewalRecord = await _dbContext.LoanRenewals.FirstOrDefaultAsync(r => r.LoanId == loan.Id);
        renewalRecord.Should().NotBeNull();
        renewalRecord!.OldDueDateUtc.Date.Should().Be(oldDueDate.Date);
        renewalRecord.RenewedBy.Should().Be("circulation_staff");
    }

    [Fact]
    public async Task RenewLoanAsync_WhenMaxRenewalsReached_ReturnsValidationFailure()
    {
        // MaxRenewalCount is 2
        var (_, _, loan) = await SeedLoanForRenewalAsync(renewalCount: 2);

        var request = new RenewLoanRequest
        {
            LoanId = loan.Id
        };

        var result = await _service.RenewLoanAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Loan.MaxRenewalsExceeded");
    }

    [Fact]
    public async Task RenewLoanAsync_WhenMemberExpired_ReturnsValidationFailure()
    {
        var (member, _, loan) = await SeedLoanForRenewalAsync(renewalCount: 0);
        member.MembershipExpiryDate = DateTime.UtcNow.AddDays(-2);
        await _dbContext.SaveChangesAsync();

        var request = new RenewLoanRequest
        {
            LoanId = loan.Id
        };

        var result = await _service.RenewLoanAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.Expired");
    }

    [Fact]
    public async Task RenewLoanAsync_WhenOverdueLoanRenewed_RestoresLoanStatusToActive()
    {
        var (member, _, loan) = await SeedLoanForRenewalAsync(renewalCount: 0, isOverdue: true);

        var request = new RenewLoanRequest
        {
            LoanId = loan.Id
        };

        var result = await _service.RenewLoanAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Active");

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OverdueLoansCount.Should().Be(0);
    }
}
