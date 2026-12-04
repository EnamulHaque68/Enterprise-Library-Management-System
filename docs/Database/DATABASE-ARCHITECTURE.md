# Database Architecture Guide (SQL Server & EF Core 9)

## 1. Executive Summary

The Enterprise Library Management System (LMS) utilizes **Microsoft SQL Server** as its relational database platform, managed and accessed through **Entity Framework Core 9 (EF Core 9)**. To deliver high-performance, modular SaaS isolation with maximum maintainability and cost efficiency, the database implements a **Shared Database, Shared Schema with Discriminator (`TenantId`)** architecture, logically segregated into **16 functional schemas**.

---

## 2. 16 Relational Schemas Overview

The database avoids an unwieldy flat namespace (`dbo`) by dividing tables into domain-driven schemas matching the Modular Monolith bounded contexts:

| Schema | Functional Domain | Core Entities | Responsibility |
| :--- | :--- | :--- | :--- |
| **`platform`** | Multi-Tenant Platform Operations | `Tenants`, `Subscriptions`, `JobExecutionLogs` | Tenant registration, subscription tier management, background job telemetry |
| **`identity`** | Authentication & RBAC Security | `Users`, `Roles`, `Permissions`, `UserRoles`, `RolePermissions`, `RefreshTokens` | Identity credentials, multi-tenant RBAC permissions, refresh token lifecycle |
| **`library`** | Institutional Hierarchy | `Institutions`, `Libraries`, `Branches`, `Locations`, `OperatingHours` | Multi-branch organizational structure, building layouts, operating schedules |
| **`catalog`** | Bibliographic Information | `Books`, `Authors`, `BookAuthors`, `Publishers`, `Categories`, `Classifications`, `Subjects` | Master book titles, author credits, publisher catalog, classification hierarchies |
| **`inventory`** | Physical Copy Tracking | `BookCopies`, `CopyStatusHistories`, `StocktakeSessions`, `StocktakeItems` | Individual copy barcodes, accession numbers, shelf locations, stocktaking |
| **`members`** | Patron Management | `Members`, `LibraryCards`, `MemberStatusHistories` | Patron demographics, digital barcodes, card lifecycle, suspension tracking |
| **`membership`** | Policies & Privilege Tiers | `MembershipTypes`, `BorrowingPolicies` | Patron borrowing quotas, grace periods, daily fine rates |
| **`circulation`** | Desk & Lending Transactions | `Loans`, `LoanRenewals`, `ReturnInspections` | Checkouts, renewals, check-ins, return inspections, damage fees |
| **`reservations`** | Waitlists & Holds | `Reservations`, `ReservationHolds` | Patron reservations, queue priority, hold notification tracking |
| **`finance`** | Ledger & Payment Transactions | `FineCharges`, `Payments`, `PaymentAllocations`, `FineAdjustments` | Overdue fines, fee collection, waiver ledger, payment allocations |
| **`procurement`** | Acquisitions & Vendors | `Vendors`, `PurchaseRequests`, `PurchaseOrders`, `PurchaseOrderItems`, `GoodsReceipts` | Vendor catalogs, book procurement requests, purchase orders, receiving |
| **`communication`** | Notification & Messaging | `NotificationRecords`, `NotificationTemplates` | Multi-channel dispatch (email, SMS, in-app), message templates |
| **`digital`** | Digital Library Management | `DigitalResources`, `DigitalAccessLogs` | E-books, audiobooks, PDF documents, DRM limits, streaming access |
| **`events`** | Community Programs | `LibraryEvents`, `EventRegistrations` | Library workshops, book clubs, guest lectures, registration tracking |
| **`audit`** | Compliance & Security Audit | `AuditLogs` | Immutable forensic audit log of entity modifications and authentication events |
| **`settings`** | Institutional Configuration | `SystemSettings` | Dynamic per-tenant configuration parameters, system preferences |

---

## 3. Core Database Technical Standards

### 3.1 Primary Keys
- **Type**: `uniqueidentifier` (UUID/GUID).
- **Generation**: Sequential GUIDs (`NEWSEQUENTIALID()` in SQL Server / UUID v7 in runtime) to prevent index page fragmentation in B-Tree clustered primary keys.

### 3.2 Optimistic Concurrency Control
- High-concurrency transactional entities (`BookCopy`, `Loan`, `Reservation`) declare a `RowVersion` column (`byte[]` / `rowversion`).
- EF Core checks the `RowVersion` in generated SQL `WHERE` clauses, throwing `DbUpdateConcurrencyException` when concurrent updates collide.

### 3.3 Financial Precision
- All monetary values (`Price`, `Amount`, `PaidAmount`, `WaivedAmount`, `AllocatedAmount`, `DailyFineRate`, `MaxFineThreshold`, `EstimatedCost`, `TotalAmount`, `UnitPrice`) are configured with `decimal(18,2)`.
- Floating-point representations (`float`, `real`) are strictly prohibited in financial modeling.

### 3.4 Soft Deletion and Audit Tracking
- All entities inherit from `BaseEntity` or `BaseTenantEntity`.
- Standard audit columns:
  - `CreatedAtUtc` (`datetime2`, UTC)
  - `CreatedBy` (`nvarchar(100)`, Nullable)
  - `LastModifiedAtUtc` (`datetime2`, Nullable, UTC)
  - `LastModifiedBy` (`nvarchar(100)`, Nullable)
  - `IsDeleted` (`bit`, default `0`)
  - `DeletedAtUtc` (`datetime2`, Nullable, UTC)
  - `DeletedBy` (`nvarchar(100)`, Nullable)
- Intercepted automatically in `LmsDbContext.SaveChangesAsync()`.

---

## 4. Multi-Tenant Partitioning

All tenant-scoped tables implement `TenantId uniqueidentifier NOT NULL`. Clustered or non-clustered composite indexes prioritize `TenantId` as the leading column:
```sql
CREATE UNIQUE INDEX IX_BookCopies_TenantId_Barcode ON inventory.BookCopies (TenantId, Barcode);
CREATE UNIQUE INDEX IX_Members_TenantId_MembershipNumber ON members.Members (TenantId, MembershipNumber);
```
This guarantees physical B-tree index locality for tenant queries and prevents cross-tenant data collisions.
