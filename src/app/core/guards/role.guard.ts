import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { PermissionService } from '../services/permission.service';
import { ToastService } from '../services/toast.service';

export const roleGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const permissionService = inject(PermissionService);
  const toastService = inject(ToastService);

  const requiredRole = route.data?.['role'] as string | string[] | undefined;

  if (!requiredRole) {
    return true;
  }

  const hasRole = Array.isArray(requiredRole)
    ? permissionService.hasAnyRole(requiredRole)
    : permissionService.hasRole(requiredRole);

  if (!hasRole) {
    toastService.error('Access restricted to authorized roles.', 'Access Denied');
    router.navigate(['/forbidden']);
    return false;
  }

  return true;
};
