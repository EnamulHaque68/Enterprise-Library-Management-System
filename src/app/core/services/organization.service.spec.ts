import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { OrganizationService } from './organization.service';

describe('OrganizationService', () => {
  let service: OrganizationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        OrganizationService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrganizationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch institutions list with query parameters', () => {
    service.getInstitutions({ pageNumber: 1, pageSize: 10, searchTerm: 'university' }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].code).toBe('STANFORD');
    });

    const req = httpMock.expectOne(r => r.url === '/api/v1/institutions' && r.params.get('searchTerm') === 'university');
    expect(req.request.method).toBe('GET');
    req.flush({
      items: [{ id: 'inst1', code: 'STANFORD', name: 'Stanford University', status: 'Active', libraryCount: 2, branchCount: 5 }],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    });
  });

  it('should create library under an institution', () => {
    const payload = {
      institutionId: 'inst1',
      code: 'MAIN-LIB',
      name: 'Main Campus Library',
      type: 'Central'
    };

    service.createLibrary(payload).subscribe(lib => {
      expect(lib.code).toBe('MAIN-LIB');
      expect(lib.name).toBe('Main Campus Library');
    });

    const req = httpMock.expectOne('/api/v1/libraries');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush({ id: 'lib1', ...payload, status: 'Active', isActive: true, branchCount: 0 });
  });

  it('should create branch with operating hours', () => {
    const payload = {
      libraryId: 'lib1',
      code: 'BR-EAST',
      name: 'East Campus Branch',
      isMainBranch: true,
      operatingHours: [
        { dayOfWeek: 1, openTime: '08:00:00', closeTime: '20:00:00', isClosed: false }
      ]
    };

    service.createBranch(payload).subscribe(branch => {
      expect(branch.code).toBe('BR-EAST');
      expect(branch.isMainBranch).toBe(true);
    });

    const req = httpMock.expectOne('/api/v1/branches');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush({ id: 'br1', ...payload, status: 'Active', isActive: true });
  });

  it('should fetch organizational hierarchy', () => {
    service.getHierarchy().subscribe(hierarchy => {
      expect(hierarchy.institutions.length).toBe(1);
      expect(hierarchy.institutions[0].libraries.length).toBe(1);
      expect(hierarchy.institutions[0].libraries[0].branches.length).toBe(1);
    });

    const req = httpMock.expectOne('/api/v1/organization/hierarchy');
    expect(req.request.method).toBe('GET');
    req.flush({
      tenantId: 'tenant1',
      tenantName: 'Stanford System',
      tenantCode: 'STANFORD',
      institutions: [
        {
          id: 'inst1',
          code: 'STANFORD',
          name: 'Stanford University',
          type: 'University',
          status: 'Active',
          isActive: true,
          libraries: [
            {
              id: 'lib1',
              code: 'MAIN-LIB',
              name: 'Green Library',
              type: 'Central',
              status: 'Active',
              isActive: true,
              branches: [
                {
                  id: 'br1',
                  code: 'BR-CENTRAL',
                  name: 'Main Reading Room',
                  isMainBranch: true,
                  status: 'Active',
                  isActive: true
                }
              ]
            }
          ]
        }
      ]
    });
  });
});
