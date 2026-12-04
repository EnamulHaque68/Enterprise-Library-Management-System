# Loan Self-Service Workflow

## 1. Overview
The Loan Self-Service module (`/member/loans`) gives patrons full visibility over materials currently in their possession and historical borrowing activity. It empowers patrons to self-renew eligible loans within institutional limits, reducing staff workload at circulation desks.

---

## 2. Active Loans vs. Loan History

The module provides two distinct views:

### 2.1 Active Loans View
- Lists all currently active loans for the authenticated patron.
- Displays Book Title, Copy Barcode, Designated Branch, Issue Date, Due Date, and Days Remaining.
- Dynamic visual indicators:
  - **Normal**: Due in > 3 days (Blue badge).
  - **Warning**: Due in <= 3 days (Amber badge).
  - **Overdue**: Past due date (Red badge with overdue day count).
- Displays renewal counters: `X of Y renewals used`.
- "Renew Book" action button with live processing state.

### 2.2 Loan History View
- Paginated record of all returned or past loans.
- Displays historical checkout dates, actual return dates, and terminal statuses (`Returned`, `ClaimedReturned`, `Lost`).
- Pagination controls with customizable page sizes.

---

## 3. Patron Self-Service Loan Renewal Rules

When a patron requests a loan renewal through the portal (`POST /api/v1/member-portal/loans/{loanId}/renew`), the system validates business rules before extending the due date:

1. **Ownership Validation**: The loan must belong to the authenticated member (`loan.MemberId == currentMember.Id`). Cross-patron renewal attempts return HTTP 403 Forbidden.
2. **Renewal Limit Validation**: The loan's `RenewalCount` must be strictly less than the tier limit (`maxRenewalsAllowed`).
3. **Overdue Status / Suspension**: If the loan is overdue beyond the allowable threshold or if the patron is suspended, renewal is blocked.
4. **Reservation Queue Check**: If another patron has an active queued reservation on the book title, renewal is disallowed to satisfy queue fairness.
5. **Due Date Extension**: If approved, the due date is extended by `membershipType.LoanPeriodDays`, renewal count is incremented, and an audit note is appended.

```mermaid
flowchart TD
    Start["Patron Clicks 'Renew Book'"] --> Ownership{"Is Loan Owned by Patron?"}
    Ownership -- No --> Err403["403 Forbidden: Cannot renew another patron's book"]
    Ownership -- Yes --> MaxRenew{"RenewalCount < MaxAllowed?"}
    MaxRenew -- No --> ErrMax["400 Bad Request: Max renewals limit reached"]
    MaxRenew -- Yes --> ReservationQueue{"Is Active Hold Queued for Title?"}
    ReservationQueue -- Yes --> ErrQueue["400 Bad Request: Item reserved by another patron"]
    ReservationQueue -- No --> AccountGood{"Is Patron Account in Good Standing?"}
    AccountGood -- No --> ErrSuspended["400 Bad Request: Account suspended or fine threshold exceeded"]
    AccountGood -- Yes --> ExtendDueDate["Extend Due Date by Tier Loan Period"]
    ExtendDueDate --> IncrementCount["Increment Loan.RenewalCount"]
    IncrementCount --> LogAudit["Log Audit & Dispatch Notice"]
    LogAudit --> Success["Return 200 OK with Updated Loan"]
```
