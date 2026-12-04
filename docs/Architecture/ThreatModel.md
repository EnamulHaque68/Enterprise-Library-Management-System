# Security Threat Model (STRIDE)

## 1. STRIDE Threat Model Assessment

This threat model identifies high-risk scenarios and documents their mitigations and verification procedures:

| Threat ID | STRIDE Category | Threat Scenario | Entry Point | Impact | Likelihood | Mitigation Strategy | Verification Method |
| :--- | :--- | :--- | :--- | :---: | :---: | :--- | :--- |
| **THREAT-01** | **Information Disclosure** | Cross-tenant catalog or member data leakage via manipulated query parameter | REST API endpoints | Critical | Low | EF Core Global Query Filters automatically inject `WHERE TenantId = @currentTenantId`. Client `TenantId` inputs are ignored. | Automated Security Test: Tenant A attempts GET on Tenant B ID -> returns 404/403. |
| **THREAT-02** | **Elevation of Privilege** | Librarian grants themselves Administrator role | User/Role APIs | High | Low | Server-side `PrivilegeEscalationGuard` prevents assigning roles higher than the caller's rank (BR-019). | Security Test: Librarian invokes `AssignRoleCommand` with Admin role -> returns HTTP 403. |
| **THREAT-03** | **Tampering** | Concurrent book issue requests create duplicate active loans for the same physical copy | Circulation Desk API | High | Medium | Optimistic concurrency tokens (`RowVersion`) on `BookCopy` + filtered unique index `WHERE Status IN ('Active', 'Overdue')`. | Multi-threaded stress test (10 parallel issue commands on 1 copy -> exactly 1 succeeds). |
| **THREAT-04** | **Information Disclosure** | Public OPAC endpoint leaks borrower names or loan history | `/api/v1/opac/*` | Critical | Low | OPAC endpoints use dedicated read models projecting only bibliographic and copy availability counts. Zero member fields mapped. | Automated OPAC test: Asserts member data fields are completely absent in OPAC payloads. |
| **THREAT-05** | **Tampering** | Unauthorized fine waiver or balance reduction | Finance APIs | High | Low | Privileged permission `Fines.Adjust` required; mandatory reason string; immutable entry written to `audit.AuditLogs`. | API Test: Request without `Fines.Adjust` permission returns HTTP 403; audit record verified. |
| **THREAT-06** | **Spoofing** | Replay of intercepted refresh token after user logout | Auth API | High | Low | Refresh token rotation with family revocation: reusing a revoked token immediately invalidates all active tokens. | Security Test: Submit previously rotated refresh token -> asserts all user sessions revoked. |
| **THREAT-07** | **Denial of Service** | Rapid brute-force attacks on login or public search | Auth / OPAC APIs | Medium | Medium | IP and tenant rate limiting via ASP.NET Core RateLimiter (5 req/min on login, 100 req/min on OPAC). | Load test submitting 20 requests in 1 second -> returns HTTP 429 Too Many Requests. |
| **THREAT-08** | **Information Disclosure** | Cross-tenant data leakage in background scheduled jobs | Background Worker | High | Low | `LMS.Worker` jobs explicitly create scoped `ITenantContext` for each active tenant and iterate sequentially or in isolated queues. | Integration Test: Worker job runs across multiple tenants; records written only to matching TenantId. |
