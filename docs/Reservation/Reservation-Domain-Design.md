# Reservation Domain Design
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Architectural Scope

The Reservation and Queue Management module governs patron requests for library materials that are currently unavailable, checked out, or staged for hold pickup. It provides fair, deterministic First-In-First-Out (FIFO) queue placement for title/edition bibliographic records (`catalog.Books`) and orchestrates physical copy allocation (`inventory.BookCopies`) when assets become available.

### Architectural Invariants:
1. **Multi-Tenant Isolation**: All entities inherit from `BaseTenantEntity` (`TenantId`). Global query filters in `LmsDbContext` strictly isolate reservation queues, holds, and histories per institution.
2. **Catalog vs. Inventory Separation**: Reservations are placed at the title/work level (`catalog.Books`), while fulfillment and holds bind to specific physical manifestation assets (`inventory.BookCopies`).
3. **Deterministic Queue Ordering**: Sequential `QueuePosition` (1, 2, 3...) is enforced per book title. When a reservation is cancelled or fulfilled, all subsequent positions for that title are automatically shifted down.
4. **Hold Shelf Exclusivity**: An allocated physical copy is set to status `"Reserved"` and cannot be checked out by any patron other than the reservation holder until the pickup deadline expires or the reservation is cancelled.
5. **Circulation Symmetry**: Return of a checked-out book automatically checks for waiting queued reservations and transitions the copy into hold shelf staging.

---

## 2. Domain Entity Architecture

```mermaid
erDiagram
    TENANT ||--o{ RESERVATION : owns
    BOOK ||--o{ RESERVATION : queues
    MEMBER ||--o{ RESERVATION : requests
    BRANCH ||--o{ RESERVATION : pickup_location
    RESERVATION ||--o{ RESERVATION_HOLD : holds
    BOOK_COPY ||--o{ RESERVATION_HOLD : staged_in

    RESERVATION {
        guid Id PK
        guid TenantId FK
        guid BookId FK
        guid MemberId FK
        guid BranchId FK
        datetime ReservedDateUtc
        int QueuePosition
        string Status
        datetime ExpiryDateUtc
        datetime PickupDeadlineUtc
        string CancellationReason
        string CancelledBy
        datetime CancelledAtUtc
        datetime FulfilledAtUtc
        string Notes
        byte[] RowVersion
    }

    RESERVATION_HOLD {
        guid Id PK
        guid TenantId FK
        guid ReservationId FK
        guid BookCopyId FK
        datetime HoldPlacedAtUtc
        datetime HoldExpiresAtUtc
        datetime NotifiedAtUtc
        datetime CollectedAtUtc
        string Status
        string AllocatedBy
        string Notes
    }
```

---

## 3. Database Schema & Indexing

The reservation entities map to the `circulation` database schema with explicit foreign keys and composite performance indexes configured in `ReservationsConfigurations.cs`:

### `circulation.Reservations`
| Column | Type | Nullable | Description |
|---|---|---|---|
| `Id` | `UNIQUEIDENTIFIER` | No | Primary key |
| `TenantId` | `UNIQUEIDENTIFIER` | No | Tenant discriminator |
| `BookId` | `UNIQUEIDENTIFIER` | No | Foreign key to `catalog.Books` |
| `MemberId` | `UNIQUEIDENTIFIER` | No | Foreign key to `members.Members` |
| `BranchId` | `UNIQUEIDENTIFIER` | No | Foreign key to `organization.Branches` |
| `ReservedDateUtc` | `DATETIME2` | No | Timestamp of reservation creation |
| `QueuePosition` | `INT` | No | Sequential position in title queue |
| `Status` | `NVARCHAR(50)` | No | Queued, Allocated, ReadyForPickup, Fulfilled, Cancelled, Expired |
| `ExpiryDateUtc` | `DATETIME2` | Yes | Maximum reservation validity window |
| `PickupDeadlineUtc` | `DATETIME2` | Yes | Hold shelf collection deadline |
| `CancellationReason` | `NVARCHAR(500)` | Yes | Audit justification for cancellation |
| `CancelledBy` | `NVARCHAR(100)` | Yes | User who initiated cancellation |
| `CancelledAtUtc` | `DATETIME2` | Yes | Timestamp of cancellation |
| `FulfilledAtUtc` | `DATETIME2` | Yes | Timestamp of circulation checkout |
| `Notes` | `NVARCHAR(1000)` | Yes | Internal or patron notes |
| `IsDeleted` | `BIT` | No | Soft-delete flag |
| `RowVersion` | `ROWVERSION` | Yes | Concurrency stamp |

### Optimized Composite Indexes
- `IX_Reservations_Tenant_Book_Queue`: `(TenantId, BookId, Status, QueuePosition)` — powers fast queue reordering and position lookups.
- `IX_Reservations_Tenant_Member`: `(TenantId, MemberId, Status)` — powers patron active reservation verification and limits.
- `IX_ReservationHolds_Tenant_Copy`: `(TenantId, BookCopyId, Status)` — enforces copy hold checks during circulation checkout.
