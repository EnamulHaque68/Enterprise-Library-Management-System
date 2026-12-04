# DISASTER RECOVERY PLAN (DRP)
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Disaster Recovery Objectives & Classification

- **RPO (Recovery Point Objective)**: <= 15 minutes (Maximum permissible data loss).
- **RTO (Recovery Time Objective)**: <= 60 minutes (Maximum permissible operational downtime).

### Incident Severity Tiers

| Severity | Description | Target Response | Target Resolution |
| :---: | :--- | :---: | :---: |
| **SEV-1 (Critical)** | Complete system outage, data loss, cross-tenant security breach, database offline. | 5 minutes | < 60 minutes |
| **SEV-2 (High)** | Major functional module unavailable (e.g. Circulation or Authentication down). | 15 minutes | < 2 hours |
| **SEV-3 (Medium)** | Non-blocking degradation (e.g. analytical reports slow, background jobs delayed). | 1 hour | < 8 hours |
| **SEV-4 (Low)** | Minor cosmetic or documentation discrepancy. | 24 hours | Next release |

---

## 2. Disaster Recovery Scenarios & Action Runbooks

### Scenario A: Primary SQL Server Database Outage
1. **Detection**: Automated health probes (`/health/ready`) return `503 Service Unavailable`.
2. **Immediate Action**:
   - Verify if primary node is responding. If hardware failure, initiate automated failover to Always-On Synchronous Replica.
   - Update connection string DNS alias (`sql-prod.yourdomain.com`) to secondary replica IP if manual failover is required.
   - If database is corrupted, execute Point-in-Time Restore (`docs/Operations/Restore-Procedure.md`) to timestamp immediately preceding corruption.
3. **Verification**: Execute `curl -f https://api.yourdomain.com/health/ready` to verify healthy status code `200`.

### Scenario B: Application API Container Pool Outage
1. **Detection**: Ingress gateway returns `502 Bad Gateway` or `504 Gateway Timeout`.
2. **Immediate Action**:
   - Inspect container crash logs: `docker logs lms-api-prod` or `kubectl logs -l app=lms-api`.
   - If memory exhaustion or deadlock, restart container service with increased resource limits.
   - If bad release was deployed, invoke CI/CD automated rollback to previous release tag.
3. **Verification**: Verify `/health/live` returns HTTP 200 within 30 seconds.

### Scenario C: Complete Regional Cloud Outage (Multi-Region Failover)
1. **Detection**: Cloud provider reports major datacenter power loss or network partition.
2. **Immediate Action**:
   - Update Cloudflare / Azure Front Door routing to point to Secondary Region API ingress.
   - Promote asynchronous secondary database replica in Region 2 to Primary (Read/Write).
   - Switch application storage provider connection strings to Secondary Geo-Replicated storage account.
3. **Verification**: Perform full smoke test across all 25 modules in Secondary Region.

### Scenario D: Credential Compromise or Ransomware Incident
1. **Immediate Action**:
   - Sever external internet ingress at WAF level; isolate application containers.
   - Revoke all active JWT tokens by changing `Jwt__SigningKey` in Secrets Vault (invalidating all sessions).
   - Rotate database master passwords, storage keys, and Redis credentials.
   - Re-deploy pristine container images from verified container registry.
   - Verify data integrity with `DBCC CHECKDB`.

### Scenario E: Accidental Mass Data Deletion (Tenant Recovery)
1. **Requirement**: A tenant accidentally deletes all branch books or copies.
2. **Action**:
   - Do NOT restore over live production.
   - Restore latest point-in-time backup into staging database: `LMS_Staging_Recovery`.
   - Export deleted tenant records filtered by `TenantId = @TenantId`.
   - Re-insert recovered records into production database using transactional script.
   - Verify tenant integrity and recalculate inventory summaries.

---

## 3. Communication Protocols & Post-Mortem Standard
1. **Status Page Updates**: Incident status posted to public status page within 15 minutes of Sev-1 confirmation.
2. **Stakeholder Briefings**: Executive notifications sent hourly during Sev-1 events.
3. **Blameless Post-Mortem**: Within 48 hours of resolution, publish RCA (Root Cause Analysis) detailing timeline, root cause, impact, corrective actions, and preventative improvements.
