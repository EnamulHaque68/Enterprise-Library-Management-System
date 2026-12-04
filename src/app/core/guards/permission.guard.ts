import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { PermissionService } from '../services/permission.service';
import { ToastService } from '../services/toast.service';

export const permissionGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const permissionService = inject(PermissionService);
  const toastService = inject(ToastService);

  const requiredPermission = route.data?.['permission'] as string | string[] | undefined;

  if (!requiredPermission) {
    return true;
  }

  const isGranted = Array.isArray(requiredPermission)
    ? permissionService.hasAnyPermission(requiredPermission)
    : permissionService.hasPermission(requiredPermission);

  if (!isGranted) {
    toastService.error('You do not have permission to access this resource.', 'Access Denied');
    router.navigate(['/forbidden']);
    return false;
  }

  return true;
};
