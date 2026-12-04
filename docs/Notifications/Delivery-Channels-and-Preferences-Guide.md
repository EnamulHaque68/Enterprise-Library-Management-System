# Delivery Channels and Preferences Guide
## Module M13: Notification, SignalR & Background Worker

### 1. Delivery Channel Overview
The LMS supports three core delivery channels:
- **In-App Alerts (`InApp`)**: Stored in `communication.NotificationRecords`, presented in the Angular topbar bell dropdown and Notification Center, updated live via SignalR.
- **Email (`Email`)**: Dispatched via `IEmailService` abstraction. In development/testing environments, delivery is simulated and logged to ensure deterministic execution without external SMTP server dependencies.
- **SMS / Push (`SMS`)**: Architecture is extensible for third-party SMS or push integrations in future phases via provider plug-ins.

### 2. Functional Categories
Notifications are partitioned into distinct operational categories:
1. `Circulation`: Loan due reminders, renewal alerts, overdue return warnings.
2. `Reservations`: Hold ready-for-pickup notices, queue position changes, hold cancellation.
3. `Fines`: Fine assessments, waiver confirmations, payment receipts.
4. `Membership`: Membership approvals, card renewal reminders, expiration warnings.
5. `Procurement`: Requisition approvals, purchase orders, goods receipt confirmations.
6. `System`: Account lockouts, password resets, security alerts, institution maintenance notices.

### 3. User Preference Rules
- Users can toggle `InAppEnabled` and `EmailEnabled` independently for categories 1 through 5.
- **Mandatory System Rule**: Category `System` has `IsMandatory = true`. Even if a user attempts to disable system notifications via API or UI, the system enforces delivery to ensure regulatory, security, and administrative compliance.

```mermaid
flowchart TD
    Trigger[Notification Triggered] --> CheckMandatory{Is Category Mandatory? <br/>(e.g., System/Security)}
    CheckMandatory -->|Yes| DeliverAll[Deliver In-App & Email]
    CheckMandatory -->|No| CheckUserPrefs[Inspect User NotificationPreferences]
    CheckUserPrefs --> CheckInApp{InAppEnabled?}
    CheckInApp -->|Yes| CreateInApp[Save NotificationRecord & SignalR Push]
    CheckInApp -->|No| SkipInApp[Skip In-App Record]
    CheckUserPrefs --> CheckEmail{EmailEnabled?}
    CheckEmail -->|Yes| SendEmail[Invoke IEmailService]
    CheckEmail -->|No| SkipEmail[Skip Email Delivery]
```
