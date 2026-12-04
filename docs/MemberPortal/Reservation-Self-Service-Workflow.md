# Reservation Self-Service Workflow

## 1. Overview
The Reservation Self-Service module (`/member/reservations`) enables patrons to manage book requests, monitor their waitlist queue positions, receive pickup readiness notices, and cancel holds that are no longer needed.

---

## 2. Reservation Lifecycle & Statuses

Patron holds transition through well-defined lifecycle states:

```
[ Queued (#N in Line) ] ──► [ Copy Allocated ] ──► [ Ready for Pickup ] ──► [ Fulfilled (Loan Issued) ]
         │                            │                     │
         └────────────────────────────┴─────────────────────┴──────────► [ Cancelled / Expired ]
```

1. **Queued**: The request is waiting for an eligible circulating copy to be returned. Position is determined by FIFO timestamp (`QueuePosition = N`).
2. **Allocated**: A returned book copy has been assigned to this reservation by the automated check-in handler.
3. **Ready for Pickup**: The physical item has been staged on the branch hold shelf. A pickup deadline is activated (e.g. 5 days).
4. **Fulfilled**: The patron presented their card at the desk, and the copy was converted to an active checkout loan.
5. **Cancelled**: Cancelled by the patron or library staff prior to pickup.
6. **Expired**: The pickup deadline passed without collection; copy was re-routed to the next patron in queue or return to stacks.

---

## 3. Patron Cancellation Workflow

Patrons may cancel pending holds directly through the portal:
1. Patron clicks "Cancel Hold" on a queued or allocated reservation.
2. A confirmation modal prompts for an optional cancellation reason.
3. The server validates ownership (`reservation.MemberId == currentMember.Id`).
4. The reservation status is updated to `Cancelled`.
5. The queue management engine (`IReservationService`) automatically compacts queue positions for subsequent patrons and reallocates the copy if one was already staged.
