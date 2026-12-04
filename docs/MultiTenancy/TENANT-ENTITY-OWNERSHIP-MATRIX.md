# Tenant Entity Ownership & Isolation Matrix

## 1. Executive Summary

This matrix establishes the definitive classification of data ownership, partitioning requirements, and isolation enforcement methods across all relational database entities in the Enterprise Multi-Tenant Library Management System (LMS).

In accordance with approved Architecture Decision Records (ADR-005, ADR-006, and ADR-007), the platform operates on a **Shared Database, Shared Schema with `TenantId` Partitioning** model. Ownership is categorized into five distinct tiers:
1. **Platform-Level Entities**: Global master data, SaaS tenant registry, and platform infrastructure logs.
2. **Tenant-Level Entities**: Institutional profiles, tenant-wide settings, master catalogs, and patron demographics.
3. **Library-Level Entities**: Library facilities, taxonomies, and central acquisition workflows.
4. **Branch-Level Entities**: Physical copy inventory, location shelves, circulation transactions, and local desk operations.
5. **User and Identity Entities**: Identity credentials, role assignments, and authentication tokens.

---

## 2. Multi-Tenant Entity Ownership Matrix

| Schema | Entity / Table | Ownership Category | TenantId Required? | InstitutionId Required? | LibraryId Required? | BranchId Required? | Isolation & Enforcement Method | Architectural Notes |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: | :--- | :--- |
| **`platform`** | `Tenants` | Platform-Level | No (Primary PK) | No | No | No | Platform Super Admin RBAC | Root tenant registry; defines customer boundary. |
| **`platform`** | `Subscriptions` | Platform-Level | Yes (FK) | No | No | No | `TenantId` FK & Admin Policy | SaaS billing, licensing quotas, and active period. |
| **`platform`** | `JobExecutionLogs`| Platform-Level | No (Nullable) | No | No | No | Platform Admin Read Only | Background telemetry; optional tenant correlation. |
| **`identity`** | `Users` | User & Identity | Yes (Nullable) | No | No | Yes (Nullable) | `TenantId` Filter + RBAC | Platform admins have `TenantId = NULL`; institutional users have `TenantId`. |
| **`identity`** | `Roles` | User & Identity | Yes (Nullable) | No | No | No | `TenantId` Filter + System Flag | System roles (`TenantId = NULL`); tenant-custom roles (`TenantId` populated). |
| **`identity`** | `Permissions` | Platform-Level | No | No | No | No | Static Reference Data | System-wide permission codes; immutable across tenants. |
| **`identity`** | `UserRoles` | User & Identity | Yes (Nullable) | No | No | No | Composite Key + `TenantId` | Associates users to roles within their tenant. |
| **`identity`** | `RolePermissions` | User & Identity | No | No | No | No | Composite Key Join | Role-to-permission mapping matrix. |
| **`identity`** | `RefreshTokens` | User & Identity | No | No | No | No | User Ownership FK | Cryptographic refresh tokens bound to `UserId`. |
| **`library`** | `Institutions` | Tenant-Level | Yes | No (Self) | No | No | EF Core Global Query Filter | Represents academic or civic institution. |
| **`library`** | `Libraries` | Library-Level | Yes | Yes (FK) | No (Self) | No | EF Core Global Query Filter | Central library organization within institution. |
| **`library`** | `Branches` | Branch-Level | Yes | No | Yes (FK) | No (Self) | EF Core Global Query Filter | Physical facilities and circulation desks. |
| **`library`** | `Locations` | Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Physical shelf locations (floor, room, aisle). |
| **`library`** | `OperatingHours` | Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Weekly operating hours per branch facility. |
| **`catalog`** | `Books` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Master bibliographic catalog metadata & ISBNs. |
| **`catalog`** | `Authors` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Author attribution metadata within tenant. |
| **`catalog`** | `BookAuthors` | Tenant-Level | No | No | No | No | Composite Key (`BookId`, `AuthorId`)| Attribution bridge; scoped via parent `Book`. |
| **`catalog`** | `Publishers` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Publishing house directory per tenant. |
| **`catalog`** | `Categories` | Tenant-Level | Yes | No | No | No | Global Query Filter + System Template| System templates (`TenantId = 0000...`) + tenant custom. |
| **`catalog`** | `Classifications` | Tenant-Level | Yes | No | No | No | Global Query Filter + System Template| DDC/LCC classification schemes. |
| **`catalog`** | `Subjects` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Subject authority control headings. |
| **`inventory`** | `BookCopies` | Branch-Level | Yes | No | No | Yes (FK) | Global Query Filter + Concurrency Token| Physical barcode assets; optimistic concurrency (`RowVersion`). |
| **`inventory`** | `CopyStatusHistories`| Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Audit log of copy availability state changes. |
| **`inventory`** | `StocktakeSessions` | Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Physical inventory audit sessions per branch. |
| **`inventory`** | `StocktakeItems` | Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Barcode scans during branch stocktaking. |
| **`members`** | `Members` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Patron accounts, identity links, and demographics. |
| **`members`** | `LibraryCards` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Physical / digital cards bound to `MemberId`. |
| **`members`** | `MemberStatusHistories`| Tenant-Level| Yes | No | No | No | EF Core Global Query Filter | Suspension and status change audit trail. |
| **`membership`**| `MembershipTypes` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Patron borrowing quota and privilege tiers. |
| **`membership`**| `BorrowingPolicies`| Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Category-specific loan periods and fine rates. |
| **`circulation`**| `Loans` | Branch-Level | Yes | No | No | Yes (FK) | Global Query Filter + Concurrency Token| Circulation loans; optimistic concurrency (`RowVersion`). |
| **`circulation`**| `LoanRenewals` | Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Loan renewal extension history. |
| **`circulation`**| `ReturnInspections`| Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Condition inspection and damage assessments. |
| **`reservations`**| `Reservations` | Branch-Level | Yes | No | No | Yes (FK) | Global Query Filter + Concurrency Token| Patron holds queue; optimistic concurrency (`RowVersion`). |
| **`reservations`**| `ReservationHolds`| Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Held physical copy awaiting patron pickup. |
| **`finance`** | `FineCharges` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Overdue fines and replacement charges. |
| **`finance`** | `Payments` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Financial transaction receipts and tenders. |
| **`finance`** | `PaymentAllocations`| Tenant-Level| Yes | No | No | No | EF Core Global Query Filter | Settlement ledger linking payments to fines. |
| **`finance`** | `FineAdjustments` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Administrative fine waivers and adjustments. |
| **`procurement`**| `Vendors` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Booksellers, distributors, and binding services. |
| **`procurement`**| `PurchaseRequests`| Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Staff purchase requisitions by branch. |
| **`procurement`**| `PurchaseOrders` | Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Approved commercial acquisition orders. |
| **`procurement`**| `PurchaseOrderItems`| Branch-Level| Yes | No | No | No | Cascade from Parent `PurchaseOrder`| Line items on purchase orders. |
| **`procurement`**| `GoodsReceipts` | Branch-Level | Yes | No | No | No | EF Core Global Query Filter | Receiving notes and packing manifests. |
| **`communication`**| `NotificationRecords`| Tenant-Level| Yes | No | No | No | EF Core Global Query Filter | Outbound notices (due dates, holds, alerts). |
| **`communication`**| `NotificationTemplates`| Tenant-Level| Yes | No | No | No | EF Core Global Query Filter | Customizable message templates per tenant. |
| **`digital`** | `DigitalResources`| Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | E-books, audiobooks, PDF digital holdings. |
| **`digital`** | `DigitalAccessLogs`| Tenant-Level| Yes | No | No | No | EF Core Global Query Filter | Patron digital view and streaming access log. |
| **`events`** | `LibraryEvents` | Branch-Level | Yes | No | No | Yes (FK) | EF Core Global Query Filter | Public workshops and community events. |
| **`events`** | `EventRegistrations`| Branch-Level| Yes | No | No | No | EF Core Global Query Filter | Patron event attendance bookings. |
| **`audit`** | `AuditLogs` | Tenant-Level | Yes (Nullable)| No | No | No | Direct TenantId Insertion | Forensic audit log; platform events have `TenantId = NULL`. |
| **`settings`** | `SystemSettings` | Tenant-Level | Yes | No | No | No | EF Core Global Query Filter | Per-tenant policy preferences and configurations. |

---

## 3. Summary of Isolation Rules

1. **Every tenant-owned entity inherits from `BaseTenantEntity`**: Automatically guarantees the presence of `TenantId` (`uniqueidentifier NOT NULL`).
2. **EF Core Global Query Filters**: Transparently append `WHERE TenantId = @currentTenantId AND IsDeleted = 0` to all queries on `BaseTenantEntity`.
3. **Save-Time Tenant Validation**: Automatically stamps `TenantId` on creation and rejects unauthorized cross-tenant modifications or references during `SaveChangesAsync()`.
4. **Relational Constraints**: Composite unique indexes (e.g. `(TenantId, Barcode)`, `(TenantId, MembershipNumber)`) enforce tenant uniqueness at the database engine level.
