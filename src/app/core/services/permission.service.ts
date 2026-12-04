import { Injectable, inject } from '@angular/core';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class PermissionService {
  private authService = inject(AuthService);

  hasPermission(permission: string): boolean {
    const user = this.authService.currentUser();
    if (!user) {
      return false;
    }

    // SuperAdmin has global bypass authority
    if (user.roles?.some(r => r.toUpperCase() === 'SUPERADMIN')) {
      return true;
    }

    if (!user.permissions || user.permissions.length === 0) {
      return false;
    }

    const target = permission.toLowerCase();
    return user.permissions.some(p => p.toLowerCase() === target);
  }

  hasAnyPermission(permissions: string[]): boolean {
    if (!permissions || permissions.length === 0) {
      return true;
    }
    return permissions.some(p => this.hasPermission(p));
  }

  hasAllPermissions(permissions: string[]): boolean {
    if (!permissions || permissions.length === 0) {
      return true;
    }
    return permissions.every(p => this.hasPermission(p));
  }

  hasRole(role: string): boolean {
    const user = this.authService.currentUser();
    if (!user || !user.roles) {
      return false;
    }

    const target = role.toLowerCase();
    return user.roles.some(r => r.toLowerCase() === target);
  }

  hasAnyRole(roles: string[]): boolean {
    if (!roles || roles.length === 0) {
      return true;
    }
    return roles.some(r => this.hasRole(r));
  }
}
