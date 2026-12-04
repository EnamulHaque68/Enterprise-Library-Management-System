# Notification Monitoring and Metrics Guide
## Module M13: Notification, SignalR & Background Worker

### 1. Key Performance Indicators (KPIs)
To ensure optimal performance and operational transparency, the notification subsystem exposes core operational metrics:
- **Notification Throughput**: Total notifications generated per minute across In-App and Email.
- **Delivery Latency**: Time elapsed from event generation in Outbox to delivery completion in milliseconds.
- **Unread Ratio**: Percentage of in-app notifications currently unread by patrons.
- **Retry & Poison Rate**: Ratio of failed message attempts to total processed messages.

### 2. Subsystem Health Checks
The LMS health check framework exposes endpoints:
- `GET /health/live`: Verifies the Web API host process is alive.
- `GET /health/ready`: Verifies database connectivity, Outbox store accessibility, and SignalR hub readiness.

### 3. Summary Metrics Endpoint
The REST endpoint `GET /api/v1/notifications/summary` provides real-time counts:
```json
{
  "totalCount": 1420,
  "unreadCount": 38,
  "pendingCount": 0,
  "sentCount": 1418,
  "failedCount": 2
}
```

### 4. Alert Thresholds
| Metric | Warning Threshold | Critical Threshold | Action |
|---|---|---|---|
| Outbox Pending Backlog | > 100 messages | > 500 messages | Scale background worker instances |
| Outbox Poison Messages | > 0 messages | > 10 messages | Inspect poison queue runbook |
| Delivery Failure Rate | > 2% | > 5% | Check email gateway and provider quotas |
| WebSocket Disconnect Rate | > 5% | > 15% | Inspect proxy WebSocket timeouts |
