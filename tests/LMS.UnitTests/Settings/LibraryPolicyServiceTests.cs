using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Settings;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Settings;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Settings;

public class LibraryPolicyServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly LibraryPolicyService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public LibraryPolicyServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Policy_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "admin@alpha.org",
            Username = "admin",
            Role = "InstitutionAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _auditService = new AuditService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AuditService>.Instance);

        _service = new LibraryPolicyService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _auditService,
            NullLogger<LibraryPolicyService>.Instance);
    }

    [Fact]
    public async Task GetPolicyAsync_WhenNoOverridesExist_ReturnsDefaultPolicies()
    {
        // Act
        var result = await _service.GetPolicyAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.MaxLoansAllowed.Should().Be(5);
        result.Value.DefaultLoanDurationDays.Should().Be(14);
        result.Value.MaxRenewalCount.Should().Be(2);
        result.Value.OverdueFineRatePerDay.Should().Be(0.50m);
        result.Value.GracePeriodDays.Should().Be(1);
        result.Value.MaxFineAmountCap.Should().Be(25.00m);
        result.Value.BlockBorrowingOnFinesThreshold.Should().Be(10.00m);
        result.Value.MaxActiveReservations.Should().Be(3);
    }

    [Fact]
    public async Task UpdatePolicyAsync_ValidParameters_UpdatesPoliciesAndAudits()
    {
        // Arrange
        var request = new UpdateLibraryPolicyRequest
        {
            MaxLoansAllowed = 10,
            DefaultLoanDurationDays = 21,
            MaxRenewalCount = 3,
            RenewalDurationDays = 14,
            OverdueFineRatePerDay = 1.00m,
            GracePeriodDays = 2,
            MaxFineAmountCap = 50.00m,
            BlockBorrowingOnFinesThreshold = 15.00m,
            MaxActiveReservations = 5,
            HoldPickupWindowDays = 5,
            BlockRenewalOnHoldConflict = true,
            AllowDuplicateReservations = false
        };

        // Act
        var result = await _service.UpdatePolicyAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.MaxLoansAllowed.Should().Be(10);
        result.Value.DefaultLoanDurationDays.Should().Be(21);
        result.Value.OverdueFineRatePerDay.Should().Be(1.00m);

        // Verify audit log
        var audit = await _dbContext.AuditLogs
            .Where(a => a.TenantId == _tenantA && a.Action == "UpdateLibraryPolicy")
            .FirstOrDefaultAsync();
        audit.Should().NotBeNull();
        audit!.EntityType.Should().Be("LibraryPolicy");
    }

    [Fact]
    public async Task UpdatePolicyAsync_OutOfRangeMaxLoans_ReturnsValidationError()
    {
        // Arrange: MaxLoansAllowed cannot exceed 100
        var request = new UpdateLibraryPolicyRequest
        {
            MaxLoansAllowed = 150,
            DefaultLoanDurationDays = 14,
            MaxRenewalCount = 2,
            RenewalDurationDays = 14,
            OverdueFineRatePerDay = 0.50m,
            GracePeriodDays = 1,
            MaxFineAmountCap = 25.00m,
            BlockBorrowingOnFinesThreshold = 10.00m,
            MaxActiveReservations = 3,
            HoldPickupWindowDays = 3
        };

        // Act
        var result = await _service.UpdatePolicyAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Policy.InvalidMaxLoans");
    }

    [Fact]
    public async Task UpdatePolicyAsync_NegativeFineRate_ReturnsValidationError()
    {
        // Arrange: Fine rate cannot be negative
        var request = new UpdateLibraryPolicyRequest
        {
            MaxLoansAllowed = 5,
            DefaultLoanDurationDays = 14,
            MaxRenewalCount = 2,
            RenewalDurationDays = 14,
            OverdueFineRatePerDay = -1.50m,
            GracePeriodDays = 1,
            MaxFineAmountCap = 25.00m,
            BlockBorrowingOnFinesThreshold = 10.00m,
            MaxActiveReservations = 3,
            HoldPickupWindowDays = 3
        };

        // Act
        var result = await _service.UpdatePolicyAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Policy.InvalidFineRate");
    }

    [Fact]
    public async Task GetPolicyAsync_BranchOverride_ReturnsBranchSpecificPolicies()
    {
        // Arrange
        var branchId = Guid.NewGuid();

        // Set tenant default policy
        var tenantReq = new UpdateLibraryPolicyRequest
        {
            MaxLoansAllowed = 5,
            DefaultLoanDurationDays = 14,
            MaxRenewalCount = 2,
            RenewalDurationDays = 14,
            OverdueFineRatePerDay = 0.50m,
            GracePeriodDays = 1,
            MaxFineAmountCap = 25.00m,
            BlockBorrowingOnFinesThreshold = 10.00m,
            MaxActiveReservations = 3,
            HoldPickupWindowDays = 3
        };
        await _service.UpdatePolicyAsync(tenantReq);

        // Set branch override policy with higher loan limit
        var branchReq = new UpdateLibraryPolicyRequest
        {
            MaxLoansAllowed = 15,
            DefaultLoanDurationDays = 28,
            MaxRenewalCount = 3,
            RenewalDurationDays = 14,
            OverdueFineRatePerDay = 0.25m,
            GracePeriodDays = 3,
            MaxFineAmountCap = 30.00m,
            BlockBorrowingOnFinesThreshold = 15.00m,
            MaxActiveReservations = 5,
            HoldPickupWindowDays = 5
        };
        await _service.UpdatePolicyAsync(branchReq, branchId);

        // Act
        var branchPolicy = await _service.GetPolicyAsync(branchId);
        var tenantPolicy = await _service.GetPolicyAsync();

        // Assert
        branchPolicy.IsSuccess.Should().BeTrue();
        branchPolicy.Value.MaxLoansAllowed.Should().Be(15);
        branchPolicy.Value.DefaultLoanDurationDays.Should().Be(28);
        branchPolicy.Value.Scope.Should().Be("Branch");
        branchPolicy.Value.BranchId.Should().Be(branchId);

        tenantPolicy.IsSuccess.Should().BeTrue();
        tenantPolicy.Value.MaxLoansAllowed.Should().Be(5);
        tenantPolicy.Value.Scope.Should().Be("Tenant");
    }
}
