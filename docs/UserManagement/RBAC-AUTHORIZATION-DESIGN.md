# RBAC Authorization Engine Design

## 1. Architectural Strategy

The Enterprise LMS authorization engine is decoupled from application business logic using ASP.NET Core's Policy-Based Authorization pipeline.

Instead of hardcoding role names (e.g. `[Authorize(Roles = "Admin")]`), the system relies on declarative **Permission Requirements**:
```csharp
[HasPermission(Permissions.Users.View)]
public async Task<IActionResult> GetUsers(...) { ... }
```

---

## 2. Dynamic Authorization Components

```
                Incoming Request with Bearer JWT
                                |
                                v
                   [HasPermission("Users.View")]
                                |
                                v
               PermissionPolicyProvider.GetPolicyAsync()
                                |
        +-----------------------+-----------------------+
        | If policy exists                              | If not registered
        v                                               v
   Return Policy                          Dynamically create AuthorizationPolicy:
                                          .RequireAuthenticatedUser()
                                          .AddRequirements(new PermissionRequirement("Users.View"))
                                |
                                v
               PermissionAuthorizationHandler.HandleRequirementAsync()
                                |
        +-----------------------+-----------------------+
        | Match claim "permission"                      | No matching claim
        v                                               v
   context.Succeed(requirement)                   Do nothing (Default: 403 Forbidden)
```

### 2.1 `HasPermissionAttribute`
Derived from `AuthorizeAttribute`, setting `policy: permission`. Allows clean declarative annotations on controller classes and action methods.

### 2.2 `PermissionRequirement`
Implements `IAuthorizationRequirement`, encapsulating the string permission code being required.

### 2.3 `PermissionPolicyProvider`
Derived from `DefaultAuthorizationPolicyProvider`. When ASP.NET Core looks up a policy name (e.g. `"Users.View"`), if not found in static options, it automatically constructs an `AuthorizationPolicy` with `PermissionRequirement(policyName)`. This eliminates the need to statically register hundreds of permission policies in `Program.cs`.

### 2.4 `PermissionAuthorizationHandler`
Evaluates `PermissionRequirement`:
1. Verifies `context.User.Identity?.IsAuthenticated == true`.
2. Searches for `permission` claims in the user's `ClaimsPrincipal`.
3. Performs case-insensitive matching (`StringComparer.OrdinalIgnoreCase`).
4. Invokes `context.Succeed(requirement)` upon match.

---

## 3. Claims Composition in JWT

When a user authenticates (`AuthService.LoginAsync`), their JWT token is packed with:
1. Standard identity claims: `sub` (`UserId`), `name` (`Username`), `email` (`Email`).
2. Role claims: `role` (`Role.Name` for each assigned active role).
3. Tenant & Branch context: `tenant_id` (`TenantId`), `branch_id` (`BranchId`).
4. Flattened permission claims: `permission` (`Permission.Code` for every distinct permission granted through assigned active roles).
