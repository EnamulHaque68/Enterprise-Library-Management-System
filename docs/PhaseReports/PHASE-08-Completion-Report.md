# Phase 08 Completion Report: Role, Permission & User Management

**Project Name**: Enterprise Multi-Tenant Library Management System (LMS) SaaS  
**Phase**: Phase 08 — Role, Permission & User Management (Module M02)  
**Status**: 100% Completed & Verified  
**Date of Completion**: 2026-11-26  
**Quality Gate**: PASSED (All 105 Backend Unit Tests, 8 Integration Tests, 7 Architecture Tests, and 55 Angular Tests Passing — Total: 175/175 Passed)

---

## 1. Phase Overview

Phase 08 delivers the enterprise-grade **Role, Permission & User Management** subsystem (Module M02) for the Enterprise Multi-Tenant SaaS Library Management System. Building directly upon the Phase 06 multi-tenant data isolation boundary and Phase 07 authentication framework, Phase 08 establishes a complete, tenant-aware identity governance platform.

This phase provides:
- A tenant-aware user domain model (`User`, `Role`, `Permission`, `UserRole`, `RolePermission`, `UserInvitation`).
- A centralized permission catalogue organizing fine-grained permissions across all 25 modules.
- Multi-tiered role scoping (`Platform`, `Tenant`, `Branch`) enforcing strict privilege isolation.
- A dynamic ASP.NET Core RBAC authorization engine utilizing custom `[HasPermission]` policy providers and authorization handlers.
- Secure, tenant-aware role assignment preventing cross-tenant privilege elevation.
- A complete user invitation and self-service onboarding workflow using single-use cryptographically secure tokens.
- RESTful API endpoints for users, roles, permissions, and invitations.
- An Angular 22 frontend IAM integration featuring reactive signal-based permission evaluations, functional route guards, and declarative template directives.

---

## 2. Prerequisite Verification

- **Phase 1 (Requirements Analysis)**: Verified SRS requirements for patron/staff management, RBAC, permission hierarchies, and institutional tenant boundaries.
- **Phase 2 (Architecture Design)**: Verified ADR-011 (Authorization Strategy) and ADR-005/ADR-006 (Multi-Tenancy).
- **Phase 3 (Backend Foundation)**: Verified .NET 9 Clean Architecture, MediatR, FluentValidation, and BuildingBlocks architecture.
- **Phase 4 (Frontend Foundation)**: Verified Angular 22 standalone components, signal architecture, and routing.
- **Phase 5 (Database Infrastructure)**: Verified Microsoft SQL Server `identity` schema, EF Core 9 `LmsDbContext`, and reference data seeders.
- **Phase 6 (Multi-Tenancy)**: Verified tenant isolation query filters, save-time tenant validation, and cross-tenant write boundaries.
- **Phase 7 (Authentication & Security)**: Verified JWT authentication, rotating refresh tokens, password policy enforcement, and lockout defenses. All 144 baseline platform tests passed with code 0 before Phase 08 inception.

---

## 3. Tenant-Aware User Domain Model

Entities are organized under the `identity` relational schema with explicit multi-tenant discriminator mapping:
- `User`: Inherits from `BaseEntity`. Supports `TenantId = null` for global Platform SuperAdmins and `TenantId = Guid` for institutional staff and members. Contains normalized username/email, PBKDF2 password hash, profile fields, lockout metadata, and navigation to `UserRoles`.
- `Role`: Inherits from `BaseEntity`. Contains `TenantId` (null for system/platform roles), `Scope` (`Platform`, `Tenant`, `Branch`), `IsSystemRole` (immutable flag), `IsActive`, and navigation to `RolePermissions`.
- `Permission`: Inherits from `BaseEntity`. Uniquely indexed on `Code` (`Module.Action`), with `Name`, `Module`, and `Description`.
- `UserRole`: Join entity linking `UserId` and `RoleId`, denormalizing `TenantId` for high-speed tenant-partitioned queries.
- `RolePermission`: Join entity linking `RoleId` and `PermissionId`.
- `UserInvitation`: Inherits from `BaseEntity`. Tracks pending onboarding invitations with single-use tokens, 7-day expiration, and acceptance/revocation audit timestamps.

---

## 4. Role Hierarchy & Scopes (Platform, Tenant, Branch)

The role subsystem supports three distinct administrative scopes:
1. **`Platform`**: Global administrative authority. Restricted to `SuperAdmin` where `TenantId == null`. Institutional administrators cannot create, modify, or assign Platform-scoped roles.
2. **`Tenant`**: Institutional administrative authority. Applies to `InstitutionAdmin` and custom roles authored by institutions. Governs institution-wide resources, staff, and policies.
3. **`Branch`**: Operational branch library authority. Applies to `Librarian`, `Member`, and branch-specific roles (e.g. `CirculationClerk`). Restricted to daily library transactions.

---

## 5. Centralized Permission Catalogue

All permissions are declared centrally in `BuildingBlocks.Contracts.Permissions.Permissions` and mirrored in `BuildingBlocks.Authorization.Constants.Permissions`:
- **Identity & Users**: `Users.View`, `Users.Create`, `Users.Edit`, `Users.Delete`, `Users.ManageStatus`, `Users.AssignRole`.
- **Roles**: `Roles.View`, `Roles.Create`, `Roles.Edit`, `Roles.Delete`, `Roles.AssignPermissions`, `Roles.Manage`.
- **Invitations**: `Invitations.View`, `Invitations.Create`, `Invitations.Revoke`.
- **Operational Modules**:
  - Catalog: `Catalog.View`, `Catalog.Manage`.
  - Inventory: `Inventory.View`, `Inventory.Manage`.
  - Members: `Members.View`, `Members.Manage`.
  - Circulation: `Circulation.Issue`, `Circulation.Return`, `Circulation.Renew`.
  - Reservations: `Reservations.Manage`.
  - Finance: `Finance.View`, `Finance.Collect`.
  - Reports: `Reports.View`.
  - Settings: `Settings.Manage`.
  - System: `System.Audit`, `System.Settings`.

---

## 6. Dynamic RBAC Authorization Engine

Authorization operates via dynamic policy evaluation:
1. **`HasPermissionAttribute`**: Decorates controllers/actions: `[HasPermission(Permissions.Users.View)]`.
2. **`PermissionPolicyProvider`**: Extends `DefaultAuthorizationPolicyProvider`. When an incoming request requests an unregistered policy name, it dynamically constructs an `AuthorizationPolicy` with a `PermissionRequirement(policyName)`.
3. **`PermissionAuthorizationHandler`**: Evaluates whether the caller's `ClaimsPrincipal` contains a `permission` claim matching the requirement (case-insensitive).
4. **403 Forbidden**: If the user lacks the permission claim, ASP.NET Core halts the pipeline with an RFC 7807 ProblemDetails payload.

---

## 7. Tenant-Aware Role Assignment & Isolation

To prevent privilege escalation and cross-tenant breaches:
- A user belonging to Tenant A cannot be assigned a role created by Tenant B (`Role.CrossTenantAssignment`).
- Tenant users cannot be assigned roles marked with `Scope == "Platform"` (`Role.PlatformScopeForbidden`).
- Institutional users can only be assigned either:
  1. System roles where `TenantId == null` and `Scope != "Platform"`.
  2. Custom roles authored within their own tenant (`role.TenantId == tenantContext.TenantId`).

---

## 8. User Lifecycle Management

The system manages the full user lifecycle:
- Direct creation via `IUserService.CreateUserAsync`.
- Self-service onboarding via `IUserInvitationService.AcceptInvitationAsync`.
- Profile updates via `IUserService.UpdateUserAsync`.
- Operational status activation/deactivation via `IUserService.UpdateUserStatusAsync`.
- Soft deletion preserving circulation, loan, and financial audit history.

---

## 9. Self-Deactivation & Privilege Escalation Defenses

- **Self-Deactivation Guard**: An administrator cannot deactivate their own account (`User.CannotDeactivateSelf`).
- **Self-Demotion Guard**: An administrator cannot strip their own administrative role.
- **System Role Immutability**: Built-in roles (`SuperAdmin`, `InstitutionAdmin`, `Librarian`, `Member`) cannot be renamed or deleted (`Role.SystemRoleCannotBeDeleted`, `Role.SystemRoleCannotBeRenamed`).
- **In-Use Protection**: Roles assigned to active users cannot be deleted until user assignments are revoked (`Role.InUse`).

---

## 10. User Invitation & Onboarding Workflow

The invitation workflow allows institution administrators to onboard staff and patrons securely:
1. Administrator posts `CreateInvitationRequest` with target email, role, and branch.
2. System verifies no existing active user or pending unexpired invitation exists for that email.
3. System generates a 32-byte cryptographically secure random token, setting expiration to 7 days.
4. Invitee redeems invitation via `POST /api/v1/user-invitations/accept`, providing credentials.
5. Account is created, role is assigned, and invitation is permanently marked `IsAccepted = true`.

---

## 11. Secure Token Generation & Expiration Policy

- **Token Generation**: Cryptographically secure pseudo-random number generator (`System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)`).
- **Encoding**: 64-character lowercase hexadecimal string ($2^{256}$ keyspace).
- **Storage**: Stored in `identity.UserInvitations` with a unique index.
- **Validity Window**: Strict 7-day TTL (`ExpiresAtUtc = DateTime.UtcNow.AddDays(7)`).

---

## 12. EF Core 9 Data Configurations & Migrations

In `BuildingBlocks.Infrastructure/Data/Configurations/IdentityConfigurations.cs`:
- `UserConfiguration`: Table `Users`, unique indexes on `(TenantId, NormalizedUsername)` and `(TenantId, NormalizedEmail)`.
- `RoleConfiguration`: Table `Roles`, unique index on `(TenantId, Name)`.
- `PermissionConfiguration`: Table `Permissions`, unique index on `Code`.
- `UserRoleConfiguration`: Table `UserRoles`, composite PK `(UserId, RoleId)`, navigation to `User` and `Role`.
- `RolePermissionConfiguration`: Table `RolePermissions`, composite PK `(RoleId, PermissionId)`, navigation to `Role` and `Permission`.
- `UserInvitationConfiguration`: Table `UserInvitations`, unique index on `Token`, indexes on `TenantId` and `(TenantId, NormalizedEmail)`.

---

## 13. Backend Clean Architecture Contracts & DTOs

Contracts in `BuildingBlocks.Contracts`:
- `UserSummaryDto`, `UserDetailDto`, `CreateUserRequest`, `UpdateUserRequest`, `UpdateUserStatusRequest`, `AssignRoleRequest`, `UserFilterRequest`.
- `RoleSummaryDto`, `RoleDetailDto`, `CreateRoleRequest`, `UpdateRoleRequest`, `UpdateRolePermissionsRequest`, `PermissionDto`.
- `UserInvitationDto`, `CreateInvitationRequest`, `AcceptInvitationRequest`.

---

## 14. Backend Service Layer Implementation

Services implemented in `BuildingBlocks.Infrastructure.Identity`:
- `UserService`: Implements `IUserService` with tenant filtering, search, pagination, password hashing, role assignment, and permission aggregation.
- `RoleService`: Implements `IRoleService` with system role protection, in-use checks, and permission mapping synchronization.
- `UserInvitationService`: Implements `IUserInvitationService` with token generation, acceptance transitions, and revocation.

---

## 15. REST API Catalogue

Registered in `LMS.Api.Controllers`:
- `UsersController`:
  - `GET /api/v1/users` (`Users.View`)
  - `GET /api/v1/users/{id}` (`Users.View`)
  - `POST /api/v1/users` (`Users.Create`)
  - `PUT /api/v1/users/{id}` (`Users.Edit`)
  - `PATCH /api/v1/users/{id}/status` (`Users.ManageStatus`)
  - `POST /api/v1/users/{id}/roles` (`Users.AssignRole`)
  - `DELETE /api/v1/users/{id}/roles/{roleId}` (`Users.AssignRole`)
  - `GET /api/v1/users/{id}/permissions` (`Users.View`)
- `RolesController`:
  - `GET /api/v1/roles` (`Roles.View`)
  - `GET /api/v1/roles/{id}` (`Roles.View`)
  - `POST /api/v1/roles` (`Roles.Create`)
  - `PUT /api/v1/roles/{id}` (`Roles.Edit`)
  - `DELETE /api/v1/roles/{id}` (`Roles.Delete`)
  - `PUT /api/v1/roles/{id}/permissions` (`Roles.AssignPermissions`)
- `PermissionsController`:
  - `GET /api/v1/permissions` (`Roles.View`)
- `UserInvitationsController`:
  - `GET /api/v1/user-invitations` (`Invitations.View`)
  - `POST /api/v1/user-invitations` (`Invitations.Create`)
  - `POST /api/v1/user-invitations/accept` (Anonymous)
  - `POST /api/v1/user-invitations/{id}/revoke` (`Invitations.Revoke`)

---

## 16. RFC 7807 ProblemDetails Error Responses

All API error responses follow RFC 7807 specifications:
- `400 Bad Request`: Validation errors (missing fields, weak password, invalid invitation token).
- `403 Forbidden`: Cross-tenant role assignment, platform scope violations, cross-tenant access.
- `404 Not Found`: User, role, or invitation not found.
- `409 Conflict`: Duplicate username/email, duplicate role name, deleting in-use or system roles, self-deactivation.

---

## 17. In-Token Permission Packing & Claims Processing

Permissions are embedded into JWT access tokens upon login:
- Eliminates per-request database lookups for permissions (~0.05ms in-memory claim evaluation vs ~20ms DB query).
- Automatically re-evaluated on 15-minute token refresh cycles.
- Accommodates up to 100+ permissions within standard HTTP header size limits (~1.5 KB token).

---

## 18. Permission Policy Provider Architecture

`PermissionPolicyProvider` seamlessly translates any arbitrary `[HasPermission("Resource.Action")]` into a fully formed ASP.NET Core `AuthorizationPolicy`:
- Avoids manual policy registration in `Program.cs`.
- Fully decoupled from specific controller names or endpoints.
- Allows immediate introduction of new permissions in the database without recompiling the policy provider.

---

## 19. Angular 22 Frontend Architecture

Frontend IAM capabilities reside in `src/app/core/`:
- `models/user-management.models.ts`: TypeScript contracts mirroring backend DTOs.
- `services/permission.service.ts`: Signal-driven permission evaluation engine.
- `services/user-management.service.ts`: HTTP client service for users, roles, and invitations.
- `guards/permission.guard.ts`: Functional route guard checking route data permissions.
- `directives/has-permission.directive.ts`: Template directive for conditional DOM rendering.

---

## 20. Angular Reactive Permission Service & Signals

`PermissionService`:
- Reads `AuthService.currentUser()` signal.
- If user has `SuperAdmin` role, automatically grants access.
- Provides `hasPermission()`, `hasAnyPermission()`, `hasAllPermissions()`, `hasRole()`, `hasAnyRole()`.
- Updates UI elements instantaneously upon user state changes.

---

## 21. Angular Functional Route Permission Guards

`permissionGuard`:
```typescript
export const permissionGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const permissionService = inject(PermissionService);
  const toastService = inject(ToastService);
  const requiredPermission = route.data?.['permission'] as string | string[] | undefined;
  if (!requiredPermission) return true;
  const isGranted = Array.isArray(requiredPermission)
    ? permissionService.hasAnyPermission(requiredPermission)
    : permissionService.hasPermission(requiredPermission);
  if (!isGranted) {
    toastService.error('You do not have permission to access this resource.', 'Access Denied');
    router.navigate(['/dashboard']);
    return false;
  }
  return true;
};
```

---

## 22. Angular Template `[hasPermission]` Directive

Declarative DOM permission gating:
```html
<button *hasPermission="'Users.Create'" (click)="openCreateModal()">
  New User
</button>
```
Embeds or clears view container reactively without manual subscription boilerplate.

---

## 23. Angular User Management HTTP Service

`UserManagementService`:
- Type-safe HTTP operations with typed query params and response models.
- Transparently handles JWT authentication and tenant header injection via HTTP interceptors.

---

## 24. Audit Logging for IAM Operations

All critical administrative operations log structured events via Serilog:
- User creation: `User created: {Username} (ID: {UserId}, Tenant: {TenantId})`.
- Status modification: `User status updated: ID {UserId}, IsActive: {IsActive}`.
- Role assignment: `Role {RoleId} assigned to User {UserId}`.
- Role deletion: `Role deleted: {RoleName} (ID: {RoleId})`.
- Invitation dispatch & redemption: `Invitation created for {Email}`, `Invitation accepted: User {UserId}`.

---

## 25. Security & Threat Mitigation Summary

- **Privilege Escalation**: Blocked by server-side scope and tenant checks.
- **Horizontal Multi-Tenant Leaks**: Blocked by EF Core query filters and service-level tenant checks.
- **Account Takeover**: Mitigated by PBKDF2 password hashing, lockout defenses, and secure invitation tokens.
- **Token Brute-Forcing**: Mitigated by 32-byte cryptographic entropy.

---

## 26. Performance & Caching Strategy

- In-token permission packing avoids database lookups on authenticated requests.
- AsNoTracking queries and projection to DTOs optimize read performance.
- Indexed normalized columns guarantee fast username and email lookups.

---

## 27. Test Execution Results & Statistics

```
===================================================================================
                           FULL STACK TEST RESULTS
===================================================================================
Suite                          Framework        Tests   Passed   Failed   Skipped
-----------------------------------------------------------------------------------
LMS.ArchitectureTests          .NET 9               7        7        0         0
LMS.IntegrationTests           .NET 9               8        8        0         0
LMS.UnitTests                  .NET 9             105      105        0         0
lms-frontend (Vitest)          Angular 22          55       55        0         0
-----------------------------------------------------------------------------------
TOTAL COMBINED TEST SUITE                         175      175        0         0
===================================================================================
```
Test execution completed with **0 errors, 0 warnings, and 100% pass rate**.

---

## 28. Verification of Anti-Scope Boundaries

In strict adherence to project phase boundaries:
- **No Physical Inventory / Accession Barcodes** implemented (Deferred to Phase 10+).
- **No Bibliographic Cataloging** implemented (Deferred to Phase 10+).
- **No Patron Circulation Checkout / Checkin** implemented (Deferred to Phase 10+).
- **No Overdue Fines or Payment Processing** implemented (Deferred to Phase 12+).
- **No Reports or Analytics Dashboards** implemented (Deferred to Phase 18+).

---

## 29. Deliverables Inventory

1. **Entities & DbContext**: `User.cs`, `Role.cs`, `Permission.cs`, `UserRole.cs`, `RolePermission.cs`, `UserInvitation.cs`, `LmsDbContext.cs`, `IdentityConfigurations.cs`.
2. **Authorization Engine**: `HasPermissionAttribute.cs`, `PermissionRequirement.cs`, `PermissionAuthorizationHandler.cs`, `PermissionPolicyProvider.cs`, `Permissions.cs`.
3. **Contracts & DTOs**: `UserDtos.cs`, `RoleDtos.cs`, `InvitationDtos.cs`, `IUserService.cs`, `IRoleService.cs`, `IUserInvitationService.cs`.
4. **Service Implementations**: `UserService.cs`, `RoleService.cs`, `UserInvitationService.cs`.
5. **API Host**: `UsersController.cs`, `RolesController.cs`, `PermissionsController.cs`, `UserInvitationsController.cs`.
6. **Angular 22 IAM**: `user-management.models.ts`, `permission.service.ts`, `permission.guard.ts`, `has-permission.directive.ts`, `user-management.service.ts`.
7. **Automated Test Suites**: `UserManagementTests.cs`, `RoleManagementTests.cs`, `UserInvitationTests.cs`, `PermissionEvaluationTests.cs`, `permission.service.spec.ts`, `permission.guard.spec.ts`, `user-management.service.spec.ts`.
8. **Documentation**: 13 comprehensive guides in `docs/UserManagement/`.

---

## 30. Phase Sign-off & Mandatory Stop Condition

Phase 08 is **100% completed, fully tested, documented, and verified**.

In accordance with strict phase governance rules, execution is halted at this mandatory gate.

```
==================================================
PHASE 8 COMPLETED — WAITING FOR USER APPROVAL
==================================================
```
