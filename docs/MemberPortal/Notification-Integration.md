# Notification Integration & Preferences

## 1. Overview
The Notification module (`/member/notifications`) connects the patron self-service experience directly to the centralized communication and messaging infrastructure established in Phase 17. Patrons can review in-app alerts, mark messages as read, and customize their multi-channel delivery preferences.

---

## 2. In-App Notification Center

Patrons receive timely messages regarding library events:
- **Circulation Notices**: Upcoming due date reminders (e.g. 3 days before due date), loan issue confirmations, loan renewal confirmations.
- **Reservation Alerts**: Hold ready-for-pickup notifications with collection branch details and expiry deadlines.
- **Overdue Warnings**: Immediate notices when items become overdue, including accrued fine calculations.
- **Financial Notices**: Payment receipts and fine assessment confirmations.

### Features:
- Filter between **All Notices** and **Unread Only**.
- Inline **Mark Read** action per notice.
- Bulk **Mark All as Read** button with real-time counter updates.

---

## 3. Communication Preferences Matrix

Patrons can customize how they receive communications across supported categories:

| Category | In-App Channel | Email Channel | Mandatory / Configurable |
| :--- | :---: | :---: | :--- |
| **Circulation / Loans** | Configurable | Configurable | Configurable |
| **Reservation Pickup** | Configurable | Configurable | Configurable |
| **Overdue Notices** | **Mandatory** | **Mandatory** | Locked by institutional policy |
| **Fine Assessments** | Configurable | Configurable | Configurable |
| **Account Security** | **Mandatory** | **Mandatory** | Locked (Password reset, login alert) |

Patrons toggle desired checkboxes and persist their preferences via `PUT /api/v1/member-portal/notifications/preferences`.
