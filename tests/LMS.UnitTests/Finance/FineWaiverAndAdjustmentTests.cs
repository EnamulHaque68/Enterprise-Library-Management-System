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

public class FineWaiverAndAdjustmentTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FinanceService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public FineWaiverAndAdjustmentTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Fine_Waiver_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "admin_supervisor" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new FinanceService(_dbContext, _tenantContext, _currentUser, NullLogger<FinanceService>.Instance);
    }

    private async Task<(Member member, FineCharge fine)> SeedMemberAndFineAsync(decimal amount = 20.00m)
    {
        var member = new Member(_tenantId)
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@navy.mil",
            MembershipNumber = "MEM-HOPPER-01",
            Status = "Active",
            OutstandingFineBalance = amount
        };
        await _dbContext.Members.AddAsync(member);

        var fine = new FineCharge(Guid.NewGuid(), _tenantId)
        {
            MemberId = member.Id,
            Amount = amount,
            PaidAmount = 0m,
            WaivedAmount = 0m,
            Reason = "Overdue",
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-3)
        };
        await _dbContext.FineCharges.AddAsync(fine);
        await _dbContext.SaveChangesAsync();

        return (member, fine);
    }

    [Fact]
    public async Task WaiveFineAsync_WhenFullBalance_MarksFineWaivedAndDecrementsMemberBalance()
    {
        var (member, fine) = await SeedMemberAndFineAsync(20.00m);

        var request = new WaiveFineRequest
        {
            Reason = "Excusable absence due to medical emergency"
        };

        var result = await _service.WaiveFineAsync(fine.Id, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Waived");
        result.Value.WaivedAmount.Should().Be(20.00m);
        result.Value.RemainingAmount.Should().Be(0m);

        // Verify member balance cleared
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(0m);

        // Verify FineAdjustment created
        var adjustment = await _dbContext.FineAdjustments.FirstOrDefaultAsync(a => a.FineChargeId == fine.Id);
        adjustment.Should().NotBeNull();
        adjustment!.Amount.Should().Be(20.00m);
        adjustment.AdjustmentType.Should().Be("Waiver");
        adjustment.Reason.Should().Contain("medical emergency");
        adjustment.AdjustedBy.Should().Be("admin_supervisor");
    }

    [Fact]
    public async Task WaiveFineAsync_WhenPartialWaiver_MarksPartiallyPaidOrWaivedAndUpdatesBalance()
    {
        var (member, fine) = await SeedMemberAndFineAsync(20.00m);

        var request = new WaiveFineRequest
        {
            Amount = 8.00m,
            Reason = "Partial courtesy discount"
        };

        var result = await _service.WaiveFineAsync(fine.Id, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("PartiallyPaid");
        result.Value.WaivedAmount.Should().Be(8.00m);
        result.Value.RemainingAmount.Should().Be(12.00m);

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(12.00m);
    }

    [Fact]
    public async Task WaiveFineAsync_WithoutReason_ReturnsValidationError()
    {
        var (_, fine) = await SeedMemberAndFineAsync();

        var request = new WaiveFineRequest
        {
            Reason = "" // Missing reason
        };

        var result = await _service.WaiveFineAsync(fine.Id, request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Fine.ReasonRequired");
    }

    [Fact]
    public async Task WaiveFineAsync_WhenAlreadySettled_ReturnsConflict()
    {
        var (_, fine) = await SeedMemberAndFineAsync();

        // Waive once
        await _service.WaiveFineAsync(fine.Id, new WaiveFineRequest { Reason = "First waiver" });

        // Try waiving again
        var result = await _service.WaiveFineAsync(fine.Id, new WaiveFineRequest { Reason = "Second attempt" });

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Fine.AlreadySettled");
    }
}
