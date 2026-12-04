# DATABASE DEPLOYMENT GUIDE (MICROSOFT SQL SERVER)
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Production Database Requirements & Specifications

- **Database Engine**: Microsoft SQL Server 2022 (Standard / Enterprise) or Azure SQL Database (General Purpose / Business Critical).
- **Default Collation**: `SQL_Latin1_General_CP1_CI_AS` (Case-Insensitive, Accent-Sensitive).
- **Recovery Model**: `FULL` (Enables point-in-time recovery with transaction log backups).
- **Encryption at Rest**: Transparent Data Encryption (TDE) with customer-managed keys (CMK) or platform keys.
- **Connection Security**: TLS 1.2+ enforced. Connection strings declare `Encrypt=True;TrustServerCertificate=False;`.

---

## 2. Principle of Least Privilege Database Users

To protect production data, database accounts must be partitioned into two distinct roles:

### 2.1 Schema Migration User (`lms_migration_user`)
- Used exclusively by CI/CD pipelines during scheduled maintenance windows to apply DDL migrations.
- Permissions: `db_ddladmin`, `db_datareader`, `db_datawriter`.

### 2.2 Runtime Application User (`lms_app_user`)
- Used by the ASP.NET Core API during standard production runtime.
- Prohibited from executing DDL (`DROP`, `ALTER`, `TRUNCATE`).
- Permissions: `db_datareader`, `db_datawriter`, `EXECUTE` on schema functions.

```sql
-- Create App User and Assign Restricted Permissions
CREATE USER lms_app_user FOR LOGIN lms_app_login;
ALTER ROLE db_datareader ADD MEMBER lms_app_user;
ALTER ROLE db_datawriter ADD MEMBER lms_app_user;
DENY ALTER TO lms_app_user;
```

---

## 3. High Availability (HA) & Disaster Recovery (DR) Topology

In enterprise production deployments, Microsoft SQL Server Always-On Availability Groups (AG) provide zero-data-loss synchronous replication across multiple availability zones:
1. **Primary Replica (Read/Write)**: Handles all transactional traffic from the API application pool.
2. **Synchronous Secondary Replica (Zone 2)**: Provides automatic failover with zero RPO.
3. **Asynchronous Secondary Replica (Region 2)**: Offsite geographical replica for disaster recovery (RPO <= 15 minutes).
4. **Read-Only Routing**: Reporting queries (Module M21) and analytical exports can be routed to readable secondary replicas (`ApplicationIntent=ReadOnly`).

---

## 4. Performance Tuning & Index Governance

- **Automatic Plan Correction**: Enable `ALTER DATABASE CURRENT SET AUTOMATIC_TUNING (FORCE_LAST_GOOD_PLAN = ON);`.
- **Query Store**: Enable Query Store to monitor query execution regressions:
  ```sql
  ALTER DATABASE CURRENT SET QUERY_STORE = ON (OPERATION_MODE = READ_WRITE);
  ```
- **Compound Multi-Tenant Indexes**: Confirm existence of vital composite indexes on all high-traffic tables:
  - `(TenantId, Barcode)` on `inventory.BookCopies`
  - `(TenantId, MembershipNumber)` on `members.Members`
  - `(TenantId, Status)` on `circulation.Loans`
  - `(TenantId, CreatedAtUtc)` on `audit.AuditLogs`
