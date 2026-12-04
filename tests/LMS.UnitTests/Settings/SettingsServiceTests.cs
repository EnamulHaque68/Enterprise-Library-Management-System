using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Settings;
using LMS.BuildingBlocks.Domain.Entities.Settings;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Settings;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Settings;

public class SettingsServiceTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly SettingsService _service;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public SettingsServiceTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Settings_{Guid.NewGuid()}")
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

        _service = new SettingsService(
            _dbContext,
            _tenantContext,
            _currentUser,
            _auditService,
            NullLogger<SettingsService>.Instance);
    }

    [Fact]
    public async Task GetAllSettingsAsync_WhenNoOverridesExist_ReturnsDefaultCatalogueSettings()
    {
        // Act
        var result = await _service.GetAllSettingsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        result.Value.Should().Contain(s => s.SettingKey == "General.LibraryName");
        result.Value.Should().Contain(s => s.SettingKey == "Localization.TimeZone");
        result.Value.Should().Contain(s => s.SettingKey == "Security.SessionTimeoutMinutes");
    }

    [Fact]
    public async Task GetSettingsByCategoryAsync_ReturnsFilteredCategorySettings()
    {
        // Act
        var result = await _service.GetSettingsByCategoryAsync("Localization");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().OnlyContain(s => s.Category == "Localization");
        result.Value.Should().Contain(s => s.SettingKey == "Localization.DateFormat");
    }

    [Fact]
    public async Task UpdateSettingsAsync_ValidSettings_PersistsAndAuditsChanges()
    {
        // Arrange
        var request = new BatchUpdateSettingsRequest
        {
            Category = "General",
            Settings = new Dictionary<string, string>
            {
                ["General.LibraryName"] = "Alpha Metropolitan Library",
                ["General.ContactEmail"] = "librarian@alpha.org"
            }
        };

        // Act
        var result = await _service.UpdateSettingsAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var stored = await _dbContext.SystemSettings
            .Where(s => s.TenantId == _tenantA && s.SettingKey == "General.LibraryName")
            .FirstOrDefaultAsync();
        stored.Should().NotBeNull();
        stored!.SettingValue.Should().Be("Alpha Metropolitan Library");

        // Verify that audit log was generated
        var audit = await _dbContext.AuditLogs
            .Where(a => a.TenantId == _tenantA && a.Action == "UpdateSettings")
            .FirstOrDefaultAsync();
        audit.Should().NotBeNull();
        audit!.EntityType.Should().Be("SystemSetting");
        audit.NewValuesJson.Should().Contain("Alpha Metropolitan Library");
    }

    [Fact]
    public async Task UpdateSettingsAsync_InvalidDataType_ReturnsValidationError()
    {
        // Arrange
        var request = new BatchUpdateSettingsRequest
        {
            Category = "Security",
            Settings = new Dictionary<string, string>
            {
                ["Security.SessionTimeoutMinutes"] = "NotANumber"
            }
        };

        // Act
        var result = await _service.UpdateSettingsAsync(request);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Settings.InvalidNumber");
    }

    [Fact]
    public async Task ResetCategoryToDefaultsAsync_RemovesTenantOverridesAndAudits()
    {
        // Arrange: first set an override
        var setting = new SystemSetting
        {
            TenantId = _tenantA,
            SettingKey = "General.LibraryName",
            SettingValue = "Custom Overridden Name",
            DataType = "String"
        };
        await _dbContext.SystemSettings.AddAsync(setting);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.ResetCategoryToDefaultsAsync("General");

        // Assert
        result.IsSuccess.Should().BeTrue();

        var remaining = await _dbContext.SystemSettings
            .Where(s => s.TenantId == _tenantA && s.SettingKey == "General.LibraryName")
            .FirstOrDefaultAsync();
        remaining.Should().BeNull();

        // Check reset audit record
        var resetAudit = await _dbContext.AuditLogs
            .Where(a => a.TenantId == _tenantA && a.Action == "ResetSettingsToDefault")
            .FirstOrDefaultAsync();
        resetAudit.Should().NotBeNull();
    }

    [Fact]
    public async Task GetEffectiveSettingsAsync_ResolvesBranchOverridesPrecedenceOverTenantAndDefaults()
    {
        // Arrange
        var branchId = Guid.NewGuid();

        // Tenant-level setting
        var tenantSetting = new SystemSetting
        {
            TenantId = _tenantA,
            SettingKey = "General.LibraryName",
            SettingValue = "Tenant-Wide Library Name",
            DataType = "String"
        };

        // Branch-level override
        var branchSetting = new SystemSetting
        {
            TenantId = _tenantA,
            SettingKey = $"Branch:{branchId}:General.LibraryName",
            SettingValue = "Branch Downtown Library Name",
            DataType = "String"
        };

        await _dbContext.SystemSettings.AddRangeAsync(tenantSetting, branchSetting);
        await _dbContext.SaveChangesAsync();

        // Act
        var effective = await _service.GetEffectiveSettingsAsync(branchId);

        // Assert
        effective.IsSuccess.Should().BeTrue();
        effective.Value.EffectiveValues["General.LibraryName"].Should().Be("Branch Downtown Library Name");
        effective.Value.Sources["General.LibraryName"].Should().Be("BranchOverride");

        // Default setting with no override resolves to SystemDefault
        effective.Value.Sources["Localization.TimeZone"].Should().Be("SystemDefault");
    }
}
