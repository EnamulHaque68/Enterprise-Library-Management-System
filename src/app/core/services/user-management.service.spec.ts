import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { UserManagementService } from './user-management.service';

describe('UserManagementService', () => {
  let service: UserManagementService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        UserManagementService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(UserManagementService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch users list with query parameters', () => {
    service.getUsers({ pageNumber: 1, pageSize: 10, searchTerm: 'john' }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.totalCount).toBe(1);
    });

    const req = httpMock.expectOne(r => r.url === '/api/v1/users' && r.params.get('searchTerm') === 'john');
    expect(req.request.method).toBe('GET');
    req.flush({
      items: [{ id: '1', username: 'john', email: 'john@lms.local', roles: ['Librarian'] }],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    });
  });

  it('should create user with POST request', () => {
    const payload = {
      username: 'newuser',
      email: 'new@lms.local',
      password: 'Password123!',
      firstName: 'New',
      lastName: 'User'
    };

    service.createUser(payload).subscribe(user => {
      expect(user.username).toBe('newuser');
    });

    const req = httpMock.expectOne('/api/v1/users');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush({ id: 'u2', ...payload, isActive: true, roles: [], permissions: [] });
  });

  it('should fetch roles list', () => {
    service.getRoles().subscribe(roles => {
      expect(roles.length).toBe(2);
      expect(roles[0].name).toBe('Librarian');
    });

    const req = httpMock.expectOne('/api/v1/roles');
    expect(req.request.method).toBe('GET');
    req.flush([
      { id: 'r1', name: 'Librarian', scope: 'Branch', isSystemRole: true, isActive: true, userCount: 3, permissionCount: 8 },
      { id: 'r2', name: 'Member', scope: 'Branch', isSystemRole: true, isActive: true, userCount: 10, permissionCount: 2 }
    ]);
  });

  it('should send invitation with POST request', () => {
    const payload = { email: 'invite@tenant.com', roleId: 'r1' };

    service.createInvitation(payload).subscribe(invite => {
      expect(invite.email).toBe('invite@tenant.com');
      expect(invite.isValid).toBe(true);
    });

    const req = httpMock.expectOne('/api/v1/user-invitations');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush({ id: 'inv1', ...payload, token: 'token123', isValid: true });
  });

  it('should revoke invitation with POST request', () => {
    service.revokeInvitation('inv1').subscribe();

    const req = httpMock.expectOne('/api/v1/user-invitations/inv1/revoke');
    expect(req.request.method).toBe('POST');
    req.flush({});
  });
});
