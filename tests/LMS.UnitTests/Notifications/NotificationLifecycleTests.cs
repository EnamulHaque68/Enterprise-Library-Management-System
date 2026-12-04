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

public class NotificationLifecycleTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly NotificationService _service;
    private readonly Guid _tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public NotificationLifecycleTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_NotificationLifecycle_{Guid.NewGuid()}")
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
    public async Task CreateNotificationAsync_WithValidData_PersistsAndReturnsDto()
    {
        var request = new CreateNotificationRequest
        {
            UserId = _userId,
            Type = "DueReminder",
            Channel = "InApp",
            Subject = "Book Due Tomorrow",
            Body = "Your book is due tomorrow.",
            ReferenceId = "LOAN-1001",
            NavigationUrl = "/circulation/loans/1001"
        };

        var result = await _service.CreateNotificationAsync(request);

        result.Should().NotBeNull();
        result.UserId.Should().Be(_userId);
        result.Subject.Should().Be("Book Due Tomorrow");
        result.IsRead.Should().BeFalse();
        result.Status.Should().Be("Sent");

        var inDb = await _dbContext.NotificationRecords.FirstOrDefaultAsync(n => n.Id == result.Id);
        inDb.Should().NotBeNull();
        inDb!.Subject.Should().Be("Book Due Tomorrow");
        inDb.ReferenceId.Should().Be("LOAN-1001");
    }

    [Fact]
    public async Task MarkAsReadAsync_ExistingNotification_UpdatesReadStatusAndTimestamp()
    {
        var record = new NotificationRecord(Guid.NewGuid(), _tenantId)
        {
            UserId = _userId,
            Subject = "Test Notification",
            Body = "Testing mark as read",
            IsRead = false,
            Status = "Sent"
        };
        await _dbContext.NotificationRecords.AddAsync(record);
        await _dbContext.SaveChangesAsync();

        var success = await _service.MarkAsReadAsync(record.Id);

        success.Should().BeTrue();

        var updated = await _dbContext.NotificationRecords.FindAsync(record.Id);
        updated!.IsRead.Should().BeTrue();
        updated.ReadAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task MarkAllAsReadAsync_MultipleUnread_MarksAllAsReadForUser()
    {
        var otherUserId = Guid.NewGuid();

        await _dbContext.NotificationRecords.AddRangeAsync(
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = _userId, Subject = "N1", IsRead = false },
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = _userId, Subject = "N2", IsRead = false },
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = otherUserId, Subject = "Other", IsRead = false }
        );
        await _dbContext.SaveChangesAsync();

        var count = await _service.MarkAllAsReadAsync(_userId);

        count.Should().Be(2);

        var userUnread = await _service.GetUnreadCountAsync(_userId);
        userUnread.Should().Be(0);

        var otherUnread = await _service.GetUnreadCountAsync(otherUserId);
        otherUnread.Should().Be(1);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsAggregatedMetrics()
    {
        await _dbContext.NotificationRecords.AddRangeAsync(
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = _userId, Subject = "S1", IsRead = false, Status = "Sent" },
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = _userId, Subject = "S2", IsRead = true, Status = "Sent" },
            new NotificationRecord(Guid.NewGuid(), _tenantId) { UserId = _userId, Subject = "S3", IsRead = false, Status = "Failed" }
        );
        await _dbContext.SaveChangesAsync();

        var summary = await _service.GetSummaryAsync();

        summary.TotalCount.Should().Be(3);
        summary.UnreadCount.Should().Be(2);
        summary.SentCount.Should().Be(2);
        summary.FailedCount.Should().Be(1);
    }
}
