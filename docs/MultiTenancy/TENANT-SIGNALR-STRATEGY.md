# Multi-Tenant SignalR & Real-Time Communication Strategy

## 1. Architectural Strategy

The Enterprise Library Management System uses SignalR hubs for real-time notifications (e.g., circulation alerts, hold queue position changes, book return confirmations, and stocktake live updates).

In a multi-tenant environment, real-time broadcasts must never cross institutional boundaries. A notification intended for a librarian at Oxford must never appear in the dashboard of a librarian at Cambridge.

---

## 2. Hub Tenant Resolution

SignalR connections resolve tenant identity during the initial WebSocket / HTTP handshake:
- **WebSocket Handshake**: Resolves tenant from the query string (`?access_token=...` containing JWT `tenant_id` claim) or request headers (`X-Tenant-Id`).
- **Connection Context**: Upon connection, `OnConnectedAsync` reads `ITenantContext.TenantId` and automatically assigns the connection to a tenant-specific SignalR group:
  ```csharp
  public override async Task OnConnectedAsync()
  {
      var tenantId = _tenantContext.TenantId;
      if (tenantId.HasValue)
      {
          await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant:{tenantId.Value}");
      }
      await base.OnConnectedAsync();
  }
  ```

---

## 3. Targeted Broadcast Primitives

The system enforces tenant-scoped real-time messaging methods:

- **All Users in Tenant**:
  ```csharp
  await Clients.Group($"tenant:{tenantId}").SendAsync("ReceiveAlert", payload);
  ```
- **Specific Role in Tenant**:
  ```csharp
  await Clients.Group($"tenant:{tenantId}:librarians").SendAsync("HoldPlaced", holdInfo);
  ```
- **Specific Member in Tenant**:
  ```csharp
  await Clients.User(memberUserId).SendAsync("LoanDueReminder", reminderDetails);
  ```

Direct calls to `Clients.All` are prohibited to eliminate accidental cross-tenant broadcasts.
