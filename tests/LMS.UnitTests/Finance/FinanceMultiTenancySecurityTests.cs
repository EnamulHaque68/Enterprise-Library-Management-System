using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Finance;

public class FinanceMultiTenancySecurityTests
{
    private readonly LmsDbContext _dbContextTenantA;
    private readonly LmsDbContext _dbContextTenantB;
    private readonly TenantContext _tenantContextA;
    private readonly TenantContext _tenantContextB;
    private readonly MockCurrentUser _currentUser;
    private readonly FinanceService _serviceA;
    private readonly FinanceService _serviceB;
    private readonly Guid _tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public FinanceMultiTenancySecurityTests()
    {
        var dbName = $"LmsTestDb_Finance_TenantSec_{Guid.NewGuid()}";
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

        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "finance_security" };

        _dbContextTenantA = new LmsDbContext(optionsA, _tenantContextA);
        _dbContextTenantB = new LmsDbContext(optionsB, _tenantContextB);

        _serviceA = new FinanceService(_dbContextTenantA, _tenantContextA, _currentUser, NullLogger<FinanceService>.Instance);
        _serviceB = new FinanceService(_dbContextTenantB, _tenantContextB, _currentUser, NullLogger<FinanceService>.Instance);
    }

    private static async Task<(Member member, FineCharge fine)> SeedTenantFixturesAsync(LmsDbContext dbContext, Guid tenantId, string prefix)
    {
        var member = new Member(tenantId)
        {
            FirstName = $"First{prefix}",
            LastName = $"Last{prefix}",
            Email = $"user{prefix}@example.com",
            MembershipNumber = $"MEM-{prefix}-01",
            Status = "Active",
            OutstandingFineBalance = 25.00m
        };
        await dbContext.Members.AddAsync(member);

        var fine = new FineCharge(Guid.NewGuid(), tenantId)
        {
            MemberId = member.Id,
            Amount = 25.00m,
            Reason = "Damage",
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow
        };
        await dbContext.FineCharges.AddAsync(fine);
        await dbContext.SaveChangesAsync();

        return (member, fine);
    }

    [Fact]
    public async Task AssessFineAsync_WithoutTenantContext_ReturnsValidationFailure()
    {
        _tenantContextA.Clear();

        var request = new AssessFineRequest
        {
            MemberId = Guid.NewGuid(),
            Amount = 10.00m,
            Reason = "Overdue"
        };

        var result = await _serviceA.AssessFineAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tenant.Required");
    }

    [Fact]
    public async Task AssessFineAsync_CrossTenantMember_ReturnsNotFoundDueToIsolation()
    {
        var (memberB, _) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        // Service A (Tenant A) tries to assess fine for Tenant B's member
        var request = new AssessFineRequest
        {
            MemberId = memberB.Id,
            Amount = 15.00m,
            Reason = "Overdue"
        };

        var result = await _serviceA.AssessFineAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Member.NotFound");
    }

    [Fact]
    public async Task WaiveFineAsync_CrossTenant_ReturnsNotFound()
    {
        var (_, fineB) = await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        // Service A (Tenant A) tries to waive Tenant B's fine
        var result = await _serviceA.WaiveFineAsync(fineB.Id, new WaiveFineRequest
        {
            Reason = "Unauthorized cross tenant waiver"
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Fine.NotFound");
    }

    [Fact]
    public async Task GetPagedFinesAsync_OnlyReturnsCurrentTenantFines()
    {
        await SeedTenantFixturesAsync(_dbContextTenantA, _tenantA, "A");
        await SeedTenantFixturesAsync(_dbContextTenantB, _tenantB, "B");

        var resultA = await _serviceA.GetPagedFinesAsync(new FineFilterRequest { PageNumber = 1, PageSize = 10 });
        var resultB = await _serviceB.GetPagedFinesAsync(new FineFilterRequest { PageNumber = 1, PageSize = 10 });

        resultA.IsSuccess.Should().BeTrue();
        resultA.Value.TotalCount.Should().Be(1);
        resultA.Value.Items.First().MemberName.Should().Contain("FirstA");

        resultB.IsSuccess.Should().BeTrue();
        resultB.Value.TotalCount.Should().Be(1);
        resultB.Value.Items.First().MemberName.Should().Contain("FirstB");
    }
}
