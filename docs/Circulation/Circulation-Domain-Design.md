# Circulation Domain Design
## Module M08 — Book Issue, Return & Renewal
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Architecture Scope

The Circulation subsystem governs the lending lifecycle of physical collection assets (`BookCopy`) to registered institutional patrons (`Member`). It bridges inventory assets with patron memberships under explicit institutional borrowing policies.

Circulation operates under the following architectural invariants:
- **Tenant Isolation**: Every circulation entity inherits `BaseTenantEntity` (`TenantId`), enforced by global query filters and multi-tenant security interceptors.
- **IFLA LRM Alignment**: Circulates physical manifestations (`inventory.BookCopies`), maintaining separation from bibliographic catalog work/expression records (`catalog.Books`).
- **Atomic State Transitions**: An issue or return operation atomically transitions the `Loan` status, updates `BookCopy.Status`, generates an immutable `CopyStatusHistory` audit event, logs an `InventoryTransaction`, and increments/decrements the patron's active borrowing counter.
- **Concurrency Safety**: Active loans enforce copy exclusivity, preventing concurrent checkouts of the same physical item.

```mermaid
erDiagram
    MEMBER ||--o{ LOAN : borrows
    BOOK_COPY ||--o{ LOAN : lent_in
    BRANCH ||--o{ LOAN : issued_at
    LOAN ||--o{ LOAN_RENEWAL : renewed_by
    LOAN ||--o| RETURN_INSPECTION : inspected_at

    LOAN {
        guid Id PK
        guid TenantId FK
        guid BookCopyId FK
        guid MemberId FK
        guid BranchId FK
        datetime LoanDateUtc
        datetime DueDateUtc
        datetime ReturnDateUtc
        int RenewalCount
        string Status
        string IssuedBy
        string ReceivedBy
        byte[] RowVersion
    }

    LOAN_RENEWAL {
        guid Id PK
        guid TenantId FK
        guid LoanId FK
        datetime OldDueDateUtc
        datetime NewDueDateUtc
        datetime RenewalDateUtc
        string RenewedBy
        string Notes
    }

    RETURN_INSPECTION {
        guid Id PK
        guid TenantId FK
        guid LoanId FK
        guid BookCopyId FK
        datetime InspectedAtUtc
        string InspectedBy
        string ConditionOnReturn
        bool DamageNoted
        decimal DamageFeeCharged
        string Notes
    }
```

---

## 2. Entity Specifications

### 2.1 Loan (`circulation.Loans`)
Represents an individual physical borrowing transaction.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid` | No | Multi-tenant isolation boundary. |
| `BookCopyId` | `Guid` | No | Foreign key to `inventory.BookCopies`. |
| `MemberId` | `Guid` | No | Foreign key to `members.Members`. |
| `BranchId` | `Guid` | No | Foreign key to `library.Branches` where transaction was issued. |
| `LoanDateUtc` | `DateTime` | No | UTC timestamp when book checkout occurred. |
| `DueDateUtc` | `DateTime` | No | UTC timestamp when item is due for return. |
| `ReturnDateUtc` | `DateTime` | Yes | UTC timestamp when book was physically checked in. |
| `RenewalCount` | `int` | No | Total times this loan has been extended. |
| `Status` | `string(32)` | No | `Active`, `Returned`, `Overdue`, `Lost`, `ClaimedReturned`. |
| `IssuedBy` | `string(128)` | No | Staff username who processed checkout. |
| `ReceivedBy` | `string(128)` | Yes | Staff username who processed checkin. |
| `Notes` | `string(512)` | Yes | Desk comments or special handling instructions. |
| `RowVersion` | `byte[]` | Yes | Concurrency stamp for optimistic locking. |

### 2.2 LoanRenewal (`circulation.LoanRenewals`)
Immutable audit record of each loan extension event.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid` | No | Tenant isolation boundary. |
| `LoanId` | `Guid` | No | Foreign key to `circulation.Loans`. |
| `OldDueDateUtc` | `DateTime` | No | Previous due date prior to extension. |
| `NewDueDateUtc` | `DateTime` | No | Calculated new due date. |
| `RenewalDateUtc` | `DateTime` | No | UTC timestamp when extension occurred. |
| `RenewedBy` | `string(128)` | No | Staff or patron identity who requested extension. |
| `Notes` | `string(512)` | Yes | Reason for renewal. |

### 2.3 ReturnInspection (`circulation.ReturnInspections`)
Physical condition audit captured upon checkin.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid` | No | Tenant isolation boundary. |
| `LoanId` | `Guid` | No | Foreign key to `circulation.Loans`. |
| `BookCopyId` | `Guid` | No | Foreign key to `inventory.BookCopies`. |
| `InspectedAtUtc` | `DateTime` | No | UTC timestamp of condition assessment. |
| `InspectedBy` | `string(128)` | No | Staff member who inspected the physical asset. |
| `ConditionOnReturn` | `string(32)` | No | `Good`, `Fair`, `Damaged`, `Poor`, `Lost`. |
| `DamageNoted` | `bool` | No | Boolean flag indicating whether repair/fine is warranted. |
| `DamageFeeCharged` | `decimal(18,2)` | No | Assessed financial liability for damage. |
| `Notes` | `string(512)` | Yes | Detailed assessment notes. |

---

## 3. Lifecycle States & Transitions

```mermaid
stateDiagram-v2
    [*] --> Active : IssueBookAsync
    Active --> Returned : ReturnBookAsync (On-time)
    Active --> Overdue : Batch Sweep (DueDate < UtcNow)
    Overdue --> Active : RenewLoanAsync (Extended)
    Overdue --> Returned : ReturnBookAsync (Late Return)
    Active --> Active : RenewLoanAsync (Within Cap)
    Active --> Lost : MarkLost
    Overdue --> Lost : MarkLost
    Returned --> [*]
    Lost --> [*]
```

1. **Active**: Book copy is currently in patron possession. `BookCopy.Status = "Issued"`.
2. **Overdue**: Current time exceeds `DueDateUtc`. Patron active loans counter includes this item, and `OverdueLoansCount` is incremented.
3. **Returned**: Item has been returned to the desk and inspected. `BookCopy.Status` restores to `Available` (or transitions to `Damaged`).
4. **Lost**: Physical copy cannot be located or was declared lost by the patron.
