# Background Worker Architecture (`LMS.Worker`)

## 1. Asynchronous Worker Architecture

The `LMS.Worker` is a dedicated .NET 9 `BackgroundService` process decoupled from the Web API host. It runs scheduled maintenance jobs and continuously processes events from the Transactional Outbox.

```
+-----------------------------------------------------------------------------------+
|                         HOST: LMS.Worker (BackgroundService)                      |
|                                                                                   |
|  +-------------------------------------+   +-----------------------------------+  |
|  |     Transactional Outbox Processor  |   |     Cron / Scheduled Job Engine   |  |
|  |  - Polls platform.OutboxMessages    |   |  - Midnight Overdue Fine Calc     |  |
|  |  - Poll interval: 5 seconds         |   |  - 48-Hour Hold Expiry Job        |  |
|  |  - Batch size: 50 messages          |   |  - Due-Date Reminder Dispatch     |  |
|  |  - Dispatches to Event Handlers     |   |  - Membership Expiry Processing   |  |
|  +-------------------------------------+   +-----------------------------------+  |
+-----------------------------------------------------------------------------------+
                                         │
                                         ▼
            +─────────────────────────────────────────────────────────+
            |  SQL Server: Read & Mark Outbox / Update Entities       |
            +─────────────────────────────────────────────────────────+
```

---

## 2. Scheduled Workloads & Timing

| Job Name | Execution Schedule | Responsibility | Multi-Tenant Handling |
| :--- | :--- | :--- | :--- |
| **Overdue Fine Assessment** | Daily at 00:01 Local Time | Identifies active loans where `DueAt < UtcNow`, evaluates grace periods, and posts overdue `FineCharges`. | Iterates through tenants grouped by local timezone. |
| **Hold Expiration Job** | Hourly | Queries `reservations.Reservations` for holds where `HoldExpiresAt < UtcNow`, sets status to `Expired`, and advances the waitlist queue. | Evaluates expiration against UTC timestamps. |
| **Due-Date Reminder Dispatch** | Daily at 08:00 Local Time | Dispatches email/SMS reminders for loans due in 3 days or due today. | Timezone-aware batch dispatch. |
| **Membership Expiry Check** | Daily at 01:00 Local Time | Updates expired memberships to `Expired` status and dispatches renewal notifications. | Evaluates expiration date against tenant local calendar. |

---

## 3. Resilience, Retry & Idempotency Policies

1. **Exponential Backoff**: When an outbox message handler fails (e.g. external SMS gateway down), the worker retries with exponential backoff: 10s, 30s, 2m, 10m, 1h.
2. **Dead-Letter Handling**: After 5 failed attempts, the message status is updated to `DeadLetter` and an alert is logged to `platform.JobExecutionLogs`.
3. **Idempotency Guarantee**: Every domain event payload contains a unique `EventId`. Event handlers assert whether the event has already been applied before executing side-effects.
