# Allocation Workflow
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview

The allocation workflow binds an available physical manifestation asset (`inventory.BookCopy`) to the next eligible patron reservation in the queue.

Allocation happens through two primary pathways:
1. **Automated Return Allocation**: Triggered immediately upon return inspection during book check-in.
2. **Manual Staff Allocation**: Executed by a librarian from the Reservations Dashboard to fulfill hold shelf requests.

---

## 2. Automated Return Allocation Flow

When a patron returns a book:
1. `CirculationService.ReturnBookAsync` inspects condition and updates the loan to `Returned`.
2. If the copy is in acceptable condition (`Good` or `Fair`), the service queries `circulation.Reservations` for the top waiting reservation:
   ```sql
   SELECT TOP 1 * FROM circulation.Reservations
   WHERE BookId = @BookId AND Status = 'Queued' AND IsDeleted = 0
   ORDER BY QueuePosition ASC
   ```
3. If found:
   - Copy status is set to `"Reserved"`.
   - Reservation status transitions to `"ReadyForPickup"`.
   - `ReservationHold` is created with `HoldExpiresAtUtc = DateTime.UtcNow.AddDays(3)`.
   - Hold shelf staging notification is logged.
4. If no reservation is waiting:
   - Copy status transitions to `"Available"`.

```mermaid
sequenceDiagram
    autonumber
    actor Patron as Returning Patron
    participant Staff as Circulation Desk
    participant Circ as CirculationService
    participant Res as ReservationService
    participant DB as LmsDbContext

    Patron->>Staff: Returns Book Copy
    Staff->>Circ: ReturnBookAsync(loanId, condition)
    Circ->>DB: Update Loan (Returned)
    Circ->>DB: Query Top Waiting Reservation (Queued)
    alt Waiting Reservation Exists
        Circ->>DB: Set Copy Status = "Reserved"
        Circ->>DB: Create ReservationHold (3-Day Expiry)
        Circ->>DB: Update Reservation (ReadyForPickup)
        Circ-->>Staff: Return Success (Copy Staged on Hold Shelf)
    else No Waiting Reservation
        Circ->>DB: Set Copy Status = "Available"
        Circ-->>Staff: Return Success (Copy Restocked)
    end
```

---

## 3. Hold Shelf Staging & Verification

When a copy is staged on the hold shelf:
- Staff receives a printable hold slip with:
  - Patron Name & Membership Number
  - Book Title & Call Number
  - Copy Barcode
  - Pickup Deadline
- The item is held until `HoldExpiresAtUtc`.
- If unclaimed, the background hold sweep releases the copy and shifts it to the next queued patron.
