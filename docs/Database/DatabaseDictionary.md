# Database Data Dictionary

## 1. Schema Conventions & Standard Audit Columns

Every tenant-aware entity in the system includes the following standard columns:

| Column | Type | Nullable | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | No | Primary Key (sequential GUID / `NEWSEQUENTIALID()`). |
| `TenantId` | `uniqueidentifier` | No | Partitioning key for SaaS tenant data isolation. |
| `CreatedAt` | `datetimeoffset` | No | Creation timestamp in UTC. |
| `CreatedBy` | `nvarchar(128)` | Yes | User ID or system identifier that created the record. |
| `UpdatedAt` | `datetimeoffset` | Yes | Last modification timestamp in UTC. |
| `UpdatedBy` | `nvarchar(128)` | Yes | User ID that last modified the record. |
| `IsDeleted` | `bit` | No | Soft-delete flag (default 0). |
| `RowVersion`| `rowversion` | No | Concurrency token for optimistic locking. |

---

## 2. Core Tables by Schema

### 2.1 `platform.Tenants`
Platform-level tenant registration.
- `Id` (`uniqueidentifier`, PK)
- `Identifier` (`nvarchar(64)`, Unique) — e.g. "dhaka-central-univ", used for subdomain resolution.
- `Name` (`nvarchar(200)`) — Full institution name.
- `SubscriptionTier` (`nvarchar(50)`) — Basic, Standard, Enterprise.
- `Status` (`nvarchar(50)`) — Active, Suspended, Expired.
- `CreatedAt`, `IsDeleted`

### 2.2 `identity.Users`
Platform & Institutional user accounts.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK to `platform.Tenants`)
- `Email` (`nvarchar(256)`, Unique per Tenant)
- `NormalizedEmail` (`nvarchar(256)`)
- `UserName` (`nvarchar(100)`, Unique per Tenant)
- `PasswordHash` (`nvarchar(512)`)
- `FirstName` (`nvarchar(100)`), `LastName` (`nvarchar(100)`)
- `IsActive` (`bit`)
- `LockoutEnd` (`datetimeoffset`, Nullable)
- `AccessFailedCount` (`int`)
- Standard audit columns

### 2.3 `library.Branches`
Branches/Campuses within an institution.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `Code` (`nvarchar(50)`) — Unique per Tenant (e.g., "MAIN", "NORTH").
- `Name` (`nvarchar(200)`)
- `Address` (`nvarchar(500)`)
- `Timezone` (`nvarchar(100)`) — e.g. "Asia/Dhaka", "America/New_York".
- `IsMainBranch` (`bit`)
- Standard audit columns

### 2.4 `catalog.Books`
Bibliographic master record.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `Title` (`nvarchar(500)`)
- `ISBN13` (`nvarchar(20)`, Nullable)
- `ISBN10` (`nvarchar(20)`, Nullable)
- `Edition` (`nvarchar(50)`)
- `PublicationYear` (`int`)
- `Language` (`nvarchar(50)`)
- `PublisherId` (`uniqueidentifier`, FK, Nullable)
- `Description` (`nvarchar(max)`)
- `PageCount` (`int`)
- `CoverImageUrl` (`nvarchar(1000)`)
- Standard audit columns

### 2.5 `inventory.BookCopies`
Physical inventory unit.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `BookId` (`uniqueidentifier`, FK to `catalog.Books`)
- `BranchId` (`uniqueidentifier`, FK to `library.Branches`)
- `LocationId` (`uniqueidentifier`, FK to `library.Locations`, Nullable)
- `AccessionNumber` (`nvarchar(100)`, Unique per Tenant)
- `Barcode` (`nvarchar(100)`, Unique per Tenant, Nullable)
- `Status` (`nvarchar(50)`) — `Available`, `Issued`, `Reserved`, `Lost`, `Damaged`, `Maintenance`, `Withdrawn`.
- `Condition` (`nvarchar(50)`) — `New`, `Good`, `Worn`, `Damaged`.
- `Price` (`decimal(18,2)`)
- `AcquisitionDate` (`date`)
- `RowVersion` (`rowversion`, Concurrency Token)
- Standard audit columns

### 2.6 `members.Members`
Patron / Library Member profile.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `MemberCode` (`nvarchar(100)`, Unique per Tenant)
- `UserId` (`uniqueidentifier`, FK to `identity.Users`, Nullable for linked login)
- `FirstName` (`nvarchar(100)`), `LastName` (`nvarchar(100)`)
- `Email` (`nvarchar(256)`), `PhoneNumber` (`nvarchar(50)`)
- `MembershipTypeId` (`uniqueidentifier`, FK)
- `Status` (`nvarchar(50)`) — `Active`, `Suspended`, `Expired`, `Inactive`.
- `ExpirationDate` (`date`)
- `CurrentActiveLoansCount` (`int`)
- `TotalOutstandingFine` (`decimal(18,2)`)
- Standard audit columns

### 2.7 `circulation.Loans`
Active and historical borrowing transactions.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `BookCopyId` (`uniqueidentifier`, FK to `inventory.BookCopies`)
- `MemberId` (`uniqueidentifier`, FK to `members.Members`)
- `BranchId` (`uniqueidentifier`, FK to `library.Branches`)
- `IssuedAt` (`datetimeoffset`)
- `IssuedBy` (`nvarchar(128)`)
- `DueAt` (`datetimeoffset`)
- `ReturnedAt` (`datetimeoffset`, Nullable)
- `ReturnedBy` (`nvarchar(128)`, Nullable)
- `Status` (`nvarchar(50)`) — `Active`, `Returned`, `Overdue`, `Lost`.
- `RenewalCount` (`int`)
- `MaxRenewalAllowed` (`int`)
- `ReturnCondition` (`nvarchar(50)`, Nullable)
- `RowVersion` (`rowversion`)
- Standard audit columns

### 2.8 `reservations.Reservations`
Deterministic waitlist for unavailable items.
- `Id` (`uniqueidentifier`, PK)
- `TenantId` (`uniqueidentifier`, FK)
- `BookId` (`uniqueidentifier`, FK to `catalog.Books`)
- `MemberId` (`uniqueidentifier`, FK to `members.Members`)
- `BranchId` (`uniqueidentifier`, FK to `library.Branches`)
- `ReservedAt` (`datetimeoffset`)
- `Priority` (`int`)
- `Status` (`nvarchar(50)`) — `Pending`, `HoldAllocated`, `Fulfilled`, `Cancelled`, `Expired`.
- `HoldCopyId` (`uniqueidentifier`, FK to `inventory.BookCopies`, Nullable)
- `HoldExpiresAt` (`datetimeoffset`, Nullable)
- Standard audit columns

### 2.9 `finance.FineCharges` & `finance.Payments`
Financial transactions and balance ledger.
- **`FineCharges`**:
  - `Id` (`uniqueidentifier`, PK), `TenantId`, `MemberId`, `LoanId` (Nullable)
  - `ChargeType` (`nvarchar(50)`) — `Overdue`, `LostBook`, `DamageFee`, `MembershipFee`.
  - `Amount` (`decimal(18,2)`), `SettledAmount` (`decimal(18,2)`)
  - `Status` (`nvarchar(50)`) — `Unpaid`, `PartiallyPaid`, `Paid`, `Waived`.
- **`Payments`**:
  - `Id` (`uniqueidentifier`, PK), `TenantId`, `MemberId`
  - `ReceiptNumber` (`nvarchar(100)`, Unique per Tenant)
  - `Amount` (`decimal(18,2)`)
  - `PaymentMethod` (`nvarchar(50)`) — `Cash`, `Card`, `Online`, `BankTransfer`.
  - `TransactionReference` (`nvarchar(200)`)
  - `CollectedBy` (`nvarchar(128)`)
  - `PaidAt` (`datetimeoffset`)

