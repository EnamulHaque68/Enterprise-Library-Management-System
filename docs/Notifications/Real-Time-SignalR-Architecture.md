# Real-Time SignalR Architecture
## Module M13: Notification, SignalR & Background Worker

### 1. Architectural Design & WebSocket Protocol
The real-time notification engine utilizes ASP.NET Core SignalR mapped to the endpoint `/hubs/notifications`. It establishes full-duplex persistent WebSocket connections between connected client browsers and the backend cluster.

```mermaid
sequenceDiagram
    autonumber
    actor User as User / Librarian Browser
    participant Gateway as ASP.NET Core API Gateway
    participant Hub as NotificationHub (/hubs/notifications)
    participant Notifier as SignalrRealtimeNotifier
    participant Service as NotificationService

    User->>Gateway: WebSocket Handshake (/hubs/notifications?access_token=JWT)
    Gateway->>Hub: Authenticate & Validate Claims
    Hub->>Hub: Add to Group 'user_{UserId}'
    Hub->>Hub: Add to Group 'tenant_{TenantId}'
    Hub-->>User: Connection Established (Handshake Ack 0x1e)
    Service->>Notifier: SendToUserAsync(userId, "ReceiveNotification", dto)
    Notifier->>Hub: Dispatch to Group 'user_{UserId}'
    Hub-->>User: Push ReceiveNotification Event
    Service->>Notifier: SendToUserAsync(userId, "UpdateUnreadCount", count)
    Notifier->>Hub: Dispatch to Group 'user_{UserId}'
    Hub-->>User: Push UpdateUnreadCount Event
```

### 2. JWT Authentication in WebSockets
Standard browser WebSocket APIs do not support setting arbitrary HTTP request headers during the handshake. To ensure secure authentication:
1. The client Angular service appends the JWT bearer token as a query parameter:
   `GET /hubs/notifications?access_token=<JWT_TOKEN>`
2. The ASP.NET Core `JwtBearerEvents.OnMessageReceived` interceptor inspects inbound requests matching `/hubs/*` and assigns `context.Token = context.Request.Query["access_token"]`.
3. The `NotificationHub` requires the `[Authorize]` attribute, ensuring unauthenticated connections are rejected immediately with HTTP 401 Unauthorized.

### 3. Strict Multi-Tenant and User Group Isolation
To guarantee complete isolation across tenants and individual patrons:
- When `OnConnectedAsync()` executes, the hub extracts `ClaimTypes.NameIdentifier` (or `sub` / `userId`) and `tenant_id` from `Context.User`.
- The connection is added to the user-specific channel `user_{UserId}`.
- The connection is added to the tenant-specific broadcast channel `tenant_{TenantId}`.
- Cross-tenant broadcasts are strictly impossible: messages are targeted solely to verified group names matching the verified claims.

### 4. Client Notification Events
- `ReceiveNotification(NotificationDto notification)`: Pushes a newly created notification directly to the user's active session.
- `UpdateUnreadCount(int unreadCount)`: Dynamically synchronizes the topbar bell unread badge without requiring client-side polling.
