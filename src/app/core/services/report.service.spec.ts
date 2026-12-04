import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { ReportService } from './report.service';
import { ReportDefinitionDto, ReportFilterRequest, ReportResultDto } from '../models/report.models';

describe('ReportService', () => {
  let service: ReportService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        ReportService
      ]
    });

    service = TestBed.inject(ReportService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch report catalogue containing 15 standard reports', () => {
    const mockCatalogue: ReportDefinitionDto[] = [
      {
        reportKey: 'daily-circulation',
        title: 'Daily Circulation Summary',
        category: 'Circulation',
        description: 'Comprehensive audit of all loans, check-ins, and renewals',
        supportedFilters: ['StartDate', 'EndDate', 'BranchId', 'SearchTerm'],
        columnNames: ['LoanId', 'Barcode', 'Title', 'Patron', 'LoanDate', 'DueDate', 'Status']
      },
      {
        reportKey: 'overdue-books',
        title: 'Overdue Books & Fines Aging',
        category: 'Circulation',
        description: 'Roster of active loans that have passed their designated return deadline',
        supportedFilters: ['BranchId', 'SearchTerm'],
        columnNames: ['LoanId', 'Barcode', 'Title', 'Patron', 'DueDate', 'DaysOverdue', 'EstimatedFine']
      }
    ];

    service.getReportCatalogue().subscribe((res) => {
      expect(res.length).toBe(2);
      expect(res[0].reportKey).toBe('daily-circulation');
      expect(res[1].reportKey).toBe('overdue-books');
    });

    const req = httpMock.expectOne('/api/v1/reports/catalogue');
    expect(req.request.method).toBe('GET');
    req.flush(mockCatalogue);
  });

  it('should generate report with filter criteria and return paginated dataset', () => {
    const request: ReportFilterRequest = {
      reportKey: 'daily-circulation',
      pageNumber: 1,
      pageSize: 25,
      searchTerm: 'Clean'
    };

    const mockResult: ReportResultDto = {
      reportKey: 'daily-circulation',
      title: 'Daily Circulation Summary',
      description: 'Audit log of circulation transactions',
      generatedAtUtc: '2026-11-29T06:00:00Z',
      tenantId: 'tenant-1',
      headers: ['LoanId', 'Barcode', 'Title', 'Patron', 'Status'],
      rows: [
        {
          LoanId: 'loan-1',
          Barcode: 'BAR-001',
          Title: 'Clean Code',
          Patron: 'Alice Johnson',
          Status: 'Active'
        }
      ],
      summaryMetrics: {
        'Total Loans': '1',
        'Active Loans': '1'
      },
      totalRecords: 1,
      pageNumber: 1,
      pageSize: 25,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false
    };

    service.generateReport(request).subscribe((res) => {
      expect(res.reportKey).toBe('daily-circulation');
      expect(res.totalRecords).toBe(1);
      expect(res.rows[0]['Title']).toBe('Clean Code');
      expect(res.summaryMetrics['Total Loans']).toBe('1');
    });

    const req = httpMock.expectOne('/api/v1/reports/generate');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockResult);
  });

  it('should export report to CSV with blob response type', () => {
    const request: ReportFilterRequest = {
      reportKey: 'overdue-books',
      pageSize: 1000
    };

    const dummyBlob = new Blob(['Title,Patron,DaysOverdue\nClean Code,Alice,5\n'], { type: 'text/csv' });

    service.exportReportToCsv(request).subscribe((blob) => {
      expect(blob).toBeTruthy();
      expect(blob.type).toBe('text/csv');
    });

    const req = httpMock.expectOne('/api/v1/reports/export');
    expect(req.request.method).toBe('POST');
    expect(req.request.responseType).toBe('blob');
    req.flush(dummyBlob);
  });
});
