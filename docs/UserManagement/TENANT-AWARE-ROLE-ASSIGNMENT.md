# Tenant-Aware Role Assignment & Isolation

## 1. Multi-Tenant Role Isolation Rules

In a shared-database multi-tenant environment, role assignment carries significant security implications. Role assignments must guarantee that tenant administrators cannot escalate their privileges, breach another tenant's perimeter, or assign platform-level capabilities to institutional users.

The system enforces four core isolation invariants:

### Rule 1: No Cross-Tenant Role Assignment
A tenant user can only be assigned roles belonging to their own tenant (`role.TenantId == currentUser.TenantId`) or shared system roles where `role.TenantId == null`. Any attempt to assign a role belonging to another tenant (`role.TenantId != currentUser.TenantId`) is blocked with:
```json
{
  "status": 403,
  "title": "Forbidden",
  "detail": "Cannot assign a role belonging to another institution.",
  "code": "Role.CrossTenantAssignment"
}
```

### Rule 2: Platform Scope Restriction
Roles marked with `Scope == "Platform"` (e.g. `SuperAdmin`) can only be assigned by SuperAdmins operating under global bypass (`IsBypassEnabled == true`). Institutional administrators cannot assign or inherit Platform-scoped roles:
```json
{
  "status": 403,
  "title": "Forbidden",
  "detail": "Tenant users cannot be assigned Platform scope roles.",
  "code": "Role.PlatformScopeForbidden"
}
```

### Rule 3: Denormalized Tenant Context in UserRole
The join entity `UserRole` explicitly includes `TenantId`. When querying or persisting role associations:
- The `TenantId` column is verified during `SaveChangesAsync`.
- Composite indexing on `(TenantId, UserId)` accelerates tenant-partitioned membership evaluations.

### Rule 4: Prevention of Self-Privilege Modification
An administrator cannot modify their own active role assignments to prevent accidental lockouts or privilege confusion.
