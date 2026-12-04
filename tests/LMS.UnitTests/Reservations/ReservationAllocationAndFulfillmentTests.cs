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

public class ReservationAllocationAndFulfillmentTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly ReservationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _branchId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public ReservationAllocationAndFulfillmentTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Res_Alloc_{Guid.NewGuid()}")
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
            FirstName = "Margaret",
            LastName = "Hamilton",
            Email = "margaret@mit.edu",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };
        await _dbContext.Members.AddAsync(member);

        var book = new Book(_tenantId)
        {
            Title = "Apollo Guidance Computer Architecture",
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

        return (member, book, copy);
    }

    [Fact]
    public async Task AllocateCopyAsync_WhenAvailable_SetsCopyReservedAndCreatesHold()
    {
        var (member, book, copy) = await SeedFixturesAsync("Available");

        var createRes = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        var allocRequest = new AllocateReservationRequest
        {
            BookCopyId = copy.Id,
            HoldDurationDays = 3
        };

        var allocResult = await _service.AllocateCopyAsync(createRes.Value.Id, allocRequest);

        allocResult.IsSuccess.Should().BeTrue();
        allocResult.Value.Status.Should().Be("ReadyForPickup");
        allocResult.Value.PickupDeadlineUtc.Should().NotBeNull();
        allocResult.Value.PickupDeadlineUtc.Should().BeAfter(DateTime.UtcNow.AddDays(2));

        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Reserved");

        var hold = await _dbContext.ReservationHolds.FirstOrDefaultAsync(h => h.ReservationId == createRes.Value.Id);
        hold.Should().NotBeNull();
        hold!.Status.Should().Be("Active");
        hold.BookCopyId.Should().Be(copy.Id);
    }

    [Fact]
    public async Task AllocateCopyAsync_WhenCopyNotAvailable_ReturnsConflict()
    {
        var (member, book, copy) = await SeedFixturesAsync("Issued");

        var createRes = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        var allocRequest = new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        };

        var allocResult = await _service.AllocateCopyAsync(createRes.Value.Id, allocRequest);

        allocResult.IsFailure.Should().BeTrue();
        allocResult.Error.Code.Should().Be("BookCopy.NotAvailable");
    }

    [Fact]
    public async Task AllocateCopyAsync_WhenCopyBelongsToDifferentBook_ReturnsValidationFailure()
    {
        var (member, book, _) = await SeedFixturesAsync();

        // Create another book and copy
        var otherBook = new Book(_tenantId) { Title = "Other Book", ISBN13 = "9781111111111" };
        await _dbContext.Books.AddAsync(otherBook);
        var otherCopy = new BookCopy(_tenantId)
        {
            BookId = otherBook.Id,
            BranchId = _branchId,
            Barcode = "BAR-OTHER",
            AccessionNumber = "ACC-OTHER",
            Status = "Available",
            IsActive = true
        };
        await _dbContext.BookCopies.AddAsync(otherCopy);
        await _dbContext.SaveChangesAsync();

        var createRes = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        var allocRequest = new AllocateReservationRequest
        {
            BookCopyId = otherCopy.Id
        };

        var allocResult = await _service.AllocateCopyAsync(createRes.Value.Id, allocRequest);

        allocResult.IsFailure.Should().BeTrue();
        allocResult.Error.Code.Should().Be("BookCopy.Mismatch");
    }

    [Fact]
    public async Task FulfillReservationAsync_WhenReadyForPickup_CreatesLoanAndMarksFulfilled()
    {
        var (member, book, copy) = await SeedFixturesAsync("Available");

        var createRes = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        await _service.AllocateCopyAsync(createRes.Value.Id, new AllocateReservationRequest
        {
            BookCopyId = copy.Id
        });

        var fulfillRequest = new FulfillReservationRequest
        {
            Notes = "Picked up at circulation desk"
        };

        var fulfillResult = await _service.FulfillReservationAsync(createRes.Value.Id, fulfillRequest);

        fulfillResult.IsSuccess.Should().BeTrue();
        fulfillResult.Value.Status.Should().Be("Active");
        fulfillResult.Value.MemberName.Should().Be("Margaret Hamilton");

        // Verify reservation status is Fulfilled
        var reservation = await _dbContext.Reservations.FindAsync(createRes.Value.Id);
        reservation!.Status.Should().Be("Fulfilled");
        reservation.FulfilledAtUtc.Should().NotBeNull();

        // Verify copy status is now Issued
        var updatedCopy = await _dbContext.BookCopies.FindAsync(copy.Id);
        updatedCopy!.Status.Should().Be("Issued");

        // Verify hold is Collected
        var hold = await _dbContext.ReservationHolds.FirstOrDefaultAsync(h => h.ReservationId == createRes.Value.Id);
        hold!.Status.Should().Be("Collected");

        // Verify active Loan created
        var loan = await _dbContext.Loans.FirstOrDefaultAsync(l => l.BookCopyId == copy.Id && l.Status == "Active");
        loan.Should().NotBeNull();
        loan!.MemberId.Should().Be(member.Id);
        loan.DueDateUtc.Should().BeAfter(DateTime.UtcNow.AddDays(10));

        // Verify member loan counter incremented
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.TotalActiveLoans.Should().Be(1);
    }

    [Fact]
    public async Task FulfillReservationAsync_WhenMemberNotReadyOrNoHold_ReturnsValidationFailure()
    {
        var (member, book, _) = await SeedFixturesAsync();

        var createRes = await _service.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = member.Id,
            BookId = book.Id,
            BranchId = _branchId
        });

        // Still Queued, not ReadyForPickup
        var fulfillResult = await _service.FulfillReservationAsync(createRes.Value.Id, new FulfillReservationRequest());

        fulfillResult.IsFailure.Should().BeTrue();
        fulfillResult.Error.Code.Should().Be("Reservation.NotReadyForPickup");
    }

    [Fact]
    public async Task AutoAllocateAvailableCopyAsync_WhenQueueExists_AllocatesNextInQueue()
    {
        var (member1, book, copy) = await SeedFixturesAsync("Available");
        var member2 = new Member(_tenantId)
        {
            FirstName = "Katherine",
            LastName = "Johnson",
            Email = "katherine@nasa.gov",
            MembershipNumber = "MEM-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            MembershipTypeId = _membershipTypeId,
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };
        await _dbContext.Members.AddAsync(member2);
        await _dbContext.SaveChangesAsync();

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

        var autoAllocResult = await _service.AutoAllocateAvailableCopyAsync(copy.Id);

        autoAllocResult.IsSuccess.Should().BeTrue();
        autoAllocResult.Value.Should().NotBeNull();
        autoAllocResult.Value!.Id.Should().Be(res1.Value.Id);
        autoAllocResult.Value.Status.Should().Be("ReadyForPickup");

        var updatedRes2 = await _dbContext.Reservations.FindAsync(res2.Value.Id);
        updatedRes2!.Status.Should().Be("Queued");
    }
}
