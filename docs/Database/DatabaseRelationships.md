# Database Relationships & Foreign Key Matrix

## 1. Relational Integrity Guidelines

To guarantee high operational speed and prevent accidental cascading deletes of critical historical records:
1. **Restricted Deletion (`ON DELETE NO ACTION / RESTRICT`)**:
   - Master records referenced by historical transactions (`Books`, `BookCopies`, `Members`, `Loans`) cannot be hard-deleted. They use soft deletion (`IsDeleted = 1`).
2. **Foreign Key Boundaries**:
   - Foreign keys are enforced strictly within domain clusters.
   - Cross-module relationships (e.g. `Loan` referencing `BookCopyId` and `MemberId`) maintain strict relational foreign keys in the shared database schema, while the application architecture enforces module encapsulation via CQRS handlers.

---

## 2. Comprehensive Foreign Key Matrix

| Source Table (Schema.Table) | Foreign Key Column | Target Table (Schema.Table) | Target Primary Key | Delete Action |
| :--- | :--- | :--- | :--- | :--- |
| `identity.Users` | `TenantId` | `platform.Tenants` | `Id` | RESTRICT |
| `identity.UserRoles` | `UserId` | `identity.Users` | `Id` | CASCADE |
| `identity.UserRoles` | `RoleId` | `identity.Roles` | `Id` | CASCADE |
| `library.Branches` | `TenantId` | `platform.Tenants` | `Id` | RESTRICT |
| `library.Locations` | `BranchId` | `library.Branches` | `Id` | CASCADE |
| `catalog.Books` | `PublisherId` | `catalog.Publishers` | `Id` | SET NULL |
| `catalog.BookAuthors` | `BookId` | `catalog.Books` | `Id` | CASCADE |
| `catalog.BookAuthors` | `AuthorId` | `catalog.Authors` | `Id` | RESTRICT |
| `catalog.BookCategories` | `BookId` | `catalog.Books` | `Id` | CASCADE |
| `catalog.BookCategories` | `CategoryId` | `catalog.Categories` | `Id` | RESTRICT |
| `inventory.BookCopies` | `BookId` | `catalog.Books` | `Id` | RESTRICT |
| `inventory.BookCopies` | `BranchId` | `library.Branches` | `Id` | RESTRICT |
| `inventory.BookCopies` | `LocationId` | `library.Locations` | `Id` | SET NULL |
| `members.Members` | `TenantId` | `platform.Tenants` | `Id` | RESTRICT |
| `members.Members` | `UserId` | `identity.Users` | `Id` | SET NULL |
| `members.Members` | `MembershipTypeId` | `membership.MembershipTypes` | `Id` | RESTRICT |
| `circulation.Loans` | `BookCopyId` | `inventory.BookCopies` | `Id` | RESTRICT |
| `circulation.Loans` | `MemberId` | `members.Members` | `Id` | RESTRICT |
| `circulation.Loans` | `BranchId` | `library.Branches` | `Id` | RESTRICT |
| `reservations.Reservations`| `BookId` | `catalog.Books` | `Id` | RESTRICT |
| `reservations.Reservations`| `MemberId` | `members.Members` | `Id` | RESTRICT |
| `reservations.Reservations`| `HoldCopyId` | `inventory.BookCopies` | `Id` | SET NULL |
| `finance.FineCharges` | `MemberId` | `members.Members` | `Id` | RESTRICT |
| `finance.FineCharges` | `LoanId` | `circulation.Loans` | `Id` | SET NULL |
| `finance.PaymentAllocations`| `PaymentId`| `finance.Payments` | `Id` | CASCADE |
| `finance.PaymentAllocations`| `ChargeId` | `finance.FineCharges` | `Id` | RESTRICT |

---

## 3. Critical Indexing Strategy

1. **Multi-Tenant Composite Indexes**:
   - Every lookup query begins with `TenantId`:
     - `IX_Books_Tenant_ISBN (TenantId, ISBN13)`
     - `IX_BookCopies_Tenant_Accession (TenantId, AccessionNumber)`
     - `IX_Members_Tenant_Code (TenantId, MemberCode)`
2. **Circulation Performance Indexes**:
   - `IX_Loans_ActiveDue (TenantId, Status, DueAt) INCLUDE (MemberId, BookCopyId)`
   - `IX_Loans_MemberHistory (TenantId, MemberId, IssuedAt DESC)`
3. **Reservation Queue Indexes**:
   - `IX_Reservations_Queue (TenantId, BookId, Status, Priority, CreatedAt ASC)`

