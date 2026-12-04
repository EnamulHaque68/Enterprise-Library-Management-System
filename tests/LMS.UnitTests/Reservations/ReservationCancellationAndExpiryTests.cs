using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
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

public class ReservationCancellationAndExpiryTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ReservationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public ReservationCancellationAndExpiryTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Res_Cancel_{Guid.NewGuid()}")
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
            MaxFineThreshold = 25.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    private async Task<(Member member, Book book, BookCopy copy)> SeedFixturesAsync(string copyStatus = "Available")
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Claude",
            LastName = "Shannon",
            Email = "claude@bell-labs.com",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "A Mathematical Theory of Communication",
            ISBN13 = "9780252725487"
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

        return (member, book, copy);
    }

    [Fact]
    public async Task CancelReservationAsync_WhenQueued_CancelsAndReordersSubsequentQueuePositions()
    {
        var (member1, book, _) = await SeedFixturesAsync();
        var (member2, _, _) = await SeedFixturesAsync();
        var (member3, _, _) = await SeedFixturesAsync();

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

        var res3 = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member3.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        // Cancel member1 (position 1)
        var cancelResult = await _service.CancelReservationAsync(res1.Value.Id, new CancelReservationRequest
        {
            Reason = "User requested cancellation"
        });

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be("Cancelled");

        // Verify remaining queue positions are shifted down: res2 is now 1, res3 is now 2
        var updatedRes2 = await _dbContext.Reservations.FindAsync(res2.Value.Id);
        var updatedRes3 = await _dbContext.Reservations.FindAsync(res3.Value.Id);

        updatedRes2!.QueuePosition.Should().Be(1);
        updatedRes3!.QueuePosition.Should().Be(2);
    }

    [Fact]
    public async Task CancelReservationAsync_WhenHeld_ReleasesCopyAndReallocatesToNextInQueue()
    {
        var (member1, book, copy) = await SeedFixturesAsync("Available");
        var (member2, _, _) = await SeedFixturesAsync();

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

        // Allocate copy to res1
        await _service.AllocateCopyAsync(res1.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        // Cancel res1
        var cancelResult = await _service.CancelReservationAsync(res1.Value.Id, new CancelReservationRequest
        {
            Reason = "Changed mind"
        });

        cancelResult.IsSuccess.Should().BeTrue();

        // res2 should automatically receive allocation and become ReadyForPickup
        var updatedRes2 = await _dbContext.Reservations.FindAsync(res2.Value.Id);
        updatedRes2!.Status.Should().Be("ReadyForPickup");

        var newHold = await _dbContext.ReservationHolds.FirstOrDefaultAsync(h => h.ReservationId == res2.Value.Id);
        newHold.Should().NotBeNull();
        newHold!.BookCopyId.Should().Be(copy.Id);
        newHold.Status.Should().Be("Active");
    }

    [Fact]
    public async Task CancelReservationAsync_WhenAlreadyFulfilled_ReturnsValidationFailure()
    {
        var (member, book, copy) = await SeedFixturesAsync("Available");

        var res = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        await _service.AllocateCopyAsync(res.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        await _service.FulfillReservationAsync(res.Value.Id, new FulfillReservationRequest());

        // Try to cancel fulfilled reservation
        var cancelResult = await _service.CancelReservationAsync(res.Value.Id, new CancelReservationRequest
        {
            Reason = "Too late"
        });

        cancelResult.IsFailure.Should().BeTrue();
        cancelResult.Error.Code.Should().Be("Reservation.AlreadyFulfilled");
    }

    [Fact]
    public async Task ProcessExpiredHoldsAsync_WhenHoldsExpired_ExpiresReservationAndReallocatesOrReleasesCopy()
    {
        var (member1, book, copy) = await SeedFixturesAsync("Available");
        var (member2, _, _) = await SeedFixturesAsync();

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

        await _service.AllocateCopyAsync(res1.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        // Backdate hold expiration
        var hold = await _dbContext.ReservationHolds.FirstAsync(h => h.ReservationId == res1.Value.Id);
        hold.HoldExpiresAtUtc = DateTime.UtcNow.AddMinutes(-10);
        await _dbContext.SaveChangesAsync();

        // Process expired holds
        var processedResult = await _service.ProcessExpiredHoldsAsync();

        processedResult.IsSuccess.Should().BeTrue();
        processedResult.Value.Should().Be(1);

        var expiredRes1 = await _dbContext.Reservations.FindAsync(res1.Value.Id);
        expiredRes1!.Status.Should().Be("Expired");

        // res2 should now be allocated the copy
        var updatedRes2 = await _dbContext.Reservations.FindAsync(res2.Value.Id);
        updatedRes2!.Status.Should().Be("ReadyForPickup");
    }

    [Fact]
    public async Task GetQueueSummaryAsync_ReturnsAccurateActiveAndFulfilledCounts()
    {
        var (member1, book, copy) = await SeedFixturesAsync("Available");
        var (member2, _, _) = await SeedFixturesAsync();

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

        await _service.AllocateCopyAsync(res1.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        var summaryResult = await _service.GetQueueByBookIdAsync(book.Id);

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.BookTitle.Should().Be(book.Title);
        summaryResult.Value.TotalWaitingInQueue.Should().Be(1); // res2 is Queued
        summaryResult.Value.TotalAllocated.Should().Be(1); // res1 is Allocated/ReadyForPickup
    }
}
