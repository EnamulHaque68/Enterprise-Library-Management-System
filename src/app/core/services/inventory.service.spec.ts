import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { InventoryService } from './inventory.service';
import {
  BookCopy,
  PagedList,
  BarcodeDetails,
  PhysicalLocation,
  InventorySummary,
  StocktakeSession
} from '../models/inventory.models';

describe('InventoryService', () => {
  let service: InventoryService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        InventoryService
      ]
    });

    service = TestBed.inject(InventoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get copies with query parameters', () => {
    const mockResponse: PagedList<BookCopy> = {
      items: [
        {
          id: 'c1',
          tenantId: 't1',
          bookId: 'b1',
          bookTitle: 'Clean Code',
          branchId: 'br1',
          branchName: 'Main Branch',
          accessionNumber: 'ACC-2026-00001',
          barcode: 'BC100234',
          status: 'Available',
          condition: 'New',
          price: 49.99,
          acquisitionDate: '2026-11-26T10:00:00Z',
          isActive: true,
          createdAtUtc: '2026-11-26T10:00:00Z'
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getCopies({ pageNumber: 1, pageSize: 10, search: 'Clean' }).subscribe((res) => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].accessionNumber).toBe('ACC-2026-00001');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/book-copies') && r.params.get('search') === 'Clean');
    expect(req.request.method).toBe('GET');
    req.flush(mockResponse);
  });

  it('should get copy by barcode', () => {
    const mockCopy: BookCopy = {
      id: 'c1',
      tenantId: 't1',
      bookId: 'b1',
      bookTitle: 'Domain-Driven Design',
      branchId: 'br1',
      branchName: 'Downtown Branch',
      accessionNumber: 'ACC-2026-00002',
      barcode: 'BC999888',
      status: 'Available',
      condition: 'Good',
      price: 55.00,
      acquisitionDate: '2026-11-26T10:00:00Z',
      isActive: true,
      createdAtUtc: '2026-11-26T10:00:00Z'
    };

    service.getCopyByBarcode('BC999888').subscribe((res) => {
      expect(res.barcode).toBe('BC999888');
      expect(res.bookTitle).toBe('Domain-Driven Design');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/book-copies/by-barcode/BC999888'));
    expect(req.request.method).toBe('GET');
    req.flush(mockCopy);
  });

  it('should create physical book copy', () => {
    const mockCopy: BookCopy = {
      id: 'c2',
      tenantId: 't1',
      bookId: 'b1',
      bookTitle: 'Refactoring',
      branchId: 'br1',
      branchName: 'Main Branch',
      accessionNumber: 'ACC-2026-00003',
      barcode: 'BC777666',
      status: 'Available',
      condition: 'Good',
      price: 45.0,
      acquisitionDate: '2026-11-26T10:00:00Z',
      isActive: true,
      createdAtUtc: '2026-11-26T10:00:00Z'
    };

    service.createCopy({ bookId: 'b1', branchId: 'br1', price: 45.0 }).subscribe((res) => {
      expect(res.id).toBe('c2');
      expect(res.accessionNumber).toBe('ACC-2026-00003');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/book-copies'));
    expect(req.request.method).toBe('POST');
    req.flush(mockCopy);
  });

  it('should update copy status', () => {
    const updatedCopy: BookCopy = {
      id: 'c1',
      tenantId: 't1',
      bookId: 'b1',
      bookTitle: 'Refactoring',
      branchId: 'br1',
      branchName: 'Main Branch',
      accessionNumber: 'ACC-2026-00003',
      barcode: 'BC777666',
      status: 'UnderRepair',
      condition: 'Damaged',
      price: 45.0,
      acquisitionDate: '2026-11-26T10:00:00Z',
      isActive: true,
      createdAtUtc: '2026-11-26T10:00:00Z'
    };

    service.updateStatus('c1', { status: 'UnderRepair', reason: 'Spine repair' }).subscribe((res) => {
      expect(res.status).toBe('UnderRepair');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/book-copies/c1/status'));
    expect(req.request.method).toBe('PATCH');
    req.flush(updatedCopy);
  });

  it('should get barcode details', () => {
    const mockBarcode: BarcodeDetails = {
      barcode: 'BC123456',
      bookCopyId: 'c1',
      accessionNumber: 'ACC-001',
      bookId: 'b1',
      bookTitle: 'Test Book',
      branchId: 'br1',
      branchName: 'Central',
      status: 'Available',
      condition: 'Good'
    };

    service.getBarcodeDetails('BC123456').subscribe((res) => {
      expect(res.barcode).toBe('BC123456');
      expect(res.status).toBe('Available');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/barcodes/BC123456'));
    expect(req.request.method).toBe('GET');
    req.flush(mockBarcode);
  });

  it('should get inventory summary', () => {
    const mockSummary: InventorySummary = {
      totalCopies: 100,
      availableCopies: 80,
      issuedCopies: 15,
      reservedCopies: 2,
      underRepairCopies: 1,
      lostCopies: 1,
      damagedCopies: 1,
      withdrawnCopies: 0,
      inTransitCopies: 0,
      branchSummaries: []
    };

    service.getInventorySummary().subscribe((res) => {
      expect(res.totalCopies).toBe(100);
      expect(res.availableCopies).toBe(80);
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/inventory/summary'));
    expect(req.request.method).toBe('GET');
    req.flush(mockSummary);
  });

  it('should create stocktake session', () => {
    const mockSession: StocktakeSession = {
      id: 's1',
      tenantId: 't1',
      branchId: 'br1',
      branchName: 'Main',
      title: 'Annual Audit 2026',
      startedAtUtc: '2026-11-26T10:00:00Z',
      status: 'InProgress',
      totalExpected: 50,
      totalScanned: 0,
      matchedCount: 0,
      misplacedCount: 0,
      missingCount: 50,
      unexpectedCount: 0
    };

    service.createStocktake({ branchId: 'br1', title: 'Annual Audit 2026' }).subscribe((res) => {
      expect(res.title).toBe('Annual Audit 2026');
      expect(res.status).toBe('InProgress');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/stocktakes'));
    expect(req.request.method).toBe('POST');
    req.flush(mockSession);
  });
});
