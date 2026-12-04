# BACKUP STRATEGY & DATA PROTECTION POLICY
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Business Continuity Targets & Service Level Objectives

- **Recovery Point Objective (RPO)**: <= 15 minutes. In any disaster event, maximum acceptable data loss is 15 minutes of transactional history.
- **Recovery Time Objective (RTO)**: <= 60 minutes. Maximum permissible downtime to restore core circulation, catalog, and patron operations.
- **Data Retention Standard**: Full backups retained for 30 days locally and 365 days in off-site immutable archive storage (WORM storage).

---

## 2. Multi-Tiered SQL Server Backup Architecture

The relational database uses SQL Server's `FULL` recovery model, enabling continuous transaction log capturing and point-in-time restoration.

| Backup Type | Execution Frequency | Execution Window | Retention Period | Target Storage Location |
| :--- | :--- | :--- | :--- | :--- |
| **Full Backup** | Daily | 02:00 UTC (Off-peak) | 30 Days | Primary Backup Vault & Geo-Replicated Bucket |
| **Differential Backup** | Every 4 Hours | 06:00, 10:00, 14:00, 18:00, 22:00 UTC | 7 Days | Primary Backup Vault |
| **Transaction Log Backup** | Every 15 Minutes | Continuous 24/7 | 7 Days | Primary Backup Vault & Real-Time Sync |

### 2.1 Automated T-SQL Backup Script Template
```sql
-- Daily Full Backup with Checksum & Compression
BACKUP DATABASE [LMS_Production]
TO DISK = N'/var/opt/mssql/backups/LMS_Production_Full_$(ESCAPE_NONE(STRFTIME('%Y%m%d_%H%M%S', 'now'))).bak'
WITH CHECKSUM, COMPRESSION, STATS = 10;

-- Hourly Differential Backup
BACKUP DATABASE [LMS_Production]
TO DISK = N'/var/opt/mssql/backups/LMS_Production_Diff_$(ESCAPE_NONE(STRFTIME('%Y%m%d_%H%M%S', 'now'))).bak'
WITH DIFFERENTIAL, CHECKSUM, COMPRESSION, STATS = 10;

-- 15-Minute Transaction Log Backup
BACKUP LOG [LMS_Production]
TO DISK = N'/var/opt/mssql/backups/LMS_Production_Log_$(ESCAPE_NONE(STRFTIME('%Y%m%d_%H%M%S', 'now'))).trn'
WITH CHECKSUM, COMPRESSION, STATS = 10;
```

---

## 3. Object & Digital Resource Storage Backups

In addition to the relational database, user uploads, e-books, cover art, and digital assets stored in object storage (Azure Blob / AWS S3) must be protected:
1. **Soft Delete**: Object versioning and 30-day soft delete enabled on the storage container.
2. **Cross-Region Replication (CRR)**: All digital assets are replicated asynchronously to a secondary geographical region.
3. **Immutability (Object Lock)**: Regulatory digital assets and audit export archives are locked against modification or premature deletion.

---

## 4. Backup Encryption & Security Governance

1. **Encryption in Transit**: Backups transferred over TLS 1.3 to cloud storage endpoints.
2. **Encryption at Rest**: Backup files are encrypted using AES-256 with asymmetric key certificates managed outside the database server.
3. **Separation of Duties**: Operational staff cannot delete backups without multi-party approval.
4. **Access Control**: Backup storage directories are completely inaccessible from the public internet.
