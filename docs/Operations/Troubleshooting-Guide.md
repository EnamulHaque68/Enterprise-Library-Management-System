# PRODUCTION TROUBLESHOOTING & DIAGNOSTIC GUIDE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Quick Diagnostic Triage Playbook

When an operational alert fires, execute these triage steps immediately:
```bash
# 1. Check Backend Container Status & Resource Consumption
docker stats --no-stream lms-api-prod

# 2. Inspect Recent Application Exception Logs
docker logs --tail 100 --since 15m lms-api-prod | grep -i "error\|exception"

# 3. Test Health Endpoints
curl -iv http://localhost:8080/health/live
curl -iv http://localhost:8080/health/ready

# 4. Check Active SQL Server Connections and Blocking Locks
sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -Q "
SELECT session_id, status, blocking_session_id, wait_type, wait_time 
FROM sys.dm_exec_requests WHERE blocking_session_id <> 0;"
```

---

## 2. Common Operational Issues & Remediation Matrix

| Symptom / Error | Probable Root Cause | Verification Command | Remediation Action |
| :--- | :--- | :--- | :--- |
| **502 Bad Gateway / 504 Timeout** | Backend API container crashed, deadlocked, or OOM killed. | `docker inspect lms-api-prod --format '{{.State.Status}}'` | Restart container; check memory ceiling; allocate additional RAM. |
| **"Tenant context could not be resolved" (400)** | Inbound request missing `X-Tenant-ID` header, host mapping missing, or tenant inactive. | `curl -H "X-Tenant-ID: {id}" ...` | Verify frontend passes header; verify tenant exists in `platform.Tenants` with `Status = 'Active'`. |
| **SQL Timeout / Connection Pool Exhaustion** | Unclosed connections, slow long-running report query, or blocking transaction lock. | Query `sys.dm_os_waiting_tasks` for lock contention. | Kill blocking PID; verify Linq `.AsNoTracking()` on heavy report queries; increase connection pool max size. |
| **SignalR Reconnect Loop / WebSocket Failure** | Reverse proxy buffer sizes too small or WebSocket upgrade header missing. | Inspect browser DevTools WS network tab for 400 status. | Configure Nginx `proxy_set_header Upgrade $http_upgrade; proxy_set_header Connection "upgrade";`. |
| **Delayed Notifications / Outbox Lag** | Background worker thread crashed or database lock on `JobExecutionLogs`. | Query `SELECT COUNT(*) FROM communication.NotificationRecords WHERE Status = 'Queued';` | Restart background worker; inspect outbox exception logs; scale out worker threads. |
| **401 Unauthorized Loop on Frontend** | JWT expired, refresh token revoked, or token family replay attack triggered. | Inspect response body: `{"error": "TokenExpired"}`. | Frontend interceptor must invoke `/api/auth/refresh`; if revoked, redirect user to clean `/login`. |
| **File Upload Rejection (413 / 400)** | Upload exceeds max file size limit (100MB) or invalid MIME / magic byte check failed. | Check file size and extension vs magic bytes. | Verify file format matches `.pdf`, `.epub`, `.jpg`, `.png`; verify reverse proxy `client_max_body_size 100M;`. |

---

## 3. Database Diagnostic Queries

### 3.1 Identify Long-Running or High-CPU Queries
```sql
SELECT TOP 10 
    qs.total_elapsed_time / qs.execution_count / 1000 AS [AvgElapsedMs],
    qs.execution_count,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1, 
        ((CASE qs.statement_end_offset WHEN -1 THEN DATALENGTH(qt.text) 
          ELSE qs.statement_end_offset END - qs.statement_start_offset)/2) + 1) AS [QueryText]
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
ORDER BY [AvgElapsedMs] DESC;
```

### 3.2 Clear Deadlocks and Orphaned Locks
```sql
-- Find blocked sessions
SELECT 
    r.session_id AS [BlockedSession],
    r.blocking_session_id AS [BlockingSession],
    t.text AS [BlockedQuery]
FROM sys.dm_exec_requests r
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) t
WHERE r.blocking_session_id <> 0;

-- Kill blocking session if safe
-- KILL <BlockingSessionId>;
```
