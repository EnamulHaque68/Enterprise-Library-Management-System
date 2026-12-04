import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { AuditService } from './audit.service';
import { PagedAuditLogResult, AuditLogDto } from '../models/audit.models';

describe('AuditService', () => {
  let service: AuditService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        AuditService
      ]
    });

    service = TestBed.inject(AuditService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should query audit logs with filter params', () => {
    const mockResult: PagedAuditLogResult = {
      items: [
        {
          id: 'log-1',
          tenantId: 'tenant-1',
          userId: 'user-1',
          userName: 'librarian1',
          action: 'Create',
          entityType: 'Book',
          entityId: 'b-101',
          timestampUtc: '2026-11-29T06:00:00Z'
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 25,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getAuditLogs({ action: 'Create', entityType: 'Book', pageNumber: 1, pageSize: 25 }).subscribe((res) => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].action).toBe('Create');
      expect(res.items[0].entityType).toBe('Book');
    });

    const req = httpMock.expectOne((r) => r.url === '/api/v1/audit-logs');
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('action')).toBe('Create');
    expect(req.request.params.get('entityType')).toBe('Book');
    req.flush(mockResult);
  });

  it('should fetch audit log by ID', () => {
    const mockLog: AuditLogDto = {
      id: 'log-123',
      tenantId: 'tenant-1',
      action: 'Update',
      entityType: 'Member',
      entityId: 'm-55',
      oldValuesJson: '{"name":"Old"}',
      newValuesJson: '{"name":"New"}',
      timestampUtc: '2026-11-29T06:30:00Z'
    };

    service.getAuditLogById('log-123').subscribe((res) => {
      expect(res.id).toBe('log-123');
      expect(res.action).toBe('Update');
    });

    const req = httpMock.expectOne('/api/v1/audit-logs/log-123');
    expect(req.request.method).toBe('GET');
    req.flush(mockLog);
  });

  it('should request CSV export blob', () => {
    const mockBlob = new Blob(['AuditId,Action\n1,Create'], { type: 'text/csv' });

    service.exportAuditLogs({ action: 'Create' }).subscribe((blob) => {
      expect(blob).toBeTruthy();
      expect(blob.type).toBe('text/csv');
    });

    const req = httpMock.expectOne('/api/v1/audit-logs/export');
    expect(req.request.method).toBe('POST');
    req.flush(mockBlob);
  });
});
