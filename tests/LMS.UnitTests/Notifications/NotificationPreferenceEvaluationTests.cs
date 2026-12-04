using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Domain.Entities.Communication;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Communication;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Notifications;

public class NotificationPreferenceEvaluationTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly NotificationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public NotificationPreferenceEvaluationTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_NotificationPreferences_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "test_user", Role = "Member" };
        _dbContext = new LmsDbContext(options, _tenantContext);

        var emailService = new EmailService(NullLogger<EmailService>.Instance);
        var realtimeNotifier = new NullRealtimeNotifier();

        _service = new NotificationService(_dbContext, _tenantContext, _currentUser, emailService, realtimeNotifier, NullLogger<NotificationService>.Instance);
    }

    [Fact]
    public async Task GetUserPreferencesAsync_WhenNoPreferencesExist_ReturnsSensibleDefaults()
    {
        var prefs = await _service.GetUserPreferencesAsync(_userId);

        prefs.Should().NotBeEmpty();
        prefs.Should().Contain(p => p.Category == "Circulation" && p.InAppEnabled && p.EmailEnabled && !p.IsMandatory);
        prefs.Should().Contain(p => p.Category == "System" && p.InAppEnabled && p.EmailEnabled && p.IsMandatory);
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_OptionalCategory_CanBeDisabled()
    {
        var request = new BatchUpdatePreferencesRequest
        {
            Preferences = new List<UpdateNotificationPreferenceRequest>
            {
                new() { Category = "Circulation", InAppEnabled = false, EmailEnabled = false }
            }
        };

        var success = await _service.UpdateUserPreferencesAsync(_userId, request);
        success.Should().BeTrue();

        var inDb = await _dbContext.NotificationPreferences.FirstOrDefaultAsync(p => p.UserId == _userId && p.Category == "Circulation");
        inDb.Should().NotBeNull();
        inDb!.InAppEnabled.Should().BeFalse();
        inDb.EmailEnabled.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_MandatorySystemCategory_CannotBeDisabled()
    {
        var request = new BatchUpdatePreferencesRequest
        {
            Preferences = new List<UpdateNotificationPreferenceRequest>
            {
                new() { Category = "System", InAppEnabled = false, EmailEnabled = false }
            }
        };

        var success = await _service.UpdateUserPreferencesAsync(_userId, request);
        success.Should().BeTrue();

        var inDb = await _dbContext.NotificationPreferences.FirstOrDefaultAsync(p => p.UserId == _userId && p.Category == "System");
        inDb.Should().NotBeNull();
        inDb!.InAppEnabled.Should().BeTrue(); // Forced to remain true for mandatory security/system alerts
        inDb.EmailEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task DispatchTemplateNotificationAsync_WhenInAppDisabledByUser_DoesNotPersistInAppAlert()
    {
        // Disable in-app for Reservations
        await _dbContext.NotificationPreferences.AddAsync(
            new NotificationPreference(Guid.NewGuid(), _tenantId, _userId, "Reservations", inAppEnabled: false, emailEnabled: true, isMandatory: false)
        );
        await _dbContext.SaveChangesAsync();

        var request = new DispatchNotificationRequest
        {
            UserId = _userId,
            Type = "HoldAvailable",
            TemplateCode = "HOLD_AVAILABLE",
            Recipient = "user@test.org",
            Variables = new Dictionary<string, string>
            {
                { "MemberName", "Test Member" },
                { "BookTitle", "Clean Code" },
                { "BranchName", "Main Campus" },
                { "ExpiryDate", "2026-12-01" }
            }
        };

        await _service.DispatchTemplateNotificationAsync(request);

        // In-App record should NOT be saved because user opted out
        var savedRecord = await _dbContext.NotificationRecords.FirstOrDefaultAsync(n => n.UserId == _userId && n.Type == "HoldAvailable");
        savedRecord.Should().BeNull();
    }
}
