using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Members;

public class MemberPortalSecurityTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FakeCirculationService _circulationService = new();
    private readonly FakeReservationService _reservationService = new();
    private readonly FakeFinanceService _financeService = new();
    private readonly FakeNotificationService _notificationService = new();
    private readonly FakeAuthService _authService = new();

    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _memberAUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _memberAMemberId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private readonly Guid _memberBUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private readonly Guid _memberBMemberId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public MemberPortalSecurityTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_MemberPortalSecurity_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Security Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = _memberAUserId,
            Username = "member_a",
            Email = "member.a@test.org"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);

        SeedTwoMembers();
    }

    private void SeedTwoMembers()
    {
        var mt = new MembershipType(Guid.NewGuid(), _tenantId)
        {
            Name = "Standard",
            Code = "STD",
            DurationMonths = 12,
            MaxSimultaneousLoans = 5,
            LoanPeriodDays = 14,
            MaxRenewalCount = 2,
            GracePeriodDays = 3,
            DailyFineAmount = 0.50m,
            IsActive = true
        };
        _dbContext.MembershipTypes.Add(mt);

        // Member A (The authenticated caller)
        var userA = new User(_memberAUserId)
        {
            TenantId = _tenantId,
            Username = "member_a",
            Email = "member.a@test.org",
            FirstName = "Alice",
            LastName = "Alpha"
        };
        var memberA = new Member(_memberAMemberId, _tenantId)
        {
            UserId = _memberAUserId,
            MembershipTypeId = mt.Id,
            MembershipNumber = "MEM-ALPHA-01",
            FirstName = "Alice",
            LastName = "Alpha",
            Email = "member.a@test.org",
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-1),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(11)
        };

        // Member B (Another patron in the same tenant)
        var userB = new User(_memberBUserId)
        {
            TenantId = _tenantId,
            Username = "member_b",
            Email = "member.b@test.org",
            FirstName = "Bob",
            LastName = "Beta"
        };
        var memberB = new Member(_memberBMemberId, _tenantId)
        {
            UserId = _memberBUserId,
            MembershipTypeId = mt.Id,
            MembershipNumber = "MEM-BETA-02",
            FirstName = "Bob",
            LastName = "Beta",
            Email = "member.b@test.org",
            Status = "Active",
            MembershipStartDate = DateTime.UtcNow.AddMonths(-2),
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(10)
        };

        _dbContext.Users.AddRange(userA, userB);
        _dbContext.Members.AddRange(memberA, memberB);
        _dbContext.SaveChanges();
    }

    private MemberPortalService CreateService()
    {
        return new MemberPortalService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _circulationService,
            _reservationService,
            _financeService,
            _notificationService,
            _authService,
            NullLogger<MemberPortalService>.Instance);
    }

    [Fact]
    public async Task UnauthenticatedUser_ReturnsUnauthorizedError()
    {
        _currentUser.UserId = null;
        var service = CreateService();

        var result = await service.GetDashboardAsync();

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("MemberPortal.Unauthorized");
    }

    [Fact]
    public async Task UserWithoutMemberRecord_ReturnsNotFoundError()
    {
        _currentUser.UserId = Guid.NewGuid(); // Unregistered user
        _currentUser.Email = "unregistered@nowhere.org"; // Ensure email doesn't match Member A
        var service = CreateService();

        var result = await service.GetProfileAsync();

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("MemberPortal.NotLinked");
    }

    [Fact]
    public async Task MemberA_CannotRenew_MemberB_Loan_ReturnsForbidden()
    {
        var service = CreateService();
        var loanBId = Guid.NewGuid();

        // Seed loan belonging to Member B in DB
        var loanB = new Loan(loanBId, _tenantId)
        {
            MemberId = _memberBMemberId, // Belongs to Member B!
            BookCopyId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            DueDateUtc = DateTime.UtcNow.AddDays(7),
            Status = "Active"
        };
        _dbContext.Loans.Add(loanB);
        await _dbContext.SaveChangesAsync();

        // Member A attempts to renew Member B's loan
        var result = await service.RequestLoanRenewalAsync(loanBId);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Loan.AccessDenied");
        _circulationService.LastRenewLoanRequest.Should().BeNull();
    }

    [Fact]
    public async Task MemberA_CannotCancel_MemberB_Reservation_ReturnsForbidden()
    {
        var service = CreateService();
        var resBId = Guid.NewGuid();

        // Seed reservation belonging to Member B in DB
        var resB = new Reservation(resBId, _tenantId)
        {
            MemberId = _memberBMemberId, // Belongs to Member B!
            BookId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            Status = "Queued"
        };
        _dbContext.Reservations.Add(resB);
        await _dbContext.SaveChangesAsync();

        // Member A attempts to cancel Member B's reservation
        var result = await service.CancelReservationAsync(resBId, new CancelMyReservationRequest { Reason = "Malicious cancellation" });

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Reservation.AccessDenied");
        _reservationService.LastCancelledId.Should().BeNull();
    }

    [Fact]
    public async Task MemberA_CannotAccess_MemberB_Receipt_ReturnsForbidden()
    {
        var service = CreateService();
        var paymentBId = Guid.NewGuid();

        // Seed payment belonging to Member B in DB
        var paymentB = new Payment(paymentBId, _tenantId)
        {
            MemberId = _memberBMemberId, // Belongs to Member B!
            Amount = 50.00m,
            PaymentMethod = "CreditCard",
            ReceiptNumber = "RCP-BETA-0099"
        };
        _dbContext.Payments.Add(paymentB);
        await _dbContext.SaveChangesAsync();

        // Member A attempts to view Member B's receipt
        var result = await service.GetReceiptAsync(paymentBId);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Payment.AccessDenied");
    }

    [Fact]
    public async Task CrossTenantAccess_IsStrictlyIsolated()
    {
        // Setup Tenant Beta context & DbContext
        var tenantBetaId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var tenantContextBeta = new TenantContext();
        tenantContextBeta.SetTenant(tenantBetaId, "BETA", "Beta University");

        var optionsBeta = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Beta_{Guid.NewGuid()}")
            .Options;
        using var dbContextBeta = new LmsDbContext(optionsBeta, tenantContextBeta);

        // Authenticated user belongs to Tenant Alpha, but service operates in Tenant Beta
        var serviceInBeta = new MemberPortalService(
            dbContextBeta,
            tenantContextBeta,
            _currentUser, // Alice from Tenant Alpha
            _circulationService,
            _reservationService,
            _financeService,
            _notificationService,
            _authService,
            NullLogger<MemberPortalService>.Instance);

        var result = await serviceInBeta.GetDashboardAsync();

        // In Tenant Beta context, Alice's member record does not exist
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("MemberPortal.NotLinked");
    }
}
