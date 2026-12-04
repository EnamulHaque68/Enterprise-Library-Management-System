using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Audit;

public class AuditServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly AuditService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _tenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public AuditServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Audit_{Guid.NewGuid()}")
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
        _service = new AuditService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AuditService>.Instance);
    }

    [Fact]
    public async Task GetAuditLogsAsync_WhenFilterApplied_ReturnsFilteredAndPagedLogs()
    {
        // Arrange
        var log1 = new AuditLog
        {
            TenantId = _tenantA,
            Action = "Create",
            EntityType = "Book",
            EntityId = "b-101",
            UserName = "librarian1",
            TimestampUtc = DateTime.UtcNow.AddMinutes(-10)
        };
        var log2 = new AuditLog
        {
            TenantId = _tenantA,
            Action = "Update",
            EntityType = "Book",
            EntityId = "b-101",
            UserName = "librarian1",
            TimestampUtc = DateTime.UtcNow.AddMinutes(-5)
        };
        var log3 = new AuditLog
        {
            TenantId = _tenantA,
            Action = "Delete",
            EntityType = "Member",
            EntityId = "m-201",
            UserName = "admin",
            TimestampUtc = DateTime.UtcNow.AddMinutes(-1)
        };

        await _dbContext.AuditLogs.AddRangeAsync(log1, log2, log3);
        await _dbContext.SaveChangesAsync();

        var filter = new AuditFilterRequest
        {
            Action = "Create",
            EntityType = "Book",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _service.GetAuditLogsAsync(filter);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].EntityId.Should().Be("b-101");
        result.Value.Items[0].Action.Should().Be("Create");
    }

    [Fact]
    public async Task GetAuditLogsAsync_EnforcesTenantIsolation_HidesOtherTenantLogs()
    {
        // Arrange
        var logA = new AuditLog
        {
            TenantId = _tenantA,
            Action = "Create",
            EntityType = "Book",
            EntityId = "book-a",
            TimestampUtc = DateTime.UtcNow
        };
        var logB = new AuditLog
        {
            TenantId = _tenantB,
            Action = "Create",
            EntityType = "Book",
            EntityId = "book-b",
            TimestampUtc = DateTime.UtcNow
        };

        // Temporarily switch to TenantB to insert logB
        _tenantContext.SetTenant(_tenantB, "TENANT_B", "Tenant Beta");
        await _dbContext.AuditLogs.AddAsync(logB);
        await _dbContext.SaveChangesAsync();

        // Switch back to TenantA and insert logA
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha");
        await _dbContext.AuditLogs.AddAsync(logA);
        await _dbContext.SaveChangesAsync();

        var filter = new AuditFilterRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _service.GetAuditLogsAsync(filter);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().ContainSingle();
        result.Value.Items[0].EntityId.Should().Be("book-a");
    }

    [Fact]
    public async Task RecordAuditLogAsync_CreatesAuditRecordSuccessfully()
    {
        // Arrange
        var request = new CreateAuditLogRequest
        {
            Action = "SystemSettingChanged",
            EntityType = "SystemSetting",
            EntityId = "General.LibraryName",
            OldValuesJson = "{\"General.LibraryName\":\"Old Name\"}",
            NewValuesJson = "{\"General.LibraryName\":\"New Name\"}",
            IpAddress = "127.0.0.1",
            UserAgent = "Mozilla/5.0"
        };

        // Act
        var result = await _service.RecordAuditLogAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        var saved = await _dbContext.AuditLogs.FindAsync(result.Value);
        saved.Should().NotBeNull();
        saved!.TenantId.Should().Be(_tenantA);
        saved.Action.Should().Be("SystemSettingChanged");
        saved.EntityId.Should().Be("General.LibraryName");
    }

    [Fact]
    public async Task GetAuditLogByIdAsync_SensitiveDataMasking_RedactsPasswordsAndTokens()
    {
        // Arrange
        var secretJson = "{\"username\":\"john\",\"password\":\"supersecret123\",\"token\":\"jwt.eyJhbGci...\"}";
        var log = new AuditLog
        {
            TenantId = _tenantA,
            Action = "Login",
            EntityType = "User",
            EntityId = "u-999",
            OldValuesJson = secretJson,
            NewValuesJson = secretJson,
            TimestampUtc = DateTime.UtcNow
        };
        await _dbContext.AuditLogs.AddAsync(log);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAuditLogByIdAsync(log.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.OldValuesJson.Should().NotContain("supersecret123");
        result.Value.OldValuesJson.Should().NotContain("jwt.eyJhbGci");
        result.Value.OldValuesJson.Should().Contain("***REDACTED***");
        result.Value.NewValuesJson.Should().Contain("***REDACTED***");
    }

    [Fact]
    public async Task ExportAuditLogsToCsvAsync_AppliesOwaspFormulaInjectionDefense()
    {
        // Arrange
        var logWithFormula = new AuditLog
        {
            TenantId = _tenantA,
            Action = "=cmd|' /C calc'!A0",
            EntityType = "@SUM(1+1)",
            EntityId = "+cmd|' /C calc'",
            UserName = "-DangerousFormula",
            TimestampUtc = DateTime.UtcNow
        };
        await _dbContext.AuditLogs.AddAsync(logWithFormula);
        await _dbContext.SaveChangesAsync();

        var filter = new AuditFilterRequest();

        // Act
        var result = await _service.ExportAuditLogsToCsvAsync(filter);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        var csvText = Encoding.UTF8.GetString(result.Value);
        csvText.Should().Contain("AuditId,TimestampUtc,UserName,Action,EntityType,EntityId,IpAddress");
        // OWASP CSV formula injection defense prepends single quote (') to cells starting with =, +, -, @
        csvText.Should().Contain("'-DangerousFormula");
        csvText.Should().Contain("'=cmd|' /C calc'!A0");
        csvText.Should().Contain("'@SUM(1+1)");
    }

    [Fact]
    public async Task GetUserActivitySummaryAsync_ReturnsAggregatedActionsCount()
    {
        // Arrange
        var targetUser = Guid.NewGuid();
        var log1 = new AuditLog
        {
            TenantId = _tenantA,
            UserId = targetUser,
            UserName = "testuser",
            Action = "Create",
            EntityType = "Book",
            EntityId = "b-1",
            TimestampUtc = DateTime.UtcNow.AddMinutes(-20)
        };
        var log2 = new AuditLog
        {
            TenantId = _tenantA,
            UserId = targetUser,
            UserName = "testuser",
            Action = "Update",
            EntityType = "Book",
            EntityId = "b-1",
            TimestampUtc = DateTime.UtcNow.AddMinutes(-10)
        };

        await _dbContext.AuditLogs.AddRangeAsync(log1, log2);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetUserActivitySummaryAsync(targetUser);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.UserId.Should().Be(targetUser);
        result.Value.TotalActionsCount.Should().Be(2);
        result.Value.RecentActivities.Should().HaveCount(2);
    }
}
