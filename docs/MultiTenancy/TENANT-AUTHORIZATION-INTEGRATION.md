# Tenant Authorization & Role-Based Access Control Integration

## 1. Architectural Synergy

Multi-tenancy and Authorization represent two orthogonal but deeply interconnected security boundaries:
- **Multi-Tenancy** establishes *which institutional perimeter* the user belongs to.
- **Authorization (RBAC / PBAC)** establishes *what operations* the user is permitted to perform within that perimeter.

---

## 2. Claim Structure in JWT

When an authenticated user obtains an access token, identity claims specify both tenancy and authorization:

```json
{
  "sub": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "librarian@stanford.edu",
  "tenant_id": "90000000-0000-0000-0000-000000000001",
  "tenant_code": "STANFORD",
  "institution_id": "80000000-0000-0000-0000-000000000001",
  "roles": ["Librarian"],
  "permissions": [
    "Catalog.View",
    "Catalog.Manage",
    "Circulation.Issue",
    "Circulation.Return"
  ]
}
```

---

## 3. Enforcement Order

1. **Tenant Resolution**: `TenantResolutionMiddleware` extracts `tenant_id` from the JWT and establishes the ambient `ITenantContext`. If the tenant is suspended or inactive, the request is halted immediately (HTTP 403 Forbidden).
2. **Endpoint Authentication**: Standard ASP.NET Core `UseAuthentication()` validates token signature, lifetime, and issuer.
3. **Permission Authorization**: ASP.NET Core `UseAuthorization()` evaluates policies against user permissions (e.g. `[RequirePermission("Catalog.Manage")]`).
4. **Data Isolation Execution**: When the controller invokes application handlers, the database queries and updates are constrained by the ambient `TenantId`.

---

## 4. SuperAdmin Privilege Separation

- Platform SuperAdmins hold system-wide permissions but do not belong to a standard institutional tenant (`tenant_id == null` or reserved platform tenant).
- SuperAdmin actions that operate across tenants explicitly execute via `ITenantScopeExecutor.ExecuteWithBypassAsync()` or dynamically assume a targeted tenant scope via `ExecuteInTenantScopeAsync(tenantId, action)`.
