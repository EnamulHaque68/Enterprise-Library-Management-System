import { TestBed } from '@angular/core/testing';
import { TenantContextService } from './tenant-context.service';

describe('TenantContextService', () => {
  let service: TenantContextService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TenantContextService);
  });

  it('should be created with unresolved state', () => {
    expect(service).toBeTruthy();
    expect(service.isResolved()).toBe(false);
    expect(service.currentTenantId()).toBeNull();
  });

  it('should set tenant and update signals', () => {
    service.setTenant('tenant-guid-1234', 'UNIV-01', 'State University');

    expect(service.isResolved()).toBe(true);
    expect(service.currentTenantId()).toBe('tenant-guid-1234');
    expect(service.tenantName()).toBe('State University');
  });

  it('should clear tenant and reset signals', () => {
    service.setTenant('tenant-guid-1234', 'CODE', 'Name');
    service.clearTenant();

    expect(service.isResolved()).toBe(false);
    expect(service.currentTenantId()).toBeNull();
    expect(service.tenantName()).toBe('Default Institution');
  });
});
