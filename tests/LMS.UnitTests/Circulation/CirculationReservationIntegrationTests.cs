using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Reservations;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Circulation;

public class CirculationReservationIntegrationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly CirculationService _circulationService;
    private readonly ReservationService _reservationService;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public CirculationReservationIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Circ_Res_Integration_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "circulation_librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        _circulationService = new CirculationService(_dbContext, _tenantContext, _currentUser, NullLogger<CirculationService>.Instance);
        _reservationService = new ReservationService(_dbContext, _tenantContext, _currentUser, NullLogger<ReservationService>.Instance);

        // Seed Branch & MembershipType
        _dbContext.Branches.Add(new Branch(_branchId, _tenantId) { Name = "Main Branch", Code = "MB-01" });
        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            MaxSimultaneousLoans = 5,
            LoanPeriodDays = 14,
            MaxRenewalCount = 2,
            MaxFineThreshold = 25.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member1, Member member2, Book book, BookCopy copy)> SeedTwoMembersAndBookCopyAsync()
    {
        var member1 = new Member(_tenantId)
        {
            FirstName = "Alice",
            LastName = "Albertson",
            Email = "alice@example.com",
            MembershipNumber = "MEM-ALICE-01",
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };
        var member2 = new Member(_tenantId)
        {
            FirstName = "Bob",
            LastName = "Barker",
            Email = "bob@example.com",
            MembershipNumber = "MEM-BOB-02",
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };
        await _dbContext.Members.AddRangeAsync(member1, member2);

        var book = new Book(_tenantId)
        {
            Title = "Designing Data-Intensive Applications",
            ISBN13 = "9781449373320"
        };
        await _dbContext.Books.AddAsync(book);

        var copy = new BookCopy(_tenantId)
        {
            BookId = book.Id,
            BranchId = _branchId,
            Barcode = "BAR-DDIA-01",
            AccessionNumber = "ACC-DDIA-01",
            Status = "Available",
            Condition = "Good",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(copy);
        await _dbContext.SaveChangesAsync();

        return (member1, member2, book, copy);
    }

    [Fact]
    public async Task ReturnBookAsync_WhenReservationWaiting_AutoAllocatesAndSetsCopyReserved()
    {
        var (member1, member2, book, copy) = await SeedTwoMembersAndBookCopyAsync();

        // 1. Issue book to Alice (member1)
        var issueResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member1.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });
        issueResult.IsSuccess.Should().BeTrue();

        // 2. Bob (member2) reserves the title while it's checked out
        var resResult = await _reservationService.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member2.Id,
            BookId = book.Id,
            BranchId = _branchId
        });
        resResult.IsSuccess.Should().BeTrue();

        // 3. Alice returns the book
        var returnResult = await _circulationService.ReturnBookAsync(new ReturnBookRequest
        {
            LoanId = issueResult.Value.Id,
            ConditionOnReturn = "Good"
        });
        returnResult.IsSuccess.Should().BeTrue();

        // 4. Verify copy status is "Reserved" (not Available)
        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Reserved");

        // 5. Verify Bob's reservation is now ReadyForPickup with a Hold
        var updatedBobRes = await _dbContext.Reservations.FindAsync(resResult.Value.Id);
        updatedBobRes!.Status.Should().Be("ReadyForPickup");
        updatedBobRes.PickupDeadlineUtc.Should().NotBeNull();

        var hold = await _dbContext.ReservationHolds.FirstOrDefaultAsync(h => h.ReservationId == resResult.Value.Id);
        hold.Should().NotBeNull();
        hold!.BookCopyId.Should().Be(copy.Id);
        hold.Status.Should().Be("Active");
    }

    [Fact]
    public async Task RenewLoanAsync_WhenReservationWaitingForAnotherMember_RejectsWithConflict()
    {
        var (member1, member2, book, copy) = await SeedTwoMembersAndBookCopyAsync();

        // 1. Issue book to Alice
        var issueResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member1.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });
        issueResult.IsSuccess.Should().BeTrue();

        // 2. Bob places reservation on the book
        var resResult = await _reservationService.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member2.Id,
            BookId = book.Id,
            BranchId = _branchId
        });
        resResult.IsSuccess.Should().BeTrue();

        // 3. Alice attempts to renew loan - must be blocked by BR-08
        var renewResult = await _circulationService.RenewLoanAsync(new RenewLoanRequest
        {
            LoanId = issueResult.Value.Id
        });

        renewResult.IsFailure.Should().BeTrue();
        renewResult.Error.Code.Should().Be("Loan.ReservedByAnother");
    }

    [Fact]
    public async Task IssueBookAsync_WhenCopyIsReservedForAnotherMember_RejectsWithConflict()
    {
        var (member1, member2, book, copy) = await SeedTwoMembersAndBookCopyAsync();

        // Alice reserves book and it is allocated to her
        var resResult = await _reservationService.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member1.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        await _reservationService.AllocateCopyAsync(resResult.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        // Librarian mistakenly tries to issue the reserved copy to Bob directly
        var issueBobResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member2.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });

        issueBobResult.IsFailure.Should().BeTrue();
        issueBobResult.Error.Code.Should().Be("BookCopy.HeldForAnother");
    }

    [Fact]
    public async Task IssueBookAsync_WhenCopyIsReservedForThisMember_AllowsIssue()
    {
        var (member1, _, book, copy) = await SeedTwoMembersAndBookCopyAsync();

        // Alice reserves book and copy is allocated
        var resResult = await _reservationService.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member1.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        await _reservationService.AllocateCopyAsync(resResult.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        // Alice issues this reserved copy directly at circulation desk
        var issueAliceResult = await _circulationService.IssueBookAsync(new IssueBookRequest
        {
            MemberId = member1.Id,
            BookCopyId = copy.Id,
            BranchId = _branchId
        });

        issueAliceResult.IsSuccess.Should().BeTrue();
        issueAliceResult.Value.Status.Should().Be("Active");
    }
}
