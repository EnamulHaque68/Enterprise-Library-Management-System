# Physical Copy Data Model & Schema
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Relational Entity Specifications

All physical inventory entities belong to database schema `inventory`:

### 1.1 `inventory.BookCopies`
| Column | Type | Nullable | Constraints & Indexes | Description |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `uniqueidentifier` | No | PK | Surrogate identifier |
| `TenantId` | `uniqueidentifier` | No | FK to `platform.Tenants`, Index | Multi-tenant isolation |
| `BookId` | `uniqueidentifier` | No | FK to `catalog.Books`, Index | Bibliographic parent |
| `BranchId` | `uniqueidentifier` | No | FK to `library.Branches`, Index | Owning library branch |
| `LocationId` | `uniqueidentifier` | Yes | FK to `library.Locations`, Index | Physical shelf / aisle location |
| `AccessionNumber` | `nvarchar(100)` | No | Unique with `TenantId` | Official library accession number |
| `Barcode` | `nvarchar(100)` | No | Unique with `TenantId` | Scannable item barcode |
| `Status` | `nvarchar(50)` | No | Index | Available, Issued, Reserved, UnderRepair, Lost, Damaged, Withdrawn, InTransit |
| `Condition` | `nvarchar(50)` | No | - | New, Good, Fair, Poor, Damaged |
| `Price` | `decimal(18,2)` | No | - | Acquisition price or replacement cost |
| `AcquisitionDate`| `datetime2` | No | - | Acquisition date |
| `AcquisitionSource`| `nvarchar(100)`| Yes | - | Purchase, Donation, LegalDeposit |
| `Notes` | `nvarchar(1000)`| Yes | - | Physical copy condition notes |
| `IsActive` | `bit` | No | Default `1` | Active catalog holding status |
| `RowVersion` | `rowversion` | Yes | Concurrency Token | Optimistic locking token |
| `CreatedAtUtc` | `datetime2` | No | - | Creation audit timestamp |

---

## 2. Supporting Schema Entities

### 2.1 `inventory.CopyStatusHistories`
Captures every status change:
- `Id`, `TenantId`, `BookCopyId`, `FromStatus`, `ToStatus`, `Reason`, `ChangedBy`, `ChangedAtUtc`.

### 2.2 `inventory.InventoryTransactions`
Captures every stock movement and condition change:
- `Id`, `TenantId`, `BookCopyId`, `TransactionType`, `SourceBranchId`, `DestinationBranchId`, `SourceLocationId`, `DestinationLocationId`, `PreviousStatus`, `NewStatus`, `PreviousCondition`, `NewCondition`, `PerformedBy`, `TransactionDateUtc`, `Reason`, `Notes`.

### 2.3 `inventory.AccessionSequences`
Concurrency-safe atomic numbering sequences:
- `Id`, `TenantId`, `Prefix`, `Year`, `LastNumber`, `RowVersion`.

### 2.4 `inventory.StocktakeSessions` & `inventory.StocktakeItems`
Periodic shelf audits and discrepancy logs.
