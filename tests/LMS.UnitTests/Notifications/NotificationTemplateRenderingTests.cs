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

public class NotificationTemplateRenderingTests
{
    private readonly DbContextOptions<LmsDbContext> _options;
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly NotificationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public NotificationTemplateRenderingTests()
    {
        _options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_NotificationTemplates_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "TEST", "Test Tenant");

        _currentUser = new MockCurrentUser { UserId = _userId, Username = "test_user", Role = "Librarian" };
        _dbContext = new LmsDbContext(_options, _tenantContext);

        var emailService = new EmailService(NullLogger<EmailService>.Instance);
        var realtimeNotifier = new NullRealtimeNotifier();

        _service = new NotificationService(_dbContext, _tenantContext, _currentUser, emailService, realtimeNotifier, NullLogger<NotificationService>.Instance);
    }

    [Fact]
    public async Task DispatchTemplateNotificationAsync_SafeInterpolation_ReplacesVariablesCorrectly()
    {
        var template = new NotificationTemplate(
            Guid.NewGuid(),
            Guid.Empty,
            "TEST_DUE_ALERT",
            "Test Due Alert",
            "InApp",
            "Due Date: {{BookTitle}}",
            "Dear {{MemberName}}, your book {{BookTitle}} is due on {{DueDate}}.",
            true
        );
        await _dbContext.NotificationTemplates.AddAsync(template);
        await _dbContext.SaveChangesAsync();

        var request = new DispatchNotificationRequest
        {
            UserId = _userId,
            Type = "DueReminder",
            TemplateCode = "TEST_DUE_ALERT",
            Recipient = "member@library.test",
            Variables = new Dictionary<string, string>
            {
                { "MemberName", "Alice Johnson" },
                { "BookTitle", "Design Patterns" },
                { "DueDate", "2026-12-05" }
            }
        };

        var result = await _service.DispatchTemplateNotificationAsync(request);

        result.Subject.Should().Be("Due Date: Design Patterns");
        result.Body.Should().Be("Dear Alice Johnson, your book Design Patterns is due on 2026-12-05.");
        result.IsRead.Should().BeFalse();
        result.Status.Should().Be("Sent");
    }

    [Fact]
    public async Task DispatchTemplateNotificationAsync_TenantOverride_PrefersTenantTemplateOverGlobal()
    {
        // Global template
        var globalTemplate = new NotificationTemplate(
            Guid.NewGuid(),
            Guid.Empty,
            "WELCOME_NOTICE",
            "Global Welcome",
            "InApp",
            "Welcome to LMS",
            "Welcome {{MemberName}} from Global LMS.",
            true
        );

        // Tenant-specific override
        var tenantTemplate = new NotificationTemplate(
            Guid.NewGuid(),
            _tenantId,
            "WELCOME_NOTICE",
            "Tenant Welcome",
            "InApp",
            "Welcome to Harvard Library",
            "Welcome {{MemberName}} to Harvard University Library.",
            true
        );

        // Seed Global template with system context (tenantContext = null enables bypass for global reference data)
        using (var sysDb = new LmsDbContext(_options, null))
        {
            await sysDb.NotificationTemplates.AddAsync(globalTemplate);
            await sysDb.SaveChangesAsync();
        }

        // Seed Tenant-specific override with tenant context
        await _dbContext.NotificationTemplates.AddAsync(tenantTemplate);
        await _dbContext.SaveChangesAsync();

        var request = new DispatchNotificationRequest
        {
            UserId = _userId,
            Type = "MemberRegistered",
            TemplateCode = "WELCOME_NOTICE",
            Variables = new Dictionary<string, string>
            {
                { "MemberName", "Bob Smith" }
            }
        };

        var result = await _service.DispatchTemplateNotificationAsync(request);

        result.Subject.Should().Be("Welcome to Harvard Library");
        result.Body.Should().Be("Welcome Bob Smith to Harvard University Library.");
    }

    [Fact]
    public async Task CreateTemplateAsync_WithValidModel_PersistsNewTemplate()
    {
        var request = new CreateNotificationTemplateRequest
        {
            TemplateCode = "CUSTOM_EVENT_ALERT",
            Name = "Custom Event Notification",
            Channel = "Email",
            SubjectTemplate = "Event: {{EventTitle}}",
            BodyTemplate = "Hi {{Name}}, the event {{EventTitle}} starts at {{EventTime}}.",
            IsActive = true
        };

        var created = await _service.CreateTemplateAsync(request);

        created.TemplateCode.Should().Be("CUSTOM_EVENT_ALERT");
        created.Name.Should().Be("Custom Event Notification");

        var inDb = await _dbContext.NotificationTemplates.FirstOrDefaultAsync(t => t.TemplateCode == "CUSTOM_EVENT_ALERT");
        inDb.Should().NotBeNull();
        inDb!.TenantId.Should().Be(_tenantId);
    }
}
