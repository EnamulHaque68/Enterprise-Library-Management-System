# MONITORING, LOGGING & OBSERVABILITY GUIDE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Observability Architecture & Standards

The LMS observability stack is built on three pillars:
1. **Structured Logging**: Serilog with JSON formatting, enriched with `TenantId`, `UserId`, `CorrelationId`, and `MachineName`.
2. **Distributed Tracing**: OpenTelemetry instrumentation across HTTP requests, EF Core SQL queries, Redis cache calls, and SignalR hub events.
3. **Health Probes**: ASP.NET Core Health Checks exposing standard endpoints for container orchestrators (Kubernetes / Docker) and uptime monitors.

---

## 2. Health Check Probes Configuration

| Probe Endpoint | Purpose | Validation Checks | Success Condition | Target Check Interval |
| :--- | :--- | :--- | :--- | :--- |
| `/health/live` | Liveness Probe | Process responsiveness, memory safety | HTTP 200 OK | Every 10 seconds |
| `/health/ready` | Readiness Probe | SQL Server connection, Redis cache, Object storage | HTTP 200 OK | Every 30 seconds |

### 2.1 Security Guardrail for Health Endpoints
- In production, health probes return concise status envelopes (`{"status":"Healthy"}`) without leaking database connection strings, internal server hostnames, or schema details.

---

## 3. Structured Logging & PII Masking Standards

- **Log Level Governance**:
  - `Production`: `Information` for LMS domains, `Warning` for Microsoft.AspNetCore and EF Core.
  - `Staging`: `Debug` for LMS domains, `Information` for frameworks.
- **Correlation ID Tracking**: Every HTTP request receives an `X-Correlation-ID` header. If absent, `CorrelationIdMiddleware` generates a new GUID. This ID is propagated across all log entries and frontend API calls.
- **Sensitive Credential Scrubbing**: As verified in Phase 25, sensitive fields (`password`, `token`, `secret`, `creditcard`) are automatically intercepted and replaced with `***REDACTED***`.

---

## 4. Key Performance Indicators (KPIs) & Alerting Rules

| Metric Name | Warning Threshold | Critical Threshold | Automated Action |
| :--- | :---: | :---: | :--- |
| **API Response Latency (p95)** | > 500 ms | > 1500 ms | Scale up container replicas; alert DevOps |
| **HTTP 5xx Error Rate** | > 1.0% of requests | > 5.0% of requests | PagerDuty Sev-2 alert; capture error logs |
| **SQL Server CPU Utilization** | > 75% for 5 min | > 90% for 2 min | Identify slow queries; alert DBA |
| **Database Connection Pool** | > 80% capacity | > 95% capacity | Recycle inactive connections; scale pool |
| **Outbox Processing Backlog** | > 100 pending jobs | > 500 pending jobs | Scale background worker instances |
| **Disk Storage Utilization** | > 80% capacity | > 90% capacity | Auto-grow volume; trigger cleanup alert |
