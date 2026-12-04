using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Reservations;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Reservations;

public class ReservationCreationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ReservationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public ReservationCreationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Res_Creation_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian_staff" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new ReservationService(_dbContext, _tenantContext, _currentUser, NullLogger<ReservationService>.Instance);

        // Seed Branch & MembershipType
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Main Branch", Code = "MB-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            MaxSimultaneousLoans = 5,
            MaxFineThreshold = 20.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, Book book)> SeedMemberAndBookAsync(
        string memberStatus = "Active",
        int overdueLoans = 0,
        decimal fineBalance = 0,
        DateTime? expiryDate = null)
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@navy.mil",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = memberStatus,
            MembershipStartDate = DateTime.UtcNow.AddMonths(-2),
            MembershipExpiryDate = expiryDate ?? DateTime.UtcNow.AddMonths(10),
            OverdueLoansCount = overdueLoans,
            OutstandingFineBalance = fineBalance
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "Compilers: Principles, Techniques, and Tools",
            ISBN13 = "9780321486813"
        };
        await _dbContext.Books.AddAsync(book);
        await _dbContext.SaveChangesAsync();

        return (member, book);
    }

    [Fact]
    public async Task CreateReservationAsync_WhenEligible_PlacesReservationAtCorrectQueuePosition()
    {
        var (member, book) = await SeedMemberAndBookAsync();

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId,
            Notes = "First in line"
        };

        var result = await _service.CreateReservationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.BookId.Should().Be(book.Id);
        result.Value.MemberId.Should().Be(member.Id);
        result.Value.Status.Should().Be("Queued");
        result.Value.QueuePosition.Should().Be(1);

        var reservationInDb = await _dbContext.Reservations.FindAsync(result.Value.Id);
        reservationInDb.Should().NotBeNull();
        reservationInDb!.QueuePosition.Should().Be(1);
        reservationInDb.Status.Should().Be("Queued");
    }

    [Fact]
    public async Task CreateReservationAsync_WhenMultipleReservationsExist_CalculatesSequentialQueuePositions()
    {
        var (member1, book) = await SeedMemberAndBookAsync();
        var (member2, _) = await SeedMemberAndBookAsync();

        var res1 = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member1.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        var res2 = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member2.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        res1.IsSuccess.Should().BeTrue();
        res1.Value.QueuePosition.Should().Be(1);

        res2.IsSuccess.Should().BeTrue();
        res2.Value.QueuePosition.Should().Be(2);
    }

    [Fact]
    public async Task CreateReservationAsync_WhenDuplicateActiveReservation_ReturnsConflict()
    {
        var (member, book) = await SeedMemberAndBookAsync();

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        };

        var res1 = await _service.CreateReservationAsync(request);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await _service.CreateReservationAsync(request);
        res2.IsFailure.Should().BeTrue();
        res2.Error.Code.Should().Be("Reservation.DuplicateActive");
    }

    [Fact]
    public async Task CreateReservationAsync_WhenMemberAlreadyBorrowedTitle_ReturnsConflict()
    {
        var (member, book) = await SeedMemberAndBookAsync();

        // Seed a copy and an active loan for this member
        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-BORROWED-01",
            AccessionNumber = "ACC-BORROWED-01",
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
            LoanDateUtc = DateTime.UtcNow.AddDays(-2),
            DueDateUtc = DateTime.UtcNow.AddDays(12),
            Status = "Active"
        };
        await _dbContext.Loans.AddAsync(loan);
        await _dbContext.SaveChangesAsync();

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        };

        var result = await _service.CreateReservationAsync(request);
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Reservation.AlreadyBorrowed");
    }

    [Fact]
    public async Task CreateReservationAsync_WhenMemberHasOverdueLoans_FailsEligibility()
    {
        var (member, book) = await SeedMemberAndBookAsync(overdueLoans: 2);

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        };

        var result = await _service.CreateReservationAsync(request);
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.HasOverdueLoans");
    }

    [Fact]
    public async Task CreateReservationAsync_WhenMemberFinesExceedThreshold_FailsEligibility()
    {
        var (member, book) = await SeedMemberAndBookAsync(fineBalance: 50.00m); // Threshold is 20.00m

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        };

        var result = await _service.CreateReservationAsync(request);
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.FineExceeded");
    }

    [Fact]
    public async Task CreateReservationAsync_WhenMembershipExpired_FailsEligibility()
    {
        var (member, book) = await SeedMemberAndBookAsync(expiryDate: DateTime.UtcNow.AddDays(-5));

        var request = new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        };

        var result = await _service.CreateReservationAsync(request);
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.Expired");
    }
}
