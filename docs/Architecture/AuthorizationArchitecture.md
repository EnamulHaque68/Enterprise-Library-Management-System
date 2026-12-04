# Authorization Architecture & Permission Model

## 1. Multi-Tier Authorization Pipeline

Authorization in the LMS operates across five coordinated layers:

```
[ Authenticated User Request ]
             │
             ▼
[ 1. Tenant Membership Clearance ]  ──► Validates user belongs to active TenantId
             │
             ▼
[ 2. Role Clearance (RBAC) ]        ──► Role: PlatformAdmin / InstAdmin / Librarian / Member
             │
             ▼
[ 3. Fine-Grained Permission ]      ──► Evaluates Module.Resource.Action (e.g. Books.Create)
             │
             ▼
[ 4. Branch Scope Clearance ]       ──► Restricts staff to authorized BranchId
             │
             ▼
[ 5. Resource Ownership Clearance ] ──► Asserts target entity TenantId == CurrentTenantId
```

---

## 2. Permission Catalogue Convention

Permissions follow the standard hierarchical naming convention: `Module.Resource.Action`

### Minimum Core Permissions:
- **Catalog**: `Books.View`, `Books.Create`, `Books.Update`, `Books.Archive`, `Books.Import`
- **Inventory**: `Copies.View`, `Copies.Create`, `Copies.Update`, `Copies.AdjustStatus`, `Copies.Transfer`
- **Members**: `Members.View`, `Members.Create`, `Members.Update`, `Members.Suspend`, `Members.Export`
- **Circulation**: `Circulation.View`, `Circulation.Issue`, `Circulation.Return`, `Circulation.Renew`, `Circulation.Override`
- **Reservations**: `Reservations.View`, `Reservations.Create`, `Reservations.Manage`, `Reservations.Cancel`
- **Finance**: `Fines.View`, `Fines.CollectPayment`, `Fines.Adjust`, `Fines.Refund`
- **Procurement**: `Procurement.View`, `Procurement.Request`, `Procurement.Approve`, `Procurement.Receive`
- **Governance**: `Users.Manage`, `Roles.Manage`, `Permissions.Manage`, `Settings.Manage`, `AuditLogs.View`

---

## 3. ASP.NET Core Policy-Based Implementation

Endpoints declare permissions declaratively:
```csharp
[HttpPost("issue")]
[HasPermission("Circulation.Issue")]
public async Task<IActionResult> IssueBook([FromBody] IssueBookCommand command)
{
    var result = await _mediator.Send(command);
    return result.ToActionResult();
}
```

The custom `PermissionAuthorizationHandler` checks the user's `permissions` claim collection stored in the JWT token (or resolves active permissions from Redis cache).
