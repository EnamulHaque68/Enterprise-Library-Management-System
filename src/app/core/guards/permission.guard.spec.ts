import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { permissionGuard } from './permission.guard';
import { PermissionService } from '../services/permission.service';
import { ToastService } from '../services/toast.service';

describe('permissionGuard', () => {
  let router: any;
  let permissionService: any;
  let toastService: any;

  beforeEach(() => {
    router = { navigate: () => Promise.resolve(true) };
    permissionService = {
      hasPermission: () => false,
      hasAnyPermission: () => false
    };
    toastService = {
      error: () => {}
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: Router, useValue: router },
        { provide: PermissionService, useValue: permissionService },
        { provide: ToastService, useValue: toastService }
      ]
    });
  });

  it('should allow navigation when route has no permission requirement', () => {
    const route = { data: {} } as any;
    const result = TestBed.runInInjectionContext(() => permissionGuard(route, {} as any));
    expect(result).toBe(true);
  });

  it('should allow navigation when user has the required permission', () => {
    permissionService.hasPermission = (perm: string) => perm === 'Users.View';

    const route = { data: { permission: 'Users.View' } } as any;
    const result = TestBed.runInInjectionContext(() => permissionGuard(route, {} as any));
    expect(result).toBe(true);
  });

  it('should allow navigation when user has any of the required permissions array', () => {
    permissionService.hasAnyPermission = (perms: string[]) => perms.includes('Users.View');

    const route = { data: { permission: ['Users.View', 'Users.Create'] } } as any;
    const result = TestBed.runInInjectionContext(() => permissionGuard(route, {} as any));
    expect(result).toBe(true);
  });

  it('should deny navigation and redirect to /forbidden when permission check fails', () => {
    permissionService.hasPermission = () => false;
    let navigatedUrl = '';
    router.navigate = (url: any[]) => {
      navigatedUrl = url[0];
      return Promise.resolve(true);
    };

    const route = { data: { permission: 'Users.Delete' } } as any;
    const result = TestBed.runInInjectionContext(() => permissionGuard(route, {} as any));

    expect(result).toBe(false);
    expect(navigatedUrl).toBe('/forbidden');
  });
});
