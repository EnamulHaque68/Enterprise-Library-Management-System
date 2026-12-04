using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Communication;

namespace LMS.UnitTests.Events;

public class FakeNotificationService : INotificationService
{
    public List<CreateNotificationRequest> CreatedNotifications { get; } = new();

    public Task<PagedList<NotificationDto>> GetNotificationsAsync(NotificationFilterRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PagedList<NotificationDto>(new List<NotificationDto>(), 0, 1, 10));
    }

    public Task<NotificationDto?> GetNotificationByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult<NotificationDto?>(null);

    public Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult(0);

    public Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult(0);

    public Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default)
    {
        CreatedNotifications.Add(request);
        return Task.FromResult(new NotificationDto
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Type = request.Type,
            Channel = request.Channel,
            Subject = request.Subject,
            Body = request.Body,
            Status = "Sent",
            CreatedAtUtc = DateTime.UtcNow
        });
    }

    public Task<NotificationDto> DispatchTemplateNotificationAsync(DispatchNotificationRequest request, CancellationToken cancellationToken = default)
        => Task.FromResult(new NotificationDto());

    public Task<bool> RetryNotificationAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task<NotificationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new NotificationSummaryDto());

    public Task<IReadOnlyCollection<NotificationPreferenceDto>> GetUserPreferencesAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyCollection<NotificationPreferenceDto>>(Array.Empty<NotificationPreferenceDto>());

    public Task<bool> UpdateUserPreferencesAsync(Guid userId, BatchUpdatePreferencesRequest request, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task<IReadOnlyCollection<NotificationTemplateDto>> GetTemplatesAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyCollection<NotificationTemplateDto>>(Array.Empty<NotificationTemplateDto>());

    public Task<NotificationTemplateDto?> GetTemplateByCodeAsync(string templateCode, CancellationToken cancellationToken = default)
        => Task.FromResult<NotificationTemplateDto?>(null);

    public Task<NotificationTemplateDto> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
        => Task.FromResult(new NotificationTemplateDto());

    public Task<NotificationTemplateDto?> UpdateTemplateAsync(Guid id, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
        => Task.FromResult<NotificationTemplateDto?>(null);

    public Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(true);
}
