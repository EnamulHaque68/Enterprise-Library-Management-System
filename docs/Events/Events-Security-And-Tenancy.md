# Events & Reading Programs Multi-Tenancy & Security

## 1. Tenant Data Isolation
- **Logical Schema**: Dedicated `events` schema in SQL Server containing all 6 entities.
- **EF Core Query Filters**: Every entity inherits `BaseTenantEntity` with global filter `WHERE TenantId = @TenantId`.
- **Foreign Key Isolation**: Cross-tenant relationships are strictly disallowed. An event created in Tenant A cannot be viewed, edited, deleted, or registered for by Tenant B patrons or staff.

## 2. Anti-IDOR Protections
- **Patron Registration**: When a patron registers from the Member Portal, their `MemberId` is derived on the server side from their authenticated JWT token (`ICurrentUser.UserId`), preventing unauthorized registration impersonation.
- **Progress Logging**: Patrons can only log progress against enrollments belonging to their verified `MemberId`.
- **404 Masking**: Attempting to query records belonging to other tenants returns `404 Not Found` rather than `403 Forbidden`, preventing tenant enumeration attacks.
