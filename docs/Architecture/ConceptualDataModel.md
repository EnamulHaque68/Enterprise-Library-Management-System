# Conceptual Data Model & Entity Specifications

## 1. Domain Entity Modeling Principles

The conceptual data model strictly enforces domain invariants and historical preservation across all 25 modules:
1. **Book vs. BookCopy Separation**:
   - `catalog.Books`: Contains bibliographic and catalog metadata (Title, ISBN, Edition, Publication Year, Language, Summary, Cover URL). Shared across all branches of the institution.
   - `inventory.BookCopies`: Represents one physical copy of a book. Contains Accession Number, Barcode, Condition, Price, BranchId, LocationId, Status (`Available`, `Issued`, `Reserved`, `Lost`, `Damaged`, `Maintenance`, `Withdrawn`), and `RowVersion`.
2. **Single Active Loan Invariant**:
   - A `BookCopy` can have multiple historical loan records over time, but at most **one** active loan (`Status IN ('Active', 'Overdue')`) at any given moment. Enforced via filtered unique database index.
3. **Deterministic Queue Ordering**:
   - `reservations.Reservations`: Position in queue is derived from `PriorityLevel DESC, CreatedAt ASC`.

---

## 2. Core Entities by Domain Cluster

### 2.1 Catalog & Physical Copy Entities
- **`Book`**: `Id`, `TenantId`, `Title`, `ISBN13`, `ISBN10`, `Edition`, `PublicationYear`, `Language`, `Description`, `PageCount`, `CoverImageUrl`, `PublisherId`.
- **`Author`**: `Id`, `TenantId`, `FullName`, `Biography`.
- **`BookAuthor`**: `BookId`, `AuthorId`, `OrderIndex`, `Role`.
- **`Category`**: `Id`, `TenantId`, `Name`, `Code`, `ParentCategoryId`.
- **`BookCopy`**: `Id`, `TenantId`, `BookId`, `BranchId`, `LocationId`, `AccessionNumber`, `Barcode`, `Status`, `Condition`, `Price`, `AcquisitionDate`, `RowVersion`.

### 2.2 Member & Membership Entities
- **`Member`**: `Id`, `TenantId`, `MemberCode`, `UserId`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `MembershipTypeId`, `Status`, `ExpirationDate`, `ActiveLoansCount`, `TotalFines`.
- **`MembershipType`**: `Id`, `TenantId`, `Name`, `Code`, `MaxLoanLimit`, `LoanDurationDays`, `MaxRenewalLimit`, `GracePeriodDays`, `DailyFineRate`, `MaxFineCap`.
- **`LibraryCard`**: `Id`, `TenantId`, `MemberId`, `CardNumber`, `Barcode`, `IssuedAt`, `ExpiresAt`, `IsActive`.

### 2.3 Circulation & Reservation Entities
- **`Loan`**: `Id`, `TenantId`, `BookCopyId`, `MemberId`, `BranchId`, `IssuedAt`, `IssuedBy`, `DueAt`, `ReturnedAt`, `ReturnedBy`, `Status`, `RenewalCount`, `ReturnCondition`, `RowVersion`.
- **`LoanRenewal`**: `Id`, `TenantId`, `LoanId`, `RenewedAt`, `RenewedBy`, `OldDueAt`, `NewDueAt`.
- **`Reservation`**: `Id`, `TenantId`, `BookId`, `MemberId`, `BranchId`, `ReservedAt`, `Priority`, `Status`, `HoldCopyId`, `HoldExpiresAt`.

### 2.4 Finance Entities
- **`FineCharge`**: `Id`, `TenantId`, `MemberId`, `LoanId`, `ChargeType` (`Overdue`, `LostBook`, `DamageFee`), `Amount`, `SettledAmount`, `Status` (`Unpaid`, `PartiallyPaid`, `Paid`, `Waived`).
- **`Payment`**: `Id`, `TenantId`, `MemberId`, `ReceiptNumber`, `Amount`, `PaymentMethod`, `TransactionReference`, `CollectedBy`, `PaidAt`.
- **`PaymentAllocation`**: `Id`, `TenantId`, `PaymentId`, `FineChargeId`, `AllocatedAmount`.
- **`FineAdjustment`**: `Id`, `TenantId`, `FineChargeId`, `OriginalAmount`, `AdjustedAmount`, `Reason`, `AuthorizedBy`, `AdjustedAt`.
