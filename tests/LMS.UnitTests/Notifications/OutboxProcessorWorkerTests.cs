using System.Text.Json;
using FluentAssertions;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Infrastructure.BackgroundJobs;
using LMS.BuildingBlocks.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Notifications;

public class OutboxProcessorWorkerTests
{
    private class TestNotificationService : INotificationService
    {
        public int DispatchCallCount { get; private set; }
        public bool ShouldThrow { get; set; }

        public Task<NotificationDto> DispatchTemplateNotificationAsync(DispatchNotificationRequest request, CancellationToken cancellationToken = default)
        {
            if (ShouldThrow)
            {
                throw new InvalidOperationException("Simulated SMTP Server Outage");
            }

            DispatchCallCount++;
            return Task.FromResult(new NotificationDto
            {
                Id = Guid.NewGuid(),
                Subject = request.TemplateCode,
                Status = "Sent"
            });
        }

        public Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new NotificationDto());

        public Task<PagedList<NotificationDto>> GetNotificationsAsync(NotificationFilterRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedList<NotificationDto>(new List<NotificationDto>(), 0, 1, 10));

        public Task<NotificationDto?> GetNotificationByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<NotificationDto?>(null);
        public Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult(0);
        public Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult(0);
        public Task<bool> RetryNotificationAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<NotificationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default) => Task.FromResult(new NotificationSummaryDto());
        public Task<IReadOnlyCollection<NotificationPreferenceDto>> GetUserPreferencesAsync(Guid userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<NotificationPreferenceDto>>(new List<NotificationPreferenceDto>());
        public Task<bool> UpdateUserPreferencesAsync(Guid userId, BatchUpdatePreferencesRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<IReadOnlyCollection<NotificationTemplateDto>> GetTemplatesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<NotificationTemplateDto>>(new List<NotificationTemplateDto>());
        public Task<NotificationTemplateDto?> GetTemplateByCodeAsync(string templateCode, CancellationToken cancellationToken = default) =>
            Task.FromResult<NotificationTemplateDto?>(null);
        public Task<NotificationTemplateDto> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new NotificationTemplateDto());
        public Task<NotificationTemplateDto?> UpdateTemplateAsync(Guid id, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult<NotificationTemplateDto?>(null);
        public Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(true);
    }

    [Fact]
    public async Task ProcessPendingMessagesAsync_DispatchesOutboxMessagesAndMarksProcessed()
    {
        var outboxStore = new InMemoryOutboxStore();
        var testService = new TestNotificationService();

        var dispatchReq = new DispatchNotificationRequest
        {
            UserId = Guid.NewGuid(),
            Type = "DueReminder",
            TemplateCode = "LOAN_DUE_REMINDER",
            Recipient = "patron@library.org",
            Variables = new Dictionary<string, string> { { "BookTitle", "Domain-Driven Design" } }
        };

        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Type = nameof(DispatchNotificationRequest),
            Content = JsonSerializer.Serialize(dispatchReq),
            OccurredOnUtc = DateTime.UtcNow
        };
        await outboxStore.SaveAsync(message);

        var services = new ServiceCollection();
        services.AddSingleton<IOutboxStore>(outboxStore);
        services.AddSingleton<INotificationService>(testService);
        var serviceProvider = services.BuildServiceProvider();

        var worker = new OutboxProcessorWorker(serviceProvider, NullLogger<OutboxProcessorWorker>.Instance);

        var processed = await worker.ProcessPendingMessagesAsync(CancellationToken.None);

        processed.Should().Be(1);
        testService.DispatchCallCount.Should().Be(1);

        var pendingRemaining = await outboxStore.GetPendingAsync(10);
        pendingRemaining.Should().BeEmpty();
    }

    [Fact]
    public async Task ProcessPendingMessagesAsync_WhenHandlerFails_IncrementsRetryCountAndMarksFailed()
    {
        var outboxStore = new InMemoryOutboxStore();
        var testService = new TestNotificationService { ShouldThrow = true };

        var dispatchReq = new DispatchNotificationRequest
        {
            Type = "DueReminder",
            TemplateCode = "LOAN_DUE_REMINDER"
        };

        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = nameof(DispatchNotificationRequest),
            Content = JsonSerializer.Serialize(dispatchReq),
            OccurredOnUtc = DateTime.UtcNow
        };
        await outboxStore.SaveAsync(message);

        var services = new ServiceCollection();
        services.AddSingleton<IOutboxStore>(outboxStore);
        services.AddSingleton<INotificationService>(testService);
        var serviceProvider = services.BuildServiceProvider();

        var worker = new OutboxProcessorWorker(serviceProvider, NullLogger<OutboxProcessorWorker>.Instance);

        var processed = await worker.ProcessPendingMessagesAsync(CancellationToken.None);

        processed.Should().Be(0);

        var pending = await outboxStore.GetPendingAsync(10);
        pending.Should().HaveCount(1);
        pending.First().RetryCount.Should().Be(1);
        pending.First().Error.Should().Contain("Simulated SMTP Server Outage");
    }
}
