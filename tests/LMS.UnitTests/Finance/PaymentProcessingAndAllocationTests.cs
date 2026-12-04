using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Finance;

public class PaymentProcessingAndAllocationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly FinanceService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public PaymentProcessingAndAllocationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Payment_Alloc_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TENANT", "Test Tenant");
        _currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Username = "cashier" };
        _dbContext = new LmsDbContext(options, _tenantContext);
        _service = new FinanceService(_dbContext, _tenantContext, _currentUser, NullLogger<FinanceService>.Instance);
    }

    private async Task<(Member member, List<FineCharge> charges)> SeedMemberWithChargesAsync()
    {
        var mt = new MembershipType(_tenantId)
        {
            Name = "Standard Patron",
            Code = "STD",
            MaxFineThreshold = 50.00m,
            IsActive = true
        };
        await _dbContext.MembershipTypes.AddAsync(mt);

        var member = new Member(_tenantId)
        {
            FirstName = "Charles",
            LastName = "Babbage",
            Email = "charles@difference.org",
            MembershipNumber = "MEM-BABBAGE-01",
            MembershipTypeId = mt.Id,
            Status = "Active",
            MembershipExpiryDate = DateTime.UtcNow.AddMonths(12),
            OutstandingFineBalance = 35.00m
        };
        await _dbContext.Members.AddAsync(member);

        // Charge 1: $10 (older)
        var charge1 = new FineCharge(Guid.NewGuid(), _tenantId)
        {
            MemberId = member.Id,
            Amount = 10.00m,
            PaidAmount = 0m,
            WaivedAmount = 0m,
            Reason = "Overdue",
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-10)
        };

        // Charge 2: $25 (newer)
        var charge2 = new FineCharge(Guid.NewGuid(), _tenantId)
        {
            MemberId = member.Id,
            Amount = 25.00m,
            PaidAmount = 0m,
            WaivedAmount = 0m,
            Reason = "Damage",
            Status = "Unpaid",
            ChargeDateUtc = DateTime.UtcNow.AddDays(-5)
        };

        await _dbContext.FineCharges.AddRangeAsync(charge1, charge2);
        await _dbContext.SaveChangesAsync();

        return (member, new List<FineCharge> { charge1, charge2 });
    }

    [Fact]
    public async Task RecordPaymentAsync_WhenFullPayment_MarksAllChargesPaidAndClearsBalance()
    {
        var (member, charges) = await SeedMemberWithChargesAsync();

        var request = new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 35.00m,
            PaymentMethod = "Cash",
            Notes = "Full balance payment"
        };

        var result = await _service.RecordPaymentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(35.00m);
        result.Value.ReceiptNumber.Should().StartWith("REC-");
        result.Value.Status.Should().Be("Completed");

        // Verify member balance cleared
        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(0m);

        // Verify all charges are now Paid
        var c1 = await _dbContext.FineCharges.FindAsync(charges[0].Id);
        var c2 = await _dbContext.FineCharges.FindAsync(charges[1].Id);
        c1!.Status.Should().Be("Paid");
        c1.RemainingAmount.Should().Be(0m);
        c2!.Status.Should().Be("Paid");
        c2.RemainingAmount.Should().Be(0m);

        // Verify allocations created
        var allocations = await _dbContext.PaymentAllocations.Where(a => a.PaymentId == result.Value.Id).ToListAsync();
        allocations.Count.Should().Be(2);
        allocations.Sum(a => a.AllocatedAmount).Should().Be(35.00m);
    }

    [Fact]
    public async Task RecordPaymentAsync_WhenPartialPayment_AllocatesFIFOPartiallyAndUpdatesBalance()
    {
        var (member, charges) = await SeedMemberWithChargesAsync();

        // Pay $15 (covers Charge 1 of $10, and $5 towards Charge 2)
        var request = new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 15.00m,
            PaymentMethod = "Card",
            TransactionReference = "AUTH-12345"
        };

        var result = await _service.RecordPaymentAsync(request);

        result.IsSuccess.Should().BeTrue();

        var updatedMember = await _dbContext.Members.FindAsync(member.Id);
        updatedMember!.OutstandingFineBalance.Should().Be(20.00m);

        // Charge 1: fully paid
        var c1 = await _dbContext.FineCharges.FindAsync(charges[0].Id);
        c1!.Status.Should().Be("Paid");
        c1.PaidAmount.Should().Be(10.00m);

        // Charge 2: partially paid ($5 paid out of $25)
        var c2 = await _dbContext.FineCharges.FindAsync(charges[1].Id);
        c2!.Status.Should().Be("PartiallyPaid");
        c2.PaidAmount.Should().Be(5.00m);
        c2.RemainingAmount.Should().Be(20.00m);
    }

    [Fact]
    public async Task RecordPaymentAsync_WhenSpecificChargeGiven_PrioritizesSpecificCharge()
    {
        var (member, charges) = await SeedMemberWithChargesAsync();

        // Pay $10 specifically targeting Charge 2 (the damage fee of $25)
        var request = new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 10.00m,
            PaymentMethod = "Online",
            SpecificFineChargeId = charges[1].Id
        };

        var result = await _service.RecordPaymentAsync(request);

        result.IsSuccess.Should().BeTrue();

        // Charge 2 received the $10
        var c2 = await _dbContext.FineCharges.FindAsync(charges[1].Id);
        c2!.Status.Should().Be("PartiallyPaid");
        c2.PaidAmount.Should().Be(10.00m);

        // Charge 1 untouched
        var c1 = await _dbContext.FineCharges.FindAsync(charges[0].Id);
        c1!.Status.Should().Be("Unpaid");
        c1.PaidAmount.Should().Be(0m);
    }

    [Fact]
    public async Task RecordPaymentAsync_WhenAmountExceedsOutstandingBalance_ReturnsValidationError()
    {
        var (member, _) = await SeedMemberWithChargesAsync();

        var request = new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 100.00m // Total balance is $35
        };

        var result = await _service.RecordPaymentAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Payment.ExceedsBalance");
    }

    [Fact]
    public async Task GetReceiptByPaymentIdAsync_ReturnsAccurateReceiptWithAllocatedLines()
    {
        var (member, _) = await SeedMemberWithChargesAsync();

        var payResult = await _service.RecordPaymentAsync(new RecordPaymentRequest
        {
            MemberId = member.Id,
            Amount = 20.00m,
            PaymentMethod = "Cash"
        });

        var receiptResult = await _service.GetReceiptByPaymentIdAsync(payResult.Value.Id);

        receiptResult.IsSuccess.Should().BeTrue();
        receiptResult.Value.ReceiptNumber.Should().Be(payResult.Value.ReceiptNumber);
        receiptResult.Value.Amount.Should().Be(20.00m);
        receiptResult.Value.Lines.Count.Should().BeGreaterThan(0);
        receiptResult.Value.MemberRemainingBalance.Should().Be(15.00m);
    }
}
