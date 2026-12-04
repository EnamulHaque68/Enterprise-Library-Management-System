import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { SettingsService } from './settings.service';
import {
  SystemSettingDto,
  BatchUpdateSettingsRequest,
  EffectiveSettingsDto,
  LibraryPolicyDto,
  UpdateLibraryPolicyRequest
} from '../models/settings.models';

describe('SettingsService', () => {
  let service: SettingsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        SettingsService
      ]
    });

    service = TestBed.inject(SettingsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch settings by category', () => {
    const mockSettings: SystemSettingDto[] = [
      {
        id: 's-1',
        settingKey: 'General.LibraryName',
        settingValue: 'Central Library',
        dataType: 'String',
        category: 'General',
        scope: 'Tenant',
        isEncrypted: false
      }
    ];

    service.getSettingsByCategory('General').subscribe((res) => {
      expect(res.length).toBe(1);
      expect(res[0].settingKey).toBe('General.LibraryName');
    });

    const req = httpMock.expectOne('/api/v1/settings/General');
    expect(req.request.method).toBe('GET');
    req.flush(mockSettings);
  });

  it('should update settings by category', () => {
    const batchRequest: BatchUpdateSettingsRequest = {
      category: 'General',
      settings: {
        'General.LibraryName': 'Updated Library Name'
      }
    };

    service.updateSettings('General', batchRequest).subscribe((res) => {
      expect(res).toBe(true);
    });

    const req = httpMock.expectOne('/api/v1/settings/General');
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(batchRequest);
    req.flush(true);
  });

  it('should fetch effective settings hierarchy', () => {
    const mockEffective: EffectiveSettingsDto = {
      scope: 'Tenant',
      effectiveValues: {
        'General.LibraryName': 'Downtown Branch',
        'Localization.TimeZone': 'UTC'
      },
      sources: {
        'General.LibraryName': 'BranchOverride',
        'Localization.TimeZone': 'SystemDefault'
      }
    };

    service.getEffectiveSettings('branch-123').subscribe((res) => {
      expect(res.effectiveValues['General.LibraryName']).toBe('Downtown Branch');
      expect(res.sources['General.LibraryName']).toBe('BranchOverride');
    });

    const req = httpMock.expectOne((r) => r.url === '/api/v1/settings/effective');
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('branchId')).toBe('branch-123');
    req.flush(mockEffective);
  });

  it('should fetch and update library circulation policies', () => {
    const mockPolicy: LibraryPolicyDto = {
      maxLoansAllowed: 5,
      defaultLoanDurationDays: 14,
      maxRenewalCount: 2,
      renewalDurationDays: 14,
      overdueFineRatePerDay: 0.5,
      gracePeriodDays: 1,
      maxFineAmountCap: 25,
      blockBorrowingOnFinesThreshold: 10,
      maxActiveReservations: 3,
      holdPickupWindowDays: 3,
      blockRenewalOnHoldConflict: true,
      allowDuplicateReservations: false,
      scope: 'Tenant'
    };

    service.getPolicy().subscribe((res) => {
      expect(res.maxLoansAllowed).toBe(5);
      expect(res.overdueFineRatePerDay).toBe(0.5);
    });

    const getReq = httpMock.expectOne('/api/v1/policies');
    expect(getReq.request.method).toBe('GET');
    getReq.flush(mockPolicy);

    const updateRequest: UpdateLibraryPolicyRequest = {
      maxLoansAllowed: 10,
      defaultLoanDurationDays: 21,
      maxRenewalCount: 3,
      renewalDurationDays: 14,
      overdueFineRatePerDay: 1.0,
      gracePeriodDays: 2,
      maxFineAmountCap: 50,
      blockBorrowingOnFinesThreshold: 15,
      maxActiveReservations: 5,
      holdPickupWindowDays: 5,
      blockRenewalOnHoldConflict: true,
      allowDuplicateReservations: false
    };

    service.updatePolicy(updateRequest).subscribe((res) => {
      expect(res.maxLoansAllowed).toBe(10);
    });

    const putReq = httpMock.expectOne('/api/v1/policies');
    expect(putReq.request.method).toBe('PUT');
    putReq.flush({ ...mockPolicy, maxLoansAllowed: 10 });
  });
});
