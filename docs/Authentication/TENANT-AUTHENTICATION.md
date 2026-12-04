# Multi-Tenant-Aware Authentication

## 1. Tenant Security Invariants

In an enterprise multi-tenant SaaS application, authentication must be strictly partitioned to prevent cross-institutional data bleeding:

1. **No Universal Tenant Access**: A user account registered under Tenant A (e.g. Stanford University) cannot authenticate into or access resources belonging to Tenant B (e.g. Harvard University).
2. **Deterministic Tenant Binding**:
   - When logging in via an institutional portal (e.g. `stanford.lms.domain.com`), the active tenant is resolved from the subdomain or header.
   - The user query explicitly constrains:
     ```sql
     SELECT TOP 1 * FROM [identity].[Users] 
     WHERE [NormalizedEmail] = @email AND [TenantId] = @tenantId;
     ```
3. **Cross-Tenant Collision Safety**:
   Two independent institutions can both have a user with email `director@library.org` or username `admin`. Because the unique index on `Users` is partitioned by `(TenantId, NormalizedEmail)`, both accounts operate in complete isolation without naming collisions.
4. **Token Claim Verification**:
   The issued JWT contains `tenant_id: {guid}`. When subsequent requests hit the API, `TenantResolutionMiddleware` extracts the claim. If a user attempts to call an endpoint with `X-Tenant-Id: {Tenant-B}` while holding a token for `{Tenant-A}`, the JWT claim overrides the header, preserving isolation.

---

## 2. Suspended Tenant Handling

If an institution's subscription is suspended or deactivated:
- `ITenantStore.GetByIdAsync(tenantId)` detects `Status == "Suspended"`.
- `AuthService.LoginAsync` rejects the login attempt with:
  ```json
  {
    "succeeded": false,
    "message": "The tenant organization is suspended. Access is prohibited."
  }
  ```
- The controller returns HTTP 403 Forbidden with RFC 7807 `ProblemDetails`.
