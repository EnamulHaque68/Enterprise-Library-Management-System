# User Management Automated Testing Strategy

## 1. Test Suite Summary & Coverage Statistics

The User and Role Management subsystem is verified by comprehensive unit, integration, architecture, and frontend tests across both .NET 9 and Angular 22 suites:

```
+-----------------------------------------------------------------------------------+
|                            TOTAL TEST SUITE SUMMARY                               |
+-----------------------------------------------------------------------------------+
|  Suite                          | Target Framework   | Tests Passed | Status      |
+---------------------------------+--------------------+--------------+-------------+
|  LMS.ArchitectureTests          | .NET 9             |      7       | PASSED      |
|  LMS.IntegrationTests           | .NET 9             |      8       | PASSED      |
|  LMS.UnitTests                  | .NET 9             |    105       | PASSED      |
|  lms-frontend (Vitest / Karma)  | Angular 22         |     55       | PASSED      |
+---------------------------------+--------------------+--------------+-------------+
|  TOTAL COMBINED SUITE           | Full Stack         |    175       | 100% PASSED |
+-----------------------------------------------------------------------------------+
```

---

## 2. Test Suites Detail

### 2.1 Backend Unit Tests (`tests/LMS.UnitTests/Identity/`)

1. **`UserManagementTests.cs`**:
   - `CreateUserAsync_ShouldSucceed_AndAssignRoleWithinTenant`
   - `CreateUserAsync_ShouldFail_WhenUsernameAlreadyExistsInSameTenant`
   - `CreateUserAsync_ShouldPreventCrossTenantRoleAssignment`
   - `UpdateUserStatusAsync_ShouldPreventAdminSelfDeactivation`
   - `GetUsersAsync_ShouldFilterBySearchTermAndPaginate`

2. **`RoleManagementTests.cs`**:
   - `CreateRoleAsync_ShouldCreateCustomRoleWithinTenant`
   - `DeleteRoleAsync_ShouldFail_ForSystemRole`
   - `DeleteRoleAsync_ShouldFail_WhenRoleIsAssignedToUsers`
   - `UpdateRolePermissionsAsync_ShouldSynchronizePermissions`

3. **`UserInvitationTests.cs`**:
   - `CreateInvitationAsync_ShouldGenerateValidTokenWithSevenDayExpiry`
   - `AcceptInvitationAsync_ShouldCreateUserAndMarkInvitationUsed`
   - `RevokeInvitationAsync_ShouldPreventAcceptance`

4. **`PermissionEvaluationTests.cs`**:
   - `HandleAsync_ShouldSucceed_WhenUserHasMatchingPermissionClaim`
   - `HandleAsync_ShouldSucceed_WithCaseInsensitivePermissionComparison`
   - `HandleAsync_ShouldNotSucceed_WhenUserLacksRequiredPermission`
   - `HandleAsync_ShouldNotSucceed_WhenUserIsUnauthenticated`
   - `PermissionPolicyProvider_ShouldDynamicallyBuildPolicyWithRequirement`

### 2.2 Angular Frontend Tests (`src/app/core/`)

1. **`permission.service.spec.ts`**:
   - Unauthenticated access returns false.
   - SuperAdmin bypass returns true for all permissions.
   - Case-insensitive permission matching.
   - `hasAnyPermission` and `hasAllPermissions` evaluations.
   - Role matching via `hasRole` and `hasAnyRole`.

2. **`permission.guard.spec.ts`**:
   - Allows route navigation when permission is satisfied.
   - Denies route navigation and redirects to `/dashboard` on missing permission.
   - Supports permission arrays.

3. **`user-management.service.spec.ts`**:
   - Users query parameter serialization and response mapping.
   - User creation POST payload.
   - Roles list retrieval.
   - Invitation dispatch and revocation.
