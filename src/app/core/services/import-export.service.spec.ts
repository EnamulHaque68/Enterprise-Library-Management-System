import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { ImportExportService } from './import-export.service';
import { ImportPreviewDto, ImportJobDto, ExportJobDto, CreateExportRequest } from '../models/import-export.models';

describe('ImportExportService', () => {
  let service: ImportExportService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        ImportExportService
      ]
    });

    service = TestBed.inject(ImportExportService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should upload import file and return validation preview', () => {
    const mockPreview: ImportPreviewDto = {
      importJobId: 'job-123',
      entityType: 'Books',
      originalFileName: 'books.csv',
      status: 'Validated',
      conflictPolicy: 'SkipDuplicates',
      totalRows: 10,
      validRows: 9,
      invalidRows: 1,
      sampleRows: [{ Title: 'Book A', ISBN: '9781111111111' }],
      errors: [
        {
          id: 'err-1',
          rowNumber: 3,
          fieldName: 'Title',
          errorMessage: 'Title is required',
          severity: 'Error'
        }
      ]
    };

    const dummyFile = new File(['Title,ISBN\nBook A,9781111111111\n'], 'books.csv', { type: 'text/csv' });

    service.uploadImportFile('Books', 'SkipDuplicates', dummyFile).subscribe((res: ImportPreviewDto) => {
      expect(res.importJobId).toBe('job-123');
      expect(res.validRows).toBe(9);
      expect(res.invalidRows).toBe(1);
    });

    const req = httpMock.expectOne('/api/v1/imports/upload');
    expect(req.request.method).toBe('POST');
    req.flush(mockPreview);
  });

  it('should confirm import job', () => {
    const mockJob: ImportJobDto = {
      id: 'job-123',
      tenantId: 't1',
      entityType: 'Books',
      originalFileName: 'books.csv',
      fileFormat: 'CSV',
      status: 'Completed',
      conflictPolicy: 'SkipDuplicates',
      totalRows: 10,
      validRows: 9,
      invalidRows: 1,
      processedRows: 10,
      successfulRows: 9,
      failedRows: 1,
      createdAtUtc: '2026-11-28T10:00:00Z'
    };

    service.confirmImport('job-123').subscribe((res: ImportJobDto) => {
      expect(res.status).toBe('Completed');
      expect(res.successfulRows).toBe(9);
    });

    const req = httpMock.expectOne('/api/v1/imports/job-123/confirm');
    expect(req.request.method).toBe('POST');
    req.flush(mockJob);
  });

  it('should create export job', () => {
    const mockExport: ExportJobDto = {
      id: 'exp-999',
      tenantId: 't1',
      entityType: 'Books',
      fileFormat: 'CSV',
      status: 'Completed',
      fileName: 'books_export.csv',
      fileSizeBytes: 2048,
      totalRecords: 50,
      downloadUrl: '/api/v1/exports/exp-999/download',
      expiresAtUtc: '2026-11-29T10:00:00Z',
      createdAtUtc: '2026-11-28T10:00:00Z',
      isExpired: false
    };

    const request: CreateExportRequest = {
      entityType: 'Books',
      fileFormat: 'CSV'
    };

    service.createExport(request).subscribe((res: ExportJobDto) => {
      expect(res.id).toBe('exp-999');
      expect(res.status).toBe('Completed');
      expect(res.totalRecords).toBe(50);
    });

    const req = httpMock.expectOne('/api/v1/exports');
    expect(req.request.method).toBe('POST');
    req.flush(mockExport);
  });
});
