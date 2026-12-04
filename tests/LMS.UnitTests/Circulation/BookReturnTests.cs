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

public class BookReturnTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public BookReturnTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Circ_Return_{Guid.NewGuid()}")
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

    private async Task<(Member member, BookCopy copy, Loan loan)> SeedActiveLoanAsync(bool isOverdue = false)
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@navy.mil",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-2),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(10),
            TotalActiveLoans = 1,
            OverdueLoansCount = isOverdue ? 1 : 0
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "Compilers and Computer Architecture",
            ISBN13 = "9781111222233"
        };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            AccessionNumber = "ACC-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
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
            LoanDateUtc = DateTime.UtcNow.AddDays(isOverdue ? -20 : -5),
            DueDateUtc = isOverdue ? DateTime.UtcNow.AddDays(-6) : DateTime.UtcNow.AddDays(9),
            Status = isOverdue ? "Overdue" : "Active",
            IssuedBy = "circulation_staff"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        return (member, copy, loan);
    }

    [Fact]
    public async Task ReturnBookAsync_WhenValidLoan_SucceedsAndSetsCopyAvailableAndDecrementsMemberLoans()
    {
        var (member, copy, loan) = await SeedActiveLoanAsync(isOverdue: false);

        var request = new ReturnBookRequest
        {
            LoanId = loan.Id,
            ConditionOnReturn = "Good",
            DamageNoted = false,
            DamageFee = 0,
            Notes = "Clean return"
        };

        var result = await _service.ReturnBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Returned");
        result.Value.ReturnDateUtc.Should().NotBeNull();
        result.Value.ReceivedBy.Should().Be("circulation_staff");

        // Verify copy restored to Available
        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Available");

        // Verify member active loans count decremented
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.TotalActiveLoans.Should().Be(0);

        // Verify return inspection recorded
        var inspection = await _dbContext.ReturnInspections.FirstOrDefaultAsync(i => i.LoanId == loan.Id);
        inspection.Should().NotBeNull();
        inspection!.ConditionOnReturn.Should().Be("Good");
        inspection.DamageNoted.Should().BeFalse();
    }

    [Fact]
    public async Task ReturnBookAsync_WhenDamagedCondition_SetsCopyDamagedAndAssessesFeeToMember()
    {
        var (member, copy, loan) = await SeedActiveLoanAsync(isOverdue: false);

        var request = new ReturnBookRequest
        {
            LoanId = loan.Id,
            ConditionOnReturn = "Damaged",
            DamageNoted = true,
            DamageFee = 15.00m,
            Notes = "Water spill on pages 40-55"
        };

        var result = await _service.ReturnBookAsync(request);

        result.IsSuccess.Should().BeTrue();

        // Verify copy status set to Damaged
        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Damaged");
        updatedCopy.Condition.Should().Be("Damaged");

        // Verify member fine updated
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(15.00m);

        // Verify inspection
        var inspection = await _dbContext.ReturnInspections.FirstOrDefaultAsync(i => i.LoanId == loan.Id);
        inspection!.DamageFeeCharged.Should().Be(15.00m);
        inspection.DamageNoted.Should().BeTrue();
    }

    [Fact]
    public async Task ReturnBookAsync_WhenOverdueItemReturned_DecrementsMemberOverdueLoansCount()
    {
        var (member, copy, loan) = await SeedActiveLoanAsync(isOverdue: true);

        var request = new ReturnBookRequest
        {
            LoanId = loan.Id,
            ConditionOnReturn = "Good"
        };

        var result = await _service.ReturnBookAsync(request);

        result.IsSuccess.Should().BeTrue();

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OverdueLoansCount.Should().Be(0);
        updatedMember.TotalActiveLoans.Should().Be(0);
    }

    [Fact]
    public async Task ReturnBookAsync_WhenLoanAlreadyReturned_ReturnsNotFound()
    {
        var (_, _, loan) = await SeedActiveLoanAsync();
        loan.Status = "Returned";
        loan.ReturnDateUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        var request = new ReturnBookRequest
        {
            LoanId = loan.Id
        };

        var result = await _service.ReturnBookAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Loan.NotFound");
    }

    [Fact]
    public async Task ReturnBookAsync_WhenReturnedByBarcodeScan_CorrectlyResolvesLoan()
    {
        var (member, copy, loan) = await SeedActiveLoanAsync();

        var request = new ReturnBookRequest
        {
            CopyBarcode = copy.Barcode,
            ConditionOnReturn = "Good"
        };

        var result = await _service.ReturnBookAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(loan.Id);
        result.Value.Status.Should().Be("Returned");
    }
}
