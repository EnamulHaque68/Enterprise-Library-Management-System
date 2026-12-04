using LMS.BuildingBlocks.Contracts.Communication;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace LMS.Api.Hubs;

public class SignalrRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<SignalrRealtimeNotifier> _logger;

    public SignalrRealtimeNotifier(IHubContext<NotificationHub> hubContext, ILogger<SignalrRealtimeNotifier> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task SendToUserAsync(Guid userId, string method, object arg, CancellationToken cancellationToken = default)
    {
        try
        {
            var groupName = $"user_{userId}";
            await _hubContext.Clients.Group(groupName).SendAsync(method, arg, cancellationToken);
            _logger.LogDebug("Realtime notification sent to user group {GroupName} via method {Method}", groupName, method);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to broadcast real-time notification to user {UserId}", userId);
        }
    }

    public async Task SendToTenantAsync(Guid tenantId, string method, object arg, CancellationToken cancellationToken = default)
    {
        try
        {
            var groupName = $"tenant_{tenantId}";
            await _hubContext.Clients.Group(groupName).SendAsync(method, arg, cancellationToken);
            _logger.LogDebug("Realtime notification sent to tenant group {GroupName} via method {Method}", groupName, method);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to broadcast real-time notification to tenant {TenantId}", tenantId);
        }
    }
}
