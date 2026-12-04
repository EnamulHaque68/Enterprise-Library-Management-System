# Platform Super Admin Authentication Strategy

## 1. Privilege & Scope Separation

The LMS platform distinguishes between institutional tenant users (Librarians, Institution Admins, Members) and Platform Super Administrators:

- **Institutional Users**:
  - Always have `TenantId != null` matching their institution.
  - Can only query, create, update, or delete data within their own institutional perimeter.
- **Platform Super Administrators**:
  - Have `TenantId == null` (or system scope).
  - Can manage SaaS subscriptions, provision new tenants, review cross-tenant telemetry, and execute administrative maintenance routines.

---

## 2. Super Admin Login Resolution

When a login request arrives without an active institutional tenant context (e.g., logging in via the central platform portal `admin.lms.domain.com`):

1. The authentication engine searches for accounts with `TenantId IS NULL`:
   ```csharp
   user = await _context.Users
       .Include(u => u.UserRoles)
       .FirstOrDefaultAsync(u => 
           (u.NormalizedEmail == normalized || u.NormalizedUsername == normalized) && 
           u.TenantId == null, cancellationToken);
   ```
2. If found, password verification proceeds.
3. The issued JWT token omits the `tenant_id` claim (or sets system identifier).
4. When SuperAdmin executes cross-tenant administrative actions, the backend utilizes `ITenantScopeExecutor.ExecuteWithBypassAsync()` or explicitly target-scopes the execution through `ExecuteInTenantScopeAsync(targetTenantId, action)`.
