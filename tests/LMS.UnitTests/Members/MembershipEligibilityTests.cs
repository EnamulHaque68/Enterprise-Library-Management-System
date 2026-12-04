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

public class MembershipEligibilityTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly MemberIdGenerator _idGenerator;
    private readonly MemberService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _membershipTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public MembershipEligibilityTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Eligibility_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "librarian" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        _idGenerator = new MemberIdGenerator(_dbContext, _tenantContext, NullLogger<MemberIdGenerator>.Instance);
        _service = new MemberService(_dbContext, _tenantContext, _currentUser, _idGenerator, NullLogger<MemberService>.Instance);

        _dbContext.MembershipTypes.Add(new MembershipType(_membershipTypeId, _tenantId)
        {
            Name = "Student Tier",
            Code = "STUDENT",
            DurationMonths = 12,
            MaxSimultaneousLoans = 5,
            MaxFineThreshold = 20.00m,
            IsActive = true
        });
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenActiveAndNoFines_IsEligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Katherine",
            LastName = "Johnson",
            Email = "kjohnson@nasa.gov",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-KJ-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6),
            TotalActiveLoans = 1,
            OverdueLoansCount = 0,
            OutstandingFineBalance = 0.00m
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeTrue();
        result.Value.IneligibilityReasons.Should().BeEmpty();
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenExpired_IsIneligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Margaret",
            LastName = "Hamilton",
            Email = "mhamilton@mit.edu",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-MH-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddDays(-10), // Expired
            TotalActiveLoans = 0,
            OverdueLoansCount = 0,
            OutstandingFineBalance = 0.00m
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeFalse();
        result.Value.IneligibilityReasons.Should().Contain(r => r.Contains("expired"));
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenSuspended_IsIneligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Dorothy",
            LastName = "Vaughan",
            Email = "dvaughan@nasa.gov",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-DV-01",
            Status = "Suspended",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6)
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeFalse();
        result.Value.IneligibilityReasons.Should().Contain(r => r.Contains("Suspended"));
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenFinesExceedThreshold_IsIneligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Mary",
            LastName = "Jackson",
            Email = "mjackson@nasa.gov",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-MJ-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6),
            OutstandingFineBalance = 25.50m // Exceeds threshold of 20.00m
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeFalse();
        result.Value.IneligibilityReasons.Should().Contain(r => r.Contains("exceeds permitted threshold"));
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenMaxLoansReached_IsIneligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Radia",
            LastName = "Perlman",
            Email = "radia@spanningtree.org",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-RP-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6),
            TotalActiveLoans = 5 // Max limit is 5
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeFalse();
        result.Value.IneligibilityReasons.Should().Contain(r => r.Contains("maximum simultaneous loan limit"));
    }

    [Fact]
    public async Task ValidateEligibilityAsync_WhenOverdueLoansExist_IsIneligible()
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Barbara",
            LastName = "Liskov",
            Email = "liskov@mit.edu",
            MembershipTypeId = _membershipTypeId,
            MembershipNumber = "MEM-BL-01",
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(6),
            TotalActiveLoans = 2,
            OverdueLoansCount = 1
        };
        await _dbContext.Members.AddAsync(member);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ValidateEligibilityAsync(member.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsEligible.Should().BeFalse();
        result.Value.IneligibilityReasons.Should().Contain(r => r.Contains("overdue loan"));
    }
}
