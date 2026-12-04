# User Management Architecture

## 1. Architectural Overview & Separation of Concerns

The User Management and Access Control subsystem in the Enterprise Multi-Tenant SaaS Library Management System (LMS) represents the core identity, user administration, and role-based access control (RBAC) foundation (Module M02).

Designed strictly in accordance with **Clean Architecture**, **Modular Monolith principles**, and **Defense-in-Depth multi-tenancy**, this subsystem isolates identity management from institutional library operational features while ensuring strict multi-tenant boundaries.

```
+-----------------------------------------------------------------------------------+
|                                Presentation Layer                                 |
|   - Controllers: UsersController, RolesController, PermissionsController, etc.    |
|   - Angular 22: UserManagementService, PermissionService, permissionGuard         |
+-----------------------------------------------------------------------------------+
                                          |
                                          v
+-----------------------------------------------------------------------------------+
|                                Application Layer                                  |
|   - Contracts: IUserService, IRoleService, IUserInvitationService                 |
|   - DTOs: UserSummaryDto, UserDetailDto, RoleDetailDto, UserInvitationDto         |
|   - Authorization Providers: PermissionPolicyProvider                             |
+-----------------------------------------------------------------------------------+
                                          |
                                          v
+-----------------------------------------------------------------------------------+
|                                   Domain Layer                                    |
|   - Entities: User, Role, Permission, UserRole, RolePermission, UserInvitation    |
|   - Invariants: TenantId scope, System role immutability, Self-deactivation lock  |
+-----------------------------------------------------------------------------------+
                                          |
                                          v
+-----------------------------------------------------------------------------------+
|                              Infrastructure Layer                                 |
|   - EF Core 9: LmsDbContext (Global Query Filters, Navigation configurations)     |
|   - Service Implementations: UserService, RoleService, UserInvitationService      |
|   - Cryptography: PasswordHasherService, Cryptographically Secure RNG Tokens       |
+-----------------------------------------------------------------------------------+
```

---

## 2. Multi-Tenant Tenancy Model

The system utilizes a **Shared Database, Shared Schema with Discriminator Column (`TenantId`)** architecture:

1. **Platform Level (`TenantId == null`)**:
   - SuperAdmin administrators operating globally across all tenants.
   - Built-in system roles with `Platform` or `Tenant`/`Branch` scopes.
   - Master permission catalogue.

2. **Institution/Tenant Level (`TenantId == Guid`)**:
   - Institution Administrators managing staff, members, and custom institutional roles within their tenant.
   - Strict tenant isolation: no tenant administrator or user can view, edit, or assign roles/users of another tenant.
   - Foreign key and query-time validation prevent cross-tenant assignment.

3. **Branch Level (`BranchId == Guid?`)**:
   - Branch librarians and circulation clerks constrained to operational scopes within specific institutional library branches.

---

## 3. RBAC & Permission-Based Authorization

The application uses an orthogonal Role-Based and Permission-Based authorization model:

- **Roles**: High-level groupings of responsibilities (`SuperAdmin`, `InstitutionAdmin`, `Librarian`, `Member`, or custom roles like `Archivist`).
- **Permissions**: Atomic, fine-grained access rights structured as `Module.Action` (e.g., `Users.View`, `Catalog.Manage`, `Circulation.Issue`).
- **Enforcement**: Controllers and endpoints decorate handlers with `[HasPermission("Users.View")]`. Dynamic ASP.NET Core `IAuthorizationPolicyProvider` resolves the policy on demand, which is verified by `PermissionAuthorizationHandler` evaluating the user's `permission` claims.

---

## 4. Key Security Invariants

1. **System Role Immutability**: Built-in system roles cannot be deleted or renamed.
2. **Deletion Protection**: Roles currently assigned to one or more active users cannot be deleted until all user assignments are revoked.
3. **Self-Deactivation Protection**: Administrators cannot deactivate or revoke administrative access from their own active session.
4. **Tenant Scoping Guarantee**: Non-SuperAdmin users cannot assign roles belonging to other tenants or Platform-scoped roles.
5. **Single-Use Invitation Tokens**: Invitation tokens are 32-byte cryptographically secure random hexadecimal tokens that expire in 7 days and can be accepted exactly once.
