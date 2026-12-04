# Queue Management Design
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. FIFO Queue Architecture

The queue management engine guarantees strict First-In-First-Out ordering per bibliographic title within each tenant institution.

### Queue Ordering Invariants:
1. **Chronological Placement**: Placement order is deterministic based on `ReservedDateUtc`.
2. **Dense Sequential Numbering**: Queue positions are 1-based contiguous integers (`1, 2, 3...`) for all active `Queued` reservations for a given `BookId`.
3. **Atomic Queue Compaction**:
   - When position `k` is cancelled, expired, or fulfilled, all reservations with `QueuePosition > k` for that book title are decremented by 1.
   - Example:
     ```
     Initial Queue:  [P1: Pos 1] -> [P2: Pos 2] -> [P3: Pos 3] -> [P4: Pos 4]
     P2 Cancels:     [P1: Pos 1] -> [P3: Pos 2] -> [P4: Pos 3]
     ```

---

## 2. Queue Compaction Algorithm

In `ReservationService.cs`:

```csharp
private async Task ReorderQueueAsync(Guid bookId, CancellationToken ct)
{
    var activeWaiting = await _context.Reservations
        .Where(r => r.BookId == bookId && r.Status == "Queued" && !r.IsDeleted)
        .OrderBy(r => r.ReservedDateUtc)
        .ToListAsync(ct);

    int pos = 1;
    foreach (var res in activeWaiting)
    {
        res.QueuePosition = pos++;
    }

    await _context.SaveChangesAsync(ct);
}
```

---

## 3. Queue Inspection & Summary Aggregates

The system exposes high-performance queue metrics for librarians and patrons via `GetQueueByBookIdAsync`:

- **Total Waiting In Queue**: Count of reservations in `Queued` status.
- **Total Allocated**: Count of reservations in `ReadyForPickup` status.
- **Available Copies**: Number of unreserved copies physically present in the library.
- **Estimated Wait Time**: Calculated based on the number of active loans, due dates, and queue depth.
