# Tenant Relationship & Foreign Key Integrity

## 1. The Cross-Tenant Reference Vulnerability

In a multi-tenant shared-schema database, an insidious data corruption vector occurs when an entity belonging to Tenant A establishes a foreign key relationship to an entity belonging to Tenant B (e.g., a Member from Stanford borrowing a Book Copy belonging to Harvard). 

Such invalid relationships corrupt reporting, break audit compliance, and can leak bibliographic or patron records during navigation property loading (`.Include()`).

---

## 2. Integrity Enforcements

### 1. Database-Level Composite Indexes
Where appropriate, composite unique indexes enforce uniqueness within the tenant scope:
```sql
CREATE UNIQUE INDEX [UX_Categories_Tenant_Code] 
ON [catalog].[Categories] ([TenantId], [Code]) 
WHERE [IsDeleted] = 0;
```

### 2. Save-Time Navigation Verification
When complex navigation graphs are attached to `LmsDbContext`, EF Core change tracking inspects associated dependent entities:
- Every referenced entity must either be:
  1. A global platform entity (e.g., `Platform.Tenant`, `Platform.Subscription`)
  2. A reference/lookup entity with `TenantId == Guid.Empty` (e.g. system classifications)
  3. A tenant entity whose `TenantId` matches `CurrentTenantId`.

### 3. Application Domain Services
Command handlers in the Application layer validate foreign key references against tenant-scoped query repositories before instantiating relationships. Because repositories execute queries through `LmsDbContext`, the Global Query Filter prevents loading entities belonging to any other tenant. Any foreign key reference to an external tenant resolves as `null` / `EntityNotFoundException`.
