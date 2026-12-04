import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { tenantHeaderInterceptor } from './tenant-header.interceptor';
import { TenantContextService } from '../services/tenant-context.service';

describe('tenantHeaderInterceptor', () => {
  let client: HttpClient;
  let httpMock: HttpTestingController;
  let tenantService: TenantContextService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TenantContextService,
        provideHttpClient(withInterceptors([tenantHeaderInterceptor])),
        provideHttpClientTesting()
      ]
    });
    client = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    tenantService = TestBed.inject(TenantContextService);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should not inject X-Tenant-Id header when tenant is unresolved', () => {
    client.get('/test').subscribe();

    const req = httpMock.expectOne('/test');
    expect(req.request.headers.has('X-Tenant-Id')).toBe(false);
    req.flush({});
  });

  it('should inject X-Tenant-Id header when tenant is resolved', () => {
    tenantService.setTenant('tenant-uuid-4321');
    client.get('/test').subscribe();

    const req = httpMock.expectOne('/test');
    expect(req.request.headers.has('X-Tenant-Id')).toBe(true);
    expect(req.request.headers.get('X-Tenant-Id')).toBe('tenant-uuid-4321');
    req.flush({});
  });
});
