# Notification Troubleshooting and Poison Queue Runbook
## Module M13: Notification, SignalR & Background Worker

### 1. Incident: Outbox Worker Stalled or Backlogged
**Symptoms**: Pending outbox message count increases without decreasing; notifications are delayed.
**Diagnostic Steps**:
1. Check worker logs for `OutboxProcessorWorker` health:
   ```powershell
   Get-Content app.log | Select-String "Outbox Processor Worker"
   ```
2. Verify pending count in SQL Server:
   ```sql
   SELECT COUNT(*), MIN(OccurredOnUtc) FROM messaging.OutboxMessages WHERE ProcessedOnUtc IS NULL;
   ```
3. Check for poison messages with `RetryCount >= 5`:
   ```sql
   SELECT Id, Type, RetryCount, Error FROM messaging.OutboxMessages WHERE ProcessedOnUtc IS NULL AND RetryCount >= 5;
   ```

### 2. Incident: Email Delivery Failures
**Symptoms**: Notification records show `Status = 'Failed'` with error messages.
**Mitigation**:
1. In development / testing environments, simulated email delivery logs messages to console. Verify log sink configuration.
2. In production SMTP environments, check outbound port 587/465 connectivity and credentials.
3. Trigger manual retry for failed records:
   ```http
   POST /api/v1/notifications/{id}/retry
   Authorization: Bearer <token>
   ```

### 3. Incident: SignalR WebSocket Connection Dropping
**Symptoms**: Angular UI displays `🔴 Offline / Polling` in the Notification Center; live unread badge does not update immediately.
**Mitigation**:
1. Check browser console for WebSocket handshake errors (e.g., HTTP 401 Unauthorized due to expired JWT token).
2. Ensure reverse proxies (NGINX / IIS / Cloudflare) have WebSocket upgrade headers enabled:
   ```nginx
   proxy_set_header Upgrade $http_upgrade;
   proxy_set_header Connection "upgrade";
   ```
3. The Angular client automatically schedules exponential reconnection every 5 seconds once token validity is refreshed.
