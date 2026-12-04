using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace LMS.Api.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var connectionId = Context.ConnectionId;
        var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context.User?.FindFirst("sub")?.Value
            ?? Context.User?.FindFirst("userId")?.Value;

        var tenantIdStr = Context.User?.FindFirst("tenant_id")?.Value
            ?? Context.User?.FindFirst("tenantId")?.Value
            ?? Context.User?.FindFirst("TenantId")?.Value;

        if (Guid.TryParse(userIdStr, out var userId))
        {
            await Groups.AddToGroupAsync(connectionId, $"user_{userId}");
            _logger.LogInformation("SignalR client {ConnectionId} joined user group user_{UserId}", connectionId, userId);
        }

        if (Guid.TryParse(tenantIdStr, out var tenantId) && tenantId != Guid.Empty)
        {
            await Groups.AddToGroupAsync(connectionId, $"tenant_{tenantId}");
            _logger.LogInformation("SignalR client {ConnectionId} joined tenant group tenant_{TenantId}", connectionId, tenantId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("SignalR client {ConnectionId} disconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
