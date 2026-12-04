# Notification Security and Tenant Isolation
## Module M13: Notification, SignalR & Background Worker

### 1. Multi-Tenant Isolation Strategy
The Library Management System employs a Shared Database, Shared Schema multi-tenant model. All communication entities include a mandatory `TenantId` column:
- `communication.NotificationRecords.TenantId`
- `communication.NotificationTemplates.TenantId`
- `communication.NotificationPreferences.TenantId`

### 2. Data Access Security Enforcements
1. **EF Core Query Filtering & Tenant Context**:
   `NotificationService` verifies `_tenantContext.TenantId` on all database reads, writes, updates, and deletes. Queries strictly constrain execution to `TenantId == currentTenantId`.
2. **Cross-Tenant Mutation Prevention**:
   The `LmsDbContext` interceptor immediately halts and throws `CrossTenantAccessException` if any entity's `TenantId` does not match the active session context.
3. **SignalR Group Isolation**:
   WebSocket connections join solely `tenant_{TenantId}` and `user_{UserId}` groups. Connections cannot join or eavesdrop on other tenant channels.

### 3. Role-Based Access Control (RBAC) Matrix
| Permission Code | SuperAdmin | InstitutionAdmin | Librarian | Member / Patron |
|---|:---:|:---:|:---:|:---:|
| `Notifications.View` | ✅ | ✅ | ✅ | ✅ (Own alerts only) |
| `Notifications.Manage` | ✅ | ✅ | ✅ | ❌ |
| `Notifications.Templates` | ✅ | ✅ | ✅ | ❌ |
| `Notifications.Retry` | ✅ | ✅ | ✅ | ❌ |

### 4. Patron Privacy Safeguards
- Non-staff patrons attempting to view another patron's notifications receive an HTTP 403 Forbidden.
- In-app notification endpoints automatically restrict query scopes to `_currentUser.UserId` when executed by members.
