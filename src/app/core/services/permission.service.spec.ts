import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { PermissionService } from './permission.service';
import { AuthService } from './auth.service';
import { UserDto } from '../models/auth.models';

describe('PermissionService', () => {
  let service: PermissionService;
  let mockCurrentUser = signal<UserDto | null>(null);

  beforeEach(() => {
    mockCurrentUser.set(null);

    TestBed.configureTestingModule({
      providers: [
        PermissionService,
        {
          provide: AuthService,
          useValue: { currentUser: mockCurrentUser }
        }
      ]
    });

    service = TestBed.inject(PermissionService);
  });

  it('should return false for permissions when user is unauthenticated', () => {
    mockCurrentUser.set(null);
    expect(service.hasPermission('Users.View')).toBe(false);
    expect(service.hasRole('Admin')).toBe(false);
  });

  it('should return true for any permission when user has SuperAdmin role', () => {
    mockCurrentUser.set({
      id: '1',
      username: 'superadmin',
      email: 'admin@lms.local',
      firstName: 'Super',
      lastName: 'Admin',
      roles: ['SuperAdmin'],
      permissions: []
    });

    expect(service.hasPermission('Users.View')).toBe(true);
    expect(service.hasPermission('Catalog.Manage')).toBe(true);
    expect(service.hasPermission('NonExistent.Permission')).toBe(true);
  });

  it('should evaluate permissions accurately (case-insensitive) for standard users', () => {
    mockCurrentUser.set({
      id: '2',
      username: 'librarian1',
      email: 'lib@tenant.local',
      firstName: 'Library',
      lastName: 'Staff',
      roles: ['Librarian'],
      permissions: ['Users.View', 'Catalog.View', 'Circulation.Issue']
    });

    expect(service.hasPermission('Users.View')).toBe(true);
    expect(service.hasPermission('users.view')).toBe(true);
    expect(service.hasPermission('USERS.VIEW')).toBe(true);
    expect(service.hasPermission('Catalog.View')).toBe(true);
    expect(service.hasPermission('Users.Delete')).toBe(false);
  });

  it('should evaluate hasAnyPermission and hasAllPermissions correctly', () => {
    mockCurrentUser.set({
      id: '3',
      username: 'member1',
      email: 'member@tenant.local',
      firstName: 'Member',
      lastName: 'One',
      roles: ['Member'],
      permissions: ['Catalog.View', 'Reservations.Manage']
    });

    expect(service.hasAnyPermission(['Catalog.View', 'Users.Delete'])).toBe(true);
    expect(service.hasAnyPermission(['Users.Delete', 'Roles.Manage'])).toBe(false);
    expect(service.hasAllPermissions(['Catalog.View', 'Reservations.Manage'])).toBe(true);
    expect(service.hasAllPermissions(['Catalog.View', 'Users.Delete'])).toBe(false);
  });

  it('should evaluate hasRole correctly', () => {
    mockCurrentUser.set({
      id: '4',
      username: 'staff1',
      email: 'staff@tenant.local',
      firstName: 'Staff',
      lastName: 'Member',
      roles: ['Librarian', 'BranchManager'],
      permissions: []
    });

    expect(service.hasRole('Librarian')).toBe(true);
    expect(service.hasRole('librarian')).toBe(true);
    expect(service.hasRole('SuperAdmin')).toBe(false);
    expect(service.hasAnyRole(['SuperAdmin', 'Librarian'])).toBe(true);
  });
});
