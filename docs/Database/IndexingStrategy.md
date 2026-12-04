# Database Indexing Strategy

## 1. Indexing Philosophy for Multi-Tenant Relational Databases

In a shared database with shared schema, every query executes in the context of a specific tenant. Without proper indexing, large tables (e.g. hundreds of thousands of copies and loans across all tenants) suffer index scan penalties.

---

## 2. Index Taxonomy & Guidelines

### 2.1 Multi-Tenant TenantId Prefixing
All non-clustered composite indexes begin with `TenantId`:
- `IX_Books_Tenant_ISBN`: `(TenantId, ISBN13)`
- `IX_Books_Tenant_Title`: `(TenantId, Title)`
- `IX_BookCopies_Tenant_Status`: `(TenantId, Status, BranchId)`
- `IX_Members_Tenant_Code`: `(TenantId, MemberCode)`
- `IX_Members_Tenant_UserId`: `(TenantId, UserId)`

### 2.2 Circulation Operational Indexes
- Active Loans by Member:
  `CREATE INDEX IX_Loans_Member_Status ON circulation.Loans (TenantId, MemberId, Status) INCLUDE (DueAt, BookCopyId);`
- Overdue Loans for Background Worker:
  `CREATE INDEX IX_Loans_OverdueMonitor ON circulation.Loans (TenantId, Status, DueAt) WHERE Status IN ('Active', 'Overdue');`

### 2.3 Audit Log Indexes
- Entity History Lookup:
  `CREATE INDEX IX_Audit_Entity ON audit.AuditLogs (TenantId, EntityType, EntityId, Timestamp DESC);`
