# SignalR Real-Time Communication Architecture

## 1. Real-Time Hubs & Responsibilities

The system exposes ASP.NET Core SignalR hubs to push instantaneous updates to connected web clients:
- **`CirculationHub` (`/hubs/circulation`)**: Real-time barcode scan confirmations, instant hold notifications, and desk transaction events.
- **`NotificationHub` (`/hubs/notifications`)**: Live notification badge counters and in-app patron alerts.

---

## 2. Multi-Tenant Group Isolation

To strictly eliminate cross-tenant data leaks over WebSockets:
- When a client connects, the SignalR connection pipeline extracts `tenant_id`, `user_id`, and `branch_id` from the validated JWT token.
- The client connection is added **exclusively** to the following authorized groups:
  1. `tenant_{tenantId}`: Institution-wide administrative announcements.
  2. `branch_{tenantId}_{branchId}`: Branch-specific circulation desk updates.
  3. `user_{tenantId}_{userId}`: Personal patron notifications (e.g. hold ready for pickup).

```csharp
public class CirculationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var tenantId = Context.User?.FindFirst("tenant_id")?.Value;
        var branchId = Context.User?.FindFirst("branch_id")?.Value;
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!string.IsNullOrEmpty(tenantId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant_{tenantId}");
            
            if (!string.IsNullOrEmpty(branchId))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"branch_{tenantId}_{branchId}");
                
            if (!string.IsNullOrEmpty(userId))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{tenantId}_{userId}");
        }

        await base.OnConnectedAsync();
    }
}
```

### Invariant:
A user belonging to Tenant A can never join or receive messages from `tenant_{tenantB}` groups.
