using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Platform;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Platform;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Platform;

public class PlatformAdminServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly PlatformAdminService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _tenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public PlatformAdminServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_PlatformAdmin_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "superadmin@platform.org",
            Username = "superadmin",
            Role = "SuperAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        _auditService = new AuditService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AuditService>.Instance);

        _service = new PlatformAdminService(
            _dbContext,
            _currentUser,
            _auditService,
            NullLogger<PlatformAdminService>.Instance);
    }

    [Fact]
    public async Task GetAllTenantsAsync_WhenUserIsSuperAdmin_ReturnsAllTenantsWithAggregatedCounts()
    {
        // Arrange
        var t1 = new Tenant(_tenantA)
        {
            Code = "UNIV_A",
            Name = "University A",
            AdminEmail = "admin@univa.org",
            Status = "Active",
            SubscriptionPlan = "Enterprise"
        };
        var t2 = new Tenant(_tenantB)
        {
            Code = "UNIV_B",
            Name = "University B",
            AdminEmail = "admin@univb.org",
            Status = "Suspended",
            SubscriptionPlan = "Standard"
        };
        await _dbContext.Tenants.AddRangeAsync(t1, t2);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAllTenantsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value.Should().Contain(t => t.Code == "UNIV_A" && t.Status == "Active");
        result.Value.Should().Contain(t => t.Code == "UNIV_B" && t.Status == "Suspended");
    }

    [Fact]
    public async Task GetAllTenantsAsync_WhenUserIsNotSuperAdmin_ReturnsUnauthorizedError()
    {
        // Arrange: Member patron or regular staff cannot access cross-tenant platform admin endpoints
        _currentUser.Role = "Member";
        _currentUser.Permissions = new List<string>();

        // Act
        var result = await _service.GetAllTenantsAsync();

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Platform.Unauthorized");
    }

    [Fact]
    public async Task UpdateTenantStatusAsync_ValidTransition_UpdatesStatusAndCreatesAuditLog()
    {
        // Arrange
        var tenant = new Tenant(_tenantA)
        {
            Code = "TARGET_TENANT",
            Name = "Target Tenant Library",
            AdminEmail = "admin@target.org",
            Status = "Active"
        };
        await _dbContext.Tenants.AddAsync(tenant);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateTenantStatusRequest
        {
            Status = "Suspended",
            Reason = "Subscription payment overdue beyond 30 days grace period"
        };

        // Act
        var result = await _service.UpdateTenantStatusAsync(_tenantA, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var updatedTenant = await _dbContext.Tenants.FindAsync(_tenantA);
        updatedTenant.Should().NotBeNull();
        updatedTenant!.Status.Should().Be("Suspended");

        // Verify audit trail
        var audit = await _dbContext.AuditLogs
            .Where(a => a.Action == "UpdateTenantStatus" && a.EntityId == _tenantA.ToString())
            .FirstOrDefaultAsync();
        audit.Should().NotBeNull();
        audit!.EntityType.Should().Be("Tenant");
        audit.NewValuesJson.Should().Contain("Suspended");
    }

    [Fact]
    public async Task UpdateTenantStatusAsync_InvalidStatus_ReturnsValidationError()
    {
        // Arrange
        var request = new UpdateTenantStatusRequest
        {
            Status = "UnknownStatusXYZ",
            Reason = "Testing invalid transition"
        };

        // Act
        var result = await _service.UpdateTenantStatusAsync(_tenantA, request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tenant.InvalidStatus");
    }

    [Fact]
    public async Task GetSystemDiagnosticsAsync_ReturnsRuntimeAndDatabaseMetrics()
    {
        // Act
        var result = await _service.GetSystemDiagnosticsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.RuntimeVersion.Should().NotBeNullOrEmpty();
        result.Value.FrameworkDescription.Should().NotBeNullOrEmpty();
        result.Value.MachineName.Should().NotBeNullOrEmpty();
        result.Value.DatabaseLatencyMs.Should().BeGreaterOrEqualTo(0);
    }
}
