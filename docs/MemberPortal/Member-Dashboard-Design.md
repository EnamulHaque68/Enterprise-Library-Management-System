# Member Dashboard Design

## 1. Overview
The Member Dashboard serves as the central command cockpit for patrons. Upon authenticating into `/member`, the portal aggregates live borrowing status, hold availability, financial standing, membership validity, and urgent actionable alerts into a cohesive, responsive UI.

---

## 2. Metric KPI Cards & Information Architecture

The dashboard visualizes key patron metrics at a glance:

1. **Active Loans KPI**:
   - Total number of physical books currently in patron custody.
   - Status subtext indicating whether any books are overdue or due within 48 hours.
   - Deep link leading directly to `/member/loans`.
2. **Holds & Requests KPI**:
   - Count of active reservations in queue or awaiting collection.
   - Highlight when items are ready for pickup at the patron's designated branch.
   - Deep link leading directly to `/member/reservations`.
3. **Fines & Balance KPI**:
   - Total outstanding unpaid penalty or loss charge balance.
   - Green indicator when account is clean (\$0.00); red alert state if balance exceeds \$0.00.
   - Deep link leading directly to `/member/finance`.
4. **Unread Notifications KPI**:
   - Number of unread alerts (reminders, hold allocations, payment confirmations).
   - Real-time badge counter updating with in-app notifications.
   - Deep link leading directly to `/member/notifications`.

---

## 3. High-Priority Alert Banners

The dashboard dynamically renders high-visibility contextual alerts when action is required:
- **Overdue Items Alert**: Triggered when `overdueLoansCount > 0`. Prompts immediate return or renewal to prevent daily penalty escalation.
- **Ready for Pickup Alert**: Triggered when `readyForPickupReservationsCount > 0`. Informs patron that reserved materials have been staged at the circulation hold shelf.
- **Outstanding Fine Warning**: Informs patrons of unpaid balances that may impair their borrowing privileges if exceeding the tier threshold.
- **Membership Expiry Warning**: Displays when membership expiration is within 14 days or has lapsed.

---

## 4. Quick Action Workflows

The dashboard provides quick access tiles for immediate patron workflows:
- **Inline Loan Renewal**: Patrons can click "Renew" directly from the dashboard loans list without navigating away.
- **Catalog Browse**: One-click navigation to Public OPAC search (`/opac`) to discover new literature.
- **Digital Library Card**: Instant preview of primary card barcode for mobile checkouts at circulation desks.
