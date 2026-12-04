# Notification Templates and Interpolation Guide
## Module M13: Notification, SignalR & Background Worker

### 1. Template Engine Architecture
The LMS template engine provides structured, secure message rendering across In-App, Email, and SMS channels. It completely eliminates arbitrary code execution by using deterministic key-value substitution.

### 2. Placeholder Format
Variables are represented using double curly braces: `{{VariableName}}`.
Example Subject:
```text
Reminder: '{{BookTitle}}' is due on {{DueDate}}
```
Example Body:
```text
Dear {{MemberName}},

Your borrowed library copy of '{{BookTitle}}' (Barcode: {{Barcode}}) is due on {{DueDate}}.
Please return the copy to {{BranchName}} or log in to renew your loan.

Sincerely,
{{LibraryName}} Circulation Team
```

### 3. Tenant Override Inheritance Hierarchy
Templates support multi-tenant inheritance:
1. **Tenant-Specific Template**: If a template exists with matching `TemplateCode` and `TenantId == currentTenantId`, it takes precedence.
2. **Global System Template**: If no tenant override exists, the system automatically falls back to the global default template (`TenantId == Guid.Empty`).

```mermaid
flowchart TD
    Req[Dispatch Request: TemplateCode] --> Query[Query NotificationTemplates]
    Query --> CheckTenant{Tenant Specific Template Exists?}
    CheckTenant -->|Yes| UseTenant[Use Tenant Template]
    CheckTenant -->|No| CheckGlobal{Global Default Template Exists?}
    CheckGlobal -->|Yes| UseGlobal[Use Global System Template]
    CheckGlobal -->|No| Fallback[Fallback to Generic Notification Text]
```

### 4. Seeded System Templates
| Template Code | Target Module | Default Channel | Purpose |
|---|---|---|---|
| `LOAN_DUE_REMINDER` | Circulation | Email | Sent 2 days prior to loan due date. |
| `LOAN_OVERDUE_NOTICE` | Circulation | Email | Sent when a loan passes due date without return. |
| `HOLD_AVAILABLE` | Reservations | Email | Alert when reserved item is checked in and ready for pickup. |
| `HOLD_EXPIRING` | Reservations | Email | Notice when pickup window has 24 hours remaining. |
| `FINE_ASSESSED` | Finance | Email | Notification of overdue fine or replacement fee assessment. |
| `PAYMENT_RECEIPT` | Finance | Email | Payment acknowledgement with receipt number and balance. |
| `MEMBERSHIP_EXPIRING` | Membership | Email | Advance reminder to renew library membership card. |
| `PROCUREMENT_ORDER_SUBMITTED` | Procurement | Email | Notice dispatched when purchase order is issued to supplier. |
