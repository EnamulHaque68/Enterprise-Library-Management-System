# PRODUCTION DATABASE MIGRATION GUIDE
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Migration Philosophy & Safety Guardrails

In an enterprise multi-tenant environment, production database modifications carry severe operational consequences. The following rules are mandatory:
1. **Zero Destructive Operations**: `EnsureDeleted()`, `DROP TABLE`, `DROP DATABASE`, and truncation commands are strictly forbidden in production.
2. **Idempotent Migration Scripts**: Migrations must be applied using reviewed idempotent SQL scripts (`Production_Migration_Script.sql`) rather than uninspected runtime automations (`context.Database.Migrate()`).
3. **Pre-Migration Backup Verification**: A full database backup must be taken immediately before running schema changes.
4. **Mandatory User Approval Gate**: No production migration script may be executed without explicit authorization from the designated DBA / System Owner.

---

## 2. Pre-Migration Verification Checklist

Before applying any migration to production:
- [ ] Verify that target database connection string targets the intended environment.
- [ ] Verify that a full backup has completed successfully within the last 30 minutes.
- [ ] Inspect the generated migration script for any destructive DDL (`DROP COLUMN`, `ALTER COLUMN` type alterations).
- [ ] Verify that the migration script was applied and verified on the Staging database.
- [ ] Verify that `__EFMigrationsHistory` table is present and healthy on target database.
- [ ] Obtain explicit user approval and schedule migration during approved maintenance window.

---

## 3. Production Migration Script Inspection

The canonical production migration script is stored at:
`docs/Database/Migrations/Production_Migration_Script.sql`

Key safety features of this script:
1. **Idempotency Wrappers**: Every DDL operation is wrapped in:
   ```sql
   IF NOT EXISTS (
       SELECT * FROM [__EFMigrationsHistory]
       WHERE [MigrationId] = N'20261126074710_InitialCreate'
   )
   BEGIN
       ...
   END;
   ```
2. **Transactional Confinement**: Wrapped within `BEGIN TRANSACTION` and committed only upon complete success. Any error results in an immediate `ROLLBACK TRANSACTION`.
3. **Schema Isolation**: Explicitly creates all 16 business domain schemas (`audit`, `catalog`, `circulation`, `communication`, `digital`, `events`, `finance`, `identity`, `integrations`, `inventory`, `library`, `members`, `membership`, `platform`, `procurement`, `reservations`, `settings`) before table provisioning.

---

## 4. Controlled Execution Protocol

Execute the migration script using `sqlcmd` with transaction isolation and encrypted transport:
```bash
sqlcmd -S tcp:sql-lms-prod.database.windows.net,1433 \
       -d LMS_Production \
       -U lms_migration_user \
       -P "$MIGRATION_PASSWORD" \
       -N -C \
       -i "docs/Database/Migrations/Production_Migration_Script.sql" \
       -b -m-1
```
*(Flag `-b` instructs sqlcmd to abort immediately on error; `-N` enforces TLS encryption).*

---

## 5. Rollback & Emergency Contingency Procedure

If an unhandled error occurs during migration:
1. **Immediate Transaction Rollback**: The script's `BEGIN TRANSACTION` block automatically rolls back partial DDL execution.
2. **Restore Point-in-Time**: If data corruption or unintended schema lock occurs:
   - Initiate SQL Server Point-in-Time Restore (PITR) to timestamp `T_PRE_MIGRATION`.
   - Restore database to sandbox replica: `LMS_Production_Recovery`.
   - Validate consistency with `DBCC CHECKDB ('LMS_Production_Recovery')`.
   - Switch application connection string to verified replica.
3. **Post-Mortem**: Document defect in `docs/Testing/Defect-Register.md` and generate hotfix script.
