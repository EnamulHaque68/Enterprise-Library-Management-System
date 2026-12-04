using LMS.BuildingBlocks.Common.Pagination;

namespace LMS.BuildingBlocks.Contracts.Communication;

public interface INotificationService
{
    Task<PagedList<NotificationDto>> GetNotificationsAsync(NotificationFilterRequest request, CancellationToken cancellationToken = default);
    Task<NotificationDto?> GetNotificationByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default);
    Task<NotificationDto> DispatchTemplateNotificationAsync(DispatchNotificationRequest request, CancellationToken cancellationToken = default);
    Task<bool> RetryNotificationAsync(Guid id, CancellationToken cancellationToken = default);
    Task<NotificationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);

    // Preferences
    Task<IReadOnlyCollection<NotificationPreferenceDto>> GetUserPreferencesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> UpdateUserPreferencesAsync(Guid userId, BatchUpdatePreferencesRequest request, CancellationToken cancellationToken = default);

    // Templates
    Task<IReadOnlyCollection<NotificationTemplateDto>> GetTemplatesAsync(CancellationToken cancellationToken = default);
    Task<NotificationTemplateDto?> GetTemplateByCodeAsync(string templateCode, CancellationToken cancellationToken = default);
    Task<NotificationTemplateDto> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default);
    Task<NotificationTemplateDto?> UpdateTemplateAsync(Guid id, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken = default);
}
