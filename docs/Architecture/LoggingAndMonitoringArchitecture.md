# Logging, Audit & Monitoring Architecture

## 1. Separation of Concerns: Application vs. Audit Logs

The architecture strictly distinguishes technical diagnostics from business audit records:

| Log Type | Storage Target | Retention | Purpose & Content | Security & Access |
| :--- | :--- | :--- | :--- | :--- |
| **Application Logs** | Serilog -> Rolling Files / Seq / OpenSearch | 30–90 Days | Technical diagnostics, unhandled exceptions, query latency, debug traces. | DevOps / Developers; sensitive credentials redacted. |
| **Business Audit Logs** | Microsoft SQL Server (`audit.AuditLogs`) | 3–7 Years | Accountable ledger of who changed what, when, and why (financial waivers, status updates, permission edits). | Immutable; restricted to authorized Administrators. Zero update/delete allowed. |
| **Security Logs** | `identity.LoginAudits` | 1 Year | Failed login attempts, lockouts, password resets, token revocations. | Security Officers / Platform Admins. |

---

## 2. Structured Logging Standards (Serilog)

Every log entry is enriched with contextual metadata:
```json
{
  "@t": "2026-11-26T11:25:30.142Z",
  "@l": "Information",
  "@mt": "Book issued successfully. CopyId: {CopyId}, MemberId: {MemberId}, DueAt: {DueAt}",
  "CopyId": "01934f8e-7112-789a-bc01-923481230192",
  "MemberId": "01934f8e-8812-789a-bc01-923481230193",
  "DueAt": "2026-12-10T11:25:30Z",
  "TenantId": "01934f8e-0000-0000-0000-000000000001",
  "UserId": "usr-staff-492",
  "BranchId": "br-central",
  "CorrelationId": "c6238b14-0418-45ec-9df2-47515eec5648",
  "SourceContext": "LMS.Modules.Circulation.Application.IssueBookCommandHandler"
}
```

---

## 3. Health Checks & Observability Probes

The application registers ASP.NET Core Health Checks exposing standard Kubernetes-compatible endpoints:
- **Liveness Probe (`GET /health/live`)**: Returns HTTP 200 if the Web API process is responsive.
- **Readiness Probe (`GET /health/ready`)**: Verifies connectivity to:
  1. SQL Server database (`SELECT 1`).
  2. Redis distributed cache (PING).
  3. Outbox worker heartbeat.
  *Returns HTTP 200 OK only if all dependencies are healthy; returns HTTP 503 Service Unavailable otherwise.*
