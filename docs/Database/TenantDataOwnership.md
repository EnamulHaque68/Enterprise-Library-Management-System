# Tenant Data Ownership & Scoping Standards

## 1. Multi-Tenant Scoping Classification

Every entity in the LMS database belongs to one of two categories:

### 1.1 Global Platform Entities (Zero `TenantId`)
These entities belong exclusively to the SaaS platform and are managed only by Platform Super Admins:
- `platform.Tenants`: Tenant registration and subscription records.
- `platform.Subscriptions`: Subscription tier definitions and billing records.
- `identity.Permissions`: Global catalogue of system permission definitions.

### 1.2 Tenant-Scoped Entities (Mandatory `TenantId`)
All other operational and business entities inherit `BaseTenantEntity` and contain a mandatory `TenantId` column:
- `identity.Users`, `identity.Roles`
- `library.Branches`, `library.Locations`
- `catalog.Books`, `catalog.Authors`, `catalog.Categories`
- `inventory.BookCopies`
- `members.Members`, `members.LibraryCards`
- `circulation.Loans`, `reservations.Reservations`
- `finance.FineCharges`, `finance.Payments`
- `procurement.Vendors`, `procurement.PurchaseOrders`
- `audit.AuditLogs`

---

## 2. Invariant Rules for Tenant Data Ownership

1. **Foreign Key Tenant Consistency**: An entity with `TenantId = A` can never reference another entity with `TenantId = B`. This is verified in application command handlers and repository interceptors.
2. **Cascading Delete Prohibitions**: Deleting a tenant does not run uncontrolled SQL cascade deletes. Offboarding triggers an orderly soft-delete workflow setting `IsDeleted = 1` across all tenant entities.
