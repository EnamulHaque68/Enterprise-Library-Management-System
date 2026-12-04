# Circulation & Reservation Integration
## Module M09 — Reservation & Queue Management
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Integration Touchpoints

Reservations and Circulation share an interdependent relationship in library collection operations. The integration adheres to core business rules codified in the Master SRS:

| Business Rule | Policy Title | Integration Mechanism |
|---|---|---|
| **BR-08** | Reservation Renewal Prohibition | `CirculationService.RenewLoanAsync` verifies if another member has a waiting reservation. If yes, renewal is rejected with `Loan.ReservedByAnother`. |
| **BR-13** | One Active Reservation Per Title | `ReservationService.CreateReservationAsync` verifies patron has no other active reservation or active loan on the title. |
| **FR-RES-03** | Auto-Hold on Return | `CirculationService.ReturnBookAsync` intercepts returned copies and places an active hold for the top waiting queued reservation. |
| **FR-RES-04** | Exclusivity of Reserved Copies | `CirculationService.IssueBookAsync` prevents checkout of reserved copies to anyone other than the reservation holder. |
| **FR-RES-05** | Hold Shelf Collection | `ReservationService.FulfillReservationAsync` completes the reservation lifecycle by directly generating an active `Loan` in circulation. |

---

## 2. Renewal Conflict Enforcement (BR-08)

When a patron attempts to renew an active loan, the system evaluates:
```csharp
var hasReservationWaiting = await _context.Reservations
    .AnyAsync(r => r.BookId == loan.BookCopy.BookId 
                && r.Status == "Queued" 
                && r.MemberId != loan.MemberId 
                && !r.IsDeleted, ct);

if (hasReservationWaiting)
{
    return Result.Failure<LoanDto>(Error.Conflict(
        "Loan.ReservedByAnother", 
        "Cannot renew this book because another patron has placed a reservation on it."));
}
```

This ensures fair resource allocation and prevents hoarding of popular collection assets.

---

## 3. Hold Exclusivity Enforcement

When a staff member attempts to issue a copy at the circulation desk:
```csharp
if (copy.Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
{
    var hasActiveHold = await _context.ReservationHolds
        .Include(h => h.Reservation)
        .AnyAsync(h => h.BookCopyId == copy.Id 
                    && h.Status == "Active" 
                    && h.Reservation != null 
                    && h.Reservation.MemberId == member.Id 
                    && !h.IsDeleted, ct);

    if (!hasActiveHold)
    {
        return Result.Failure<LoanDto>(Error.Conflict(
            "BookCopy.HeldForAnother", 
            $"Copy '{copy.Barcode}' is reserved and held for another patron."));
    }
}
```
