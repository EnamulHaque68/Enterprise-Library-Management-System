# Database Architecture Design (SQL Server & EF Core 9)

## 1. Relational Schema Organization

The database uses a single Microsoft SQL Server database partitioned logically into **16 cohesive schemas**. Every tenant-owned table resides in an appropriate schema and contains the `TenantId` partitioning key:

| Schema Name | Functional Domain | Core Tables |
| :--- | :--- | :--- |
| **`platform`** | SaaS Management & Operations | `Tenants`, `Subscriptions`, `OutboxMessages`, `JobExecutionLogs`, `HealthSnapshots` |
| **`identity`** | Security, Users & Roles | `Users`, `Roles`, `Permissions`, `UserRoles`, `RolePermissions`, `RefreshTokens`, `UserSessions` |
| **`library`** | Institutional Hierarchy | `Libraries`, `Branches`, `Locations`, `LibraryHolidays`, `OperatingHours` |
| **`catalog`** | Bibliographic Metadata | `Books`, `Authors`, `Publishers`, `Categories`, `BookAuthors`, `BookCategories`, `Subjects` |
| **`inventory`** | Physical Assets & Tracking | `BookCopies`, `CopyStatusHistory`, `CopyConditionLogs`, `StocktakeSessions`, `StocktakeItems` |
| **`members`** | Patron Profiles & Cards | `Members`, `LibraryCards`, `MemberStatusHistory`, `MemberContacts` |
| **`membership`** | Policies & Tiers | `MembershipTypes`, `BorrowingPolicies`, `FinePolicies` |
| **`circulation`**| Lending & Loans | `Loans`, `LoanRenewals`, `ReturnInspections`, `CirculationReceipts` |
| **`reservations`**| Waitlist Queues & Holds | `Reservations`, `ReservationHolds`, `QueueEntries` |
| **`finance`** | Charges, Payments & Receipts | `FineCharges`, `Payments`, `PaymentAllocations`, `FineAdjustments` |
| **`procurement`**| Purchasing & Vendors | `Vendors`, `PurchaseRequests`, `PurchaseOrders`, `POLines`, `GoodsReceipts` |
| **`communication`**| Notifications & Messaging | `Notifications`, `NotificationTemplates`, `DeliveryLogs` |
| **`digital`** | Digital Library & Assets | `DigitalResources`, `DigitalAccessLogs` |
| **`events`** | Programs & Workshops | `LibraryEvents`, `EventRegistrations`, `EventAttendances` |
| **`audit`** | Immutable Audit Trail | `AuditLogs` |
| **`settings`** | Institution Preferences | `TenantSettings`, `PolicyVersions` |

---

## 2. Technical Database Standards & Conventions

### 2.1 Primary Keys
- All primary keys are `uniqueidentifier` using sequential GUIDs (`NEWSEQUENTIALID()` in SQL Server / Uuid v7 in application code) to minimize index B-tree fragmentation.

### 2.2 Foreign Key & Delete Behaviors
- **Historical Relationship Protection**: Foreign keys between master records and transactional records (`BookCopy -> Loan`, `Member -> Loan`, `Loan -> FineCharge`) use `ON DELETE NO ACTION / RESTRICT`. Hard-deleting historical parent records is strictly prohibited.
- **Cascade Allowed Only Within Aggregates**: Deleting an aggregate root cascades only to its tightly bound child value collections (e.g. deleting a `PurchaseOrder` cascades to its `POLineItems`).

### 2.3 Optimistic Concurrency Control
- `BookCopy` and `Loan` tables include a `RowVersion` column (`rowversion` / `byte[]`). EF Core automatically checks `RowVersion` during `UPDATE` statements to detect racing desk circulation transactions.

### 2.4 Soft Deletion & Audit Columns
All tenant-owned tables implement standard columns:
- `TenantId` (`uniqueidentifier`, Not Null)
- `CreatedAt` (`datetimeoffset`, Not Null, UTC)
- `CreatedBy` (`nvarchar(128)`, Nullable)
- `UpdatedAt` (`datetimeoffset`, Nullable, UTC)
- `UpdatedBy` (`nvarchar(128)`, Nullable)
- `IsDeleted` (`bit`, Not Null, Default 0)

### 2.5 Data Precision
- All monetary and financial columns (`Price`, `Amount`, `SettledAmount`, `Balance`) use `decimal(18,2)`. Floating-point types (`float`, `real`) are strictly prohibited for money.
