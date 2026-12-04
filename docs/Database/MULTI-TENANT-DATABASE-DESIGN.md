# Multi-Tenant Database Design Guide

## 1. Multi-Tenant Architecture Model

The LMS implements the **Shared Database, Shared Schema with Tenant Discriminator (`TenantId`)** multi-tenancy model (per approved ADR-004 and ADR-005):

- **Cost Optimization**: A single Microsoft SQL Server database pool serves all customer institutions, minimizing cloud hosting and licensing costs.
- **Operational Simplicity**: Database migrations, indexing, and performance tuning are applied once across the entire platform.
- **Strict Logical Isolation**: Every tenant-scoped table contains `TenantId uniqueidentifier NOT NULL`.

---

## 2. Multi-Tenant Table Classification

Database tables are categorized into two tiers:

### 2.1 Platform Master & System Tables (Non-Tenant Scoped)
Entities that exist globally across the SaaS application:
- `platform.Tenants`
- `platform.JobExecutionLogs`
- `identity.Permissions`
- System-level roles (`TenantId = NULL`)
- System category & classification templates (`TenantId = 00000000-0000-0000-0000-000000000000`)

### 2.2 Tenant-Partitioned Tables (Tenant Scoped)
All operational business data belongs strictly to a tenant and inherits from `BaseTenantEntity`:
- `library.*` (Institutions, Libraries, Branches, Locations, OperatingHours)
- `catalog.*` (Books, Authors, Publishers, Categories, Subjects)
- `inventory.*` (BookCopies, StatusHistory, Stocktakes)
- `members.*` (Members, LibraryCards, StatusHistory)
- `membership.*` (MembershipTypes, BorrowingPolicies)
- `circulation.*` (Loans, Renewals, ReturnInspections)
- `reservations.*` (Reservations, Holds)
- `finance.*` (FineCharges, Payments, Allocations)
- `procurement.*` (Vendors, PurchaseOrders)
- `communication.*` (NotificationRecords, Templates)
- `digital.*` (DigitalResources, AccessLogs)
- `events.*` (LibraryEvents, EventRegistrations)
- `settings.*` (SystemSettings)

---

## 3. Query Filter Enforcement (Roadmap to Phase 6)

In Phase 5, the physical schema, composite keys, and indexes are prepared. In Phase 6 (Security & Tenant Isolation), EF Core Global Query Filters will bind `TenantId` automatically via `ICurrentTenant` service:
```csharp
modelBuilder.Entity<BookCopy>().HasQueryFilter(e => e.TenantId == currentTenant.Id && !e.IsDeleted);
```
Direct tenant leaks are mathematically blocked at the data access abstraction layer.
