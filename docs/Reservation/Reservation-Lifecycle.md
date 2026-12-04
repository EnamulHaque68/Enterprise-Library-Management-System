# Reservation Lifecycle
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. Lifecycle State Machine

A reservation traverses strict lifecycle states from patron placement through fulfillment or terminal disposition.

```mermaid
stateDiagram-v2
    [*] --> Queued : CreateReservationAsync\n(Eligible Patron, FIFO Queue)
    
    Queued --> ReadyForPickup : AllocateCopyAsync / AutoAllocate\n(HoldPlacedAtUtc, PickupDeadlineUtc)
    Queued --> Cancelled : CancelReservationAsync\n(Patron/Staff with Reason)
    Queued --> Expired : SweepExpiredQueue\n(Exceeded Max Validity)

    ReadyForPickup --> Fulfilled : FulfillReservationAsync\n(Checkout created in Circulation)
    ReadyForPickup --> Cancelled : CancelReservationAsync\n(Release copy to next in queue)
    ReadyForPickup --> Expired : ProcessExpiredHoldsAsync\n(Deadline passed -> Reallocate copy)

    Fulfilled --> [*]
    Cancelled --> [*]
    Expired --> [*]
```

---

## 2. State Descriptions & Invariants

### 1. `Queued`
- **Entry**: Patron places a reservation for a book that is active.
- **Invariants**:
  - Patron must have active standing, zero overdue items, and fine balance below the membership threshold.
  - Patron cannot hold duplicate active reservations on the same book (BR-13).
  - Patron cannot reserve a title they currently have checked out on an active loan.
  - Assigned `QueuePosition` is sequential: `Max(QueuePosition) + 1` for the specified `BookId`.

### 2. `ReadyForPickup` (Allocated)
- **Entry**: An available physical copy is allocated to the reservation (either manually by staff or automatically upon book return).
- **Invariants**:
  - A `ReservationHold` record is created linking `ReservationId` and `BookCopyId`.
  - The physical copy status transitions to `"Reserved"`.
  - `PickupDeadlineUtc` is established (default: `UtcNow.AddDays(3)` or configurable via membership/branch policy).
  - Copy cannot be loaned to any other patron.

### 3. `Fulfilled`
- **Entry**: Patron arrives at the library desk and collects the held book.
- **Invariants**:
  - The hold is marked `Collected`.
  - `FulfilledAtUtc` is recorded on the reservation.
  - An active `Loan` is created in Circulation.
  - The copy status transitions from `"Reserved"` to `"Issued"`.
  - The reservation is terminal and cannot be cancelled or modified.

### 4. `Cancelled`
- **Entry**: Cancelled either by the patron (self-service) or library staff.
- **Invariants**:
  - Mandatory `CancellationReason` and `CancelledBy` recorded for audit trails.
  - If reservation was `Queued`, subsequent reservations for the same book have their `QueuePosition` decremented by 1.
  - If reservation had an active hold, the copy is immediately released and auto-allocated to the next queued patron; if no patrons are waiting, the copy reverts to `"Available"`.

### 5. `Expired`
- **Entry**: Patron failed to collect the book before `PickupDeadlineUtc` elapsed.
- **Invariants**:
  - Evaluated via `ProcessExpiredHoldsAsync` background sweep.
  - The hold is marked `Expired`.
  - The physical copy is released and automatically allocated to the next patron in queue.
