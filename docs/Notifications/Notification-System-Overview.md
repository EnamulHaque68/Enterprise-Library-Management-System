# Notification System Overview
## Module M13: Notification, SignalR & Background Worker

### 1. Executive Summary
The Notification & Communication subsystem establishes a multi-channel, tenant-isolated alert and messaging engine for the Enterprise Multi-Tenant Library Management System (LMS). It seamlessly unifies In-App alerts, simulated Email notifications, real-time WebSocket communication via SignalR, and asynchronous background job execution backed by the Transactional Outbox pattern.

```mermaid
flowchart TD
    Business[Domain / Business Modules<br/>Circulation, Holds, Fines, Procurement] -->|Publish Event| Outbox[Transactional Outbox Store]
    Outbox -->|Poll & Sweep| Worker[Outbox Processor Worker]
    Worker -->|Invoke| Engine[Notification Service Engine]
    Engine -->|Evaluate| Prefs[Notification Preferences]
    Engine -->|Resolve & Interpolate| Templates[Notification Templates]
    Engine -->|In-App Store| DB[(SQL Server / EF Core<br/>communication.NotificationRecords)]
    Engine -->|Real-Time Broadcast| SignalR[SignalR Hub /hubs/notifications]
    Engine -->|Simulated Delivery| Email[Email Service Provider]
    SignalR -->|WebSocket Push| Client[Angular Web Application<br/>Notification Center & Bell Badge]
```

### 2. Core Capabilities
1. **Multi-Channel Dispatch**: Dispatches notices to In-App notification feeds, external Email gateways, and live browser sessions.
2. **Dynamic In-App Notification Center**: Provides interactive notification browsing, filtering by operational module, mark-as-read tracking, and direct target entity navigation.
3. **Template Engine with Safe Variable Substitution**: Resolves global and tenant-customized templates, replacing named placeholders without code injection risks.
4. **Granular Patron & Staff Notification Preferences**: Empowers users to customize channel delivery for circulation, reservations, fines, and procurement while guaranteeing non-bypassable delivery for mandatory security and account alerts.
5. **Real-Time SignalR WebSockets**: Broadcasts push notifications and unread badge counters to active sessions isolated by user ID and tenant ID.
6. **Transactional Outbox & Hosted Workers**: Decouples business transaction execution from notification dispatch to avoid distributed transaction failures, offering automatic backoff retries and poison message protection.

### 3. Data Model Architecture
All communication entities reside strictly within the dedicated `communication` database schema:
- `communication.NotificationRecords`: Stores all historical and pending notification alerts with delivery status, timestamps, read state, and navigation references.
- `communication.NotificationTemplates`: Stores reusable notification templates with tenant-level overrides.
- `communication.NotificationPreferences`: Tracks patron and librarian channel preferences across functional categories.

### 4. Integration with Business Modules
- **Circulation (M06)**: Automated due date reminders, loan renewal confirmations, and overdue return notices.
- **Reservations & Holds (M07)**: Ready-for-pickup notifications and hold expiration alerts.
- **Fines & Billing (M08)**: Fine assessment notices and payment transaction receipts.
- **Procurement & Acquisition (M10)**: Purchase order placement, supplier delivery updates, and goods receipt notifications.
- **Identity & Security (M01-M03)**: Password reset links, lockout alerts, and invitation emails.
