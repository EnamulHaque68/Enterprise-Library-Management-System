# Fine & Financial Domain Design
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Architectural Scope

The Financial subsystem (`finance` schema) governs fine assessments, charges, payment collections, and authorized fee adjustments across the library ecosystem. It manages fiscal transactions resulting from circulation violations (overdue returns), inventory damage, material loss, and patron administrative services.

### Core Architectural Invariants:
1. **Multi-Tenant Isolation**: Every financial entity inherits `BaseTenantEntity` (`TenantId`), enforced by EF Core global query filters and multi-tenant security interceptors.
2. **Monetary Precision**: All monetary values use SQL `decimal(18,2)` precision. Floating-point arithmetic is strictly prohibited to avoid rounding drift.
3. **Immutable Transaction History**: Historical payments and fine assessments are non-destructive and cannot be hard-deleted (BR-015). Adjustments and waivers create separate traceable audit records.
4. **Circulation Synchronization**: Patron balances dynamically synchronize with borrowing and reservation eligibility thresholds. When `Member.OutstandingFineBalance > MaxFineThreshold`, new checkouts and reservations are blocked.

---

## 2. Entity-Relationship Model

```mermaid
erDiagram
    TENANT ||--o{ FINE_CHARGE : owns
    MEMBER ||--o{ FINE_CHARGE : charged_to
    LOAN ||--o| FINE_CHARGE : generated_from
    FINE_CHARGE ||--o{ PAYMENT_ALLOCATION : settled_by
    FINE_CHARGE ||--o{ FINE_ADJUSTMENT : adjusted_by
    PAYMENT ||--o{ PAYMENT_ALLOCATION : allocates_to
    MEMBER ||--o{ PAYMENT : paid_by

    FINE_CHARGE {
        guid Id PK
        guid TenantId FK
        guid MemberId FK
        guid LoanId FK
        decimal Amount
        decimal PaidAmount
        decimal WaivedAmount
        string Reason
        string Status
        datetime ChargeDateUtc
        string Description
        string Notes
        byte[] RowVersion
    }

    FINE_ADJUSTMENT {
        guid Id PK
        guid TenantId FK
        guid FineChargeId FK
        string AdjustmentType
        decimal Amount
        string Reason
        string AdjustedBy
        datetime AdjustedAtUtc
    }

    PAYMENT {
        guid Id PK
        guid TenantId FK
        guid MemberId FK
        decimal Amount
        string PaymentMethod
        string TransactionReference
        datetime PaymentDateUtc
        string ReceivedBy
        string Status
        string ReceiptNumber
        string Notes
        byte[] RowVersion
    }

    PAYMENT_ALLOCATION {
        guid Id PK
        guid TenantId FK
        guid PaymentId FK
        guid FineChargeId FK
        decimal AllocatedAmount
        datetime AllocatedAtUtc
    }
```

---

## 3. Database Schema & Indexing

Configured in `FinanceConfigurations.cs`:

### `finance.FineCharges`
| Column | Type | Precision | Nullable | Description |
|---|---|---|---|---|
| `Id` | `UNIQUEIDENTIFIER` | — | No | Primary Key |
| `TenantId` | `UNIQUEIDENTIFIER` | — | No | Multi-tenant discriminator |
| `MemberId` | `UNIQUEIDENTIFIER` | — | No | Foreign key to `members.Members` |
| `LoanId` | `UNIQUEIDENTIFIER` | — | Yes | Foreign key to `circulation.Loans` |
| `Amount` | `DECIMAL` | `18, 2` | No | Original assessed amount |
| `PaidAmount` | `DECIMAL` | `18, 2` | No | Cumulative paid amount |
| `WaivedAmount` | `DECIMAL` | `18, 2` | No | Cumulative waived amount |
| `Reason` | `NVARCHAR(50)` | — | No | Overdue, Damage, LostBook, CardReplacement, Other |
| `Status` | `NVARCHAR(50)` | — | No | Unpaid, PartiallyPaid, Paid, Waived, Cancelled |
| `ChargeDateUtc` | `DATETIME2` | — | No | Assessment timestamp |
| `RowVersion` | `ROWVERSION` | — | Yes | Concurrency control stamp |

### Optimized Performance Indexes
- `IX_FineCharges_Tenant_Member_Status`: `(TenantId, MemberId, Status)` — powers patron balance calculations and outstanding fine queries.
- `IX_Payments_Tenant_ReceiptNumber`: `(TenantId, ReceiptNumber)` (Unique) — guarantees global receipt uniqueness per institution.
- `IX_PaymentAllocations_Tenant_Payment`: `(TenantId, PaymentId)` — powers receipt line-item retrieval.
- `IX_FineAdjustments_Tenant_Fine`: `(TenantId, FineChargeId)` — powers waiver and adjustment audit logs.
