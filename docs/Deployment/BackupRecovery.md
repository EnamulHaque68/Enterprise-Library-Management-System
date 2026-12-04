# Backup, Disaster Recovery & High Availability

## 1. Business Continuity Targets

- **Recovery Point Objective (RPO)**: <= 15 minutes (Maximum acceptable data loss in catastrophic outage).
- **Recovery Time Objective (RTO)**: <= 60 minutes (Maximum acceptable downtime for service restoration).

---

## 2. SQL Server Backup Strategy

1. **Full Backups**:
   - Automated nightly full backup at 02:00 UTC during off-peak hours.
   - Retained for 30 days locally and geo-replicated to secondary object storage.
2. **Differential Backups**:
   - Automated every 4 hours throughout the day.
3. **Transaction Log Backups**:
   - Automated every 15 minutes to satisfy the <= 15 minute RPO.
4. **Point-in-Time Restore (PITR)**:
   - Full recovery model enabled on SQL Server database to support restoration to any exact second within the retention window.

---

## 3. Disaster Recovery Procedures & Drills

1. **Scheduled Restore Testing**:
   - Monthly automated restore drill restoring the latest full backup + diff + log into a sandboxed test environment to verify database integrity (`DBCC CHECKDB`).
2. **Failover Protocol**:
   - In the event of primary database cluster failure, automated health probes alert DevOps and initiate seamless connection redirect to the synchronized secondary replica.

