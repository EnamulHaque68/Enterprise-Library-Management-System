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

public class ReservationMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly MockCurrentUser _currentUser;
    private readonly ReservationService _serviceA;
    private readonly ReservationService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public ReservationMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_Res_TenantSec_{Guid.NewGuid()}";
        var optionsA = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var optionsB = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        _tenantContextA = new TenantContext();
        _tenantContextA.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _tenantContextB = new TenantContext();
        _tenantContextB.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian_security" };

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        _serviceA = new ReservationService(_dbContextTenantA, _tenantContextA, _currentUser, NullLogger<ReservationService>.Instance);
        _serviceB = new ReservationService(_dbContextTenantB, _tenantContextB, _currentUser, NullLogger<ReservationService>.Instance);
    }

    private static async Task<(Branch branch, Member member, Book book, BookCopy copy)> SeedTenantFixturesAsync(
        LmsDbContext dbContext,
        Guid tenantId,
        string prefix)
    {
        var branch = new Branch(tenantId) { Name = $"Branch {prefix}", Code = $"BR-{prefix}" };
        var mt = new MembershipType(tenantId) { Name = $"Tier {prefix}", Code = $"TIER-{prefix}", IsActive = true };
        var book = new Book(tenantId) { Title = $"Title {prefix}", ISBN13 = $"97800000000{prefix}" };
        await dbContext.Branches.AddAsync(branch);
        await dbContext.MembershipTypes.AddAsync(mt);
        await dbContext.Books.AddAsync(book);

        var member = new Member(tenantId)
        {
            FirstName = $"First{prefix}",
            LastName = $"Last{prefix}",
            Email = $"user{prefix}@example.com",
            MembershipNumber = $"MEM-{prefix}-01",
            MembershipTypeId = mt.Id,
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6)
        };
        await dbContext.Members.AddAsync(member);

        var copy = new BookCopy(tenantId)
        {
            BookId = book.Id,
            BranchId = branch.Id,
            Barcode = $"BAR-{prefix}-01",
            AccessionNumber = $"ACC-{prefix}-01",
            Status = "Available",
            Condition = "Good",
            IsActive = true
        };
        await dbContext.BookCopies.AddAsync(copy);
        await dbContext.SaveChangesAsync();

        return (branch, member, book, copy);
    }

    [Fact]
    public async Task CreateReservationAsync_WithoutTenantContext_ReturnsValidationFailure()
    {
        _tenantContextA.Clear();

        var request = new CreateReservationRequest
        {
            MemberId = Guid.NewGuid(),
            BookId = Guid.NewGuid()
        };

        var result = await _serviceA.CreateReservationAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tenant.Required");
    }

    [Fact]
    public async Task CreateReservationAsync_CrossTenantBookOrMember_ReturnsNotFoundDueToIsolation()
    {
        // Seed Tenant B fixtures
        var (branchB, memberB, bookB, _) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        // Service A (Tenant A) attempts to reserve Tenant B's book for Tenant B's member
        var request = new CreateReservationRequest
        {
            MemberId = memberB.Id,
            BookId = bookB.Id,
            BranchId = branchB.Id
        };

        var result = await _serviceA.CreateReservationAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.NotFound");
    }

    [Fact]
    public async Task CancelReservationAsync_CrossTenant_ReturnsNotFound()
    {
        // Seed Tenant B fixtures and reservation
        var (branchB, memberB, bookB, _) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        var createRes = await _serviceB.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = memberB.Id,
            BookId = bookB.Id,
            BranchId = branchB.Id
        });

        createRes.IsSuccess.Should().BeTrue();

        // Tenant A tries to cancel Tenant B's reservation
        var cancelResult = await _serviceA.CancelReservationAsync(createRes.Value.Id, new CancelReservationRequest
        {
            Reason = "Malicious cross-tenant cancellation"
        });

        cancelResult.IsFailure.Should().BeTrue();
        cancelResult.Error.Code.Should().Be("Reservation.NotFound");
    }

    [Fact]
    public async Task GetPagedReservationsAsync_OnlyReturnsCurrentTenantReservations()
    {
        var (branchA, memberA, bookA, _) = await SeedTenantFixturesAsync(_dbContextTenantA, _tenantA, "A");
        var (branchB, memberB, bookB, _) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        await _serviceA.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = memberA.Id,
            BookId = bookA.Id,
            BranchId = branchA.Id
        });

        await _serviceB.CreateReservationAsync(new CreateReservationRequest
        {
            MemberId = memberB.Id,
            BookId = bookB.Id,
            BranchId = branchB.Id
        });

        var resultA = await _serviceA.GetPagedReservationsAsync(new ReservationFilterRequest());
        var resultB = await _serviceB.GetPagedReservationsAsync(new ReservationFilterRequest());

        resultA.IsSuccess.Should().BeTrue();
        resultA.Value.TotalCount.Should().Be(1);
        resultA.Value.Items.First().MemberName.Should().Contain("FirstA");

        resultB.IsSuccess.Should().BeTrue();
        resultB.Value.TotalCount.Should().Be(1);
        resultB.Value.Items.First().MemberName.Should().Contain("FirstB");
    }
}
