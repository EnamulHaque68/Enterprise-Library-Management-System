using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Members;

public class MembershipLifecycleTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly MembershipLifecycleService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _membershipTypeId = Guid.Parse("55555555-5555-5555-5555-555555555555");

    public MembershipLifecycleTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Lifecycle_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        _service = new MembershipLifecycleService(_dbContext, _tenantContext, _currentUser, NullLogger<MembershipLifecycleService>.Instance);

        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Annual Standard",
            Code = "ANNUAL_STD",
            DurationMonths = 12,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task RenewMembershipAsync_WhenActive_ExtendsFromCurrentExpiry()
    {
        var currentExpiry = DateTime.UtcNow.AddMonths(3);
        var member = new Member(_tenantId)
        {
            FirstName = "Niklaus",
            LastName = "Wirth",
            Email = "wirth@ethz.ch",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-NW-01",
            Status = "Active",
            MembershipExpiryDate = currentExpiry
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.RenewMembershipAsync(member.Id, new RenewMembershipRequest
        {
            ExtensionMonths = 12,
            FeePaid = 25.00m,
            PaymentReference = "PAY-NW-01"
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.NewExpiryDate.Should().BeCloseTo(currentExpiry.AddMonths(12), precision: TimeSpan.FromSeconds(5));
        result.Value.FeePaid.Should().Be(25.00m);

        var renewals = await _service.GetRenewalHistoryAsync(member.Id);
        renewals.Value.Should().HaveCount(1);
        renewals.Value[0].PaymentReference.Should().Be("PAY-NW-01");
    }

    [Fact]
    public async Task RenewMembershipAsync_WhenExpired_ExtendsFromTodayAndReactivates()
    {
        var pastExpiry = DateTime.UtcNow.AddMonths(-2);
        var member = new Member(_tenantId)
        {
            FirstName = "Dennis",
            LastName = "Ritchie",
            Email = "dmr@bell.labs",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-DMR-01",
            Status = "Expired",
            MembershipExpiryDate = pastExpiry
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.RenewMembershipAsync(member.Id, new RenewMembershipRequest
        {
            ExtensionMonths = 12,
            FeePaid = 30.00m
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.NewExpiryDate.Should().BeCloseTo(DateTime.UtcNow.AddMonths(12), precision: TimeSpan.FromSeconds(5));

        var updatedMember = await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == member.Id);
        updatedMember!.Status.Should().Be("Active");
    }

    [Fact]
    public async Task RenewMembershipAsync_WhenBlacklisted_ReturnsValidationError()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Ken",
            LastName = "Thompson",
            Email = "ken@bell.labs",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-KEN-01",
            Status = "Blacklisted",
            MembershipExpiryDate = DateTime.UtcNow.AddYears(1)
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.RenewMembershipAsync(member.Id, new RenewMembershipRequest());

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.Blacklisted");
    }

    [Fact]
    public async Task ProcessExpiredMembershipsAsync_WhenActiveAndPastExpiry_TransitionsToExpired()
    {
        var m1 = new Member(_tenantId)
        {
            FirstName = "Bjarne",
            LastName = "Stroustrup",
            Email = "bjarne@stroustrup.com",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-BS-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddDays(-2) // Expired
        };
        var m2 = new Member(_tenantId)
        {
            FirstName = "Anders",
            LastName = "Hejlsberg",
            Email = "anders@microsoft.com",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-AH-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(5) // Still valid
        };
        await _dbContext.Members.AddRangeAsync(m1, m2);
        await _dbContext.SaveChangesAsync();

        var countResult = await _service.ProcessExpiredMembershipsAsync();

        countResult.IsSuccess.Should().BeTrue();
        countResult.Value.Should().Be(1);

        var expired = await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == m1.Id);
        expired!.Status.Should().Be("Expired");

        var stillActive = await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == m2.Id);
        stillActive!.Status.Should().Be("Active");
    }
}
