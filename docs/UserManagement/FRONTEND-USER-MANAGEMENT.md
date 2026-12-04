# Frontend User Management & Security

## 1. Architecture Overview (Angular 22)

The Angular frontend manages user identities, permissions, and roles through reactive Angular signals, standalone components, and functional route guards.

```
+-----------------------------------------------------------------------------------+
|                                 Angular UI Layer                                  |
|   - Declarative Template Directive: [hasPermission]="'Users.View'"                |
|   - Functional Route Guards: permissionGuard, roleGuard                           |
+-----------------------------------------------------------------------------------+
                                          |
                                          v
+-----------------------------------------------------------------------------------+
|                                Core Services                                      |
|   - PermissionService: Signal-based permission and role evaluator                 |
|   - UserManagementService: HTTP operations for Users, Roles, Invitations          |
|   - AuthService: CurrentUser state signal (UserDto: roles, permissions)           |
+-----------------------------------------------------------------------------------+
```

---

## 2. Core Frontend Artifacts

### 2.1 `PermissionService` (`permission.service.ts`)
- Injected with `AuthService`.
- Reactively inspects `authService.currentUser()`.
- If user has `SuperAdmin` role, automatically returns `true` (global frontend bypass matching backend authority).
- Supports case-insensitive evaluation of single permissions (`hasPermission`), arrays (`hasAnyPermission`, `hasAllPermissions`), and roles (`hasRole`, `hasAnyRole`).

### 2.2 `permissionGuard` (`permission.guard.ts`)
Functional `CanActivateFn`:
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

### 2.3 `[hasPermission]` Directive (`has-permission.directive.ts`)
Structural directive conditionally rendering DOM elements based on user permissions:
```html
<button *hasPermission="'Users.Create'" (click)="openCreateModal()">
  New User
</button>
```

### 2.4 `UserManagementService` (`user-management.service.ts`)
Provides typed reactive observables for all administrative backend operations:
- Users: pagination, profile retrieval, updates, status changes, role assignments.
- Roles: creation, editing, deletion, permission synchronization.
- Invitations: dispatch, retrieval, acceptance, revocation.
