import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { CirculationService } from './circulation.service';
import {
  Loan,
  LoanDetail,
  PagedList,
  CirculationStats,
  IssueBookRequest,
  ReturnBookRequest,
  RenewLoanRequest
} from '../models/circulation.models';

describe('CirculationService', () => {
  let service: CirculationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        CirculationService
      ]
    });

    service = TestBed.inject(CirculationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should issue a book successfully', () => {
    const request: IssueBookRequest = {
      memberId: 'mem-1',
      bookCopyId: 'copy-1',
      notes: 'Standard desk checkout'
    };

    const mockLoan: Loan = {
      id: 'loan-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      memberEmail: 'john@example.com',
      bookCopyId: 'copy-1',
      copyBarcode: 'BAR-001',
      bookTitle: 'Clean Code',
      branchId: 'branch-1',
      branchName: 'Main Library',
      issueDateUtc: '2026-11-27T10:00:00Z',
      dueDateUtc: '2026-12-11T10:00:00Z',
      renewalCount: 0,
      maxRenewalsAllowed: 2,
      status: 'Active',
      isOverdue: false,
      overdueDays: 0,
      issuedBy: 'librarian'
    };

    service.issueBook(request).subscribe(res => {
      expect(res.id).toBe('loan-1');
      expect(res.status).toBe('Active');
      expect(res.bookTitle).toBe('Clean Code');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/circulation/issue');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockLoan);
  });

  it('should return a book and record condition inspection', () => {
    const request: ReturnBookRequest = {
      loanId: 'loan-1',
      conditionOnReturn: 'Good',
      damageNoted: false,
      damageFee: 0
    };

    const mockLoan: Loan = {
      id: 'loan-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      memberEmail: 'john@example.com',
      bookCopyId: 'copy-1',
      copyBarcode: 'BAR-001',
      bookTitle: 'Clean Code',
      branchId: 'branch-1',
      branchName: 'Main Library',
      issueDateUtc: '2026-11-27T10:00:00Z',
      dueDateUtc: '2026-12-11T10:00:00Z',
      returnDateUtc: '2026-11-27T12:00:00Z',
      renewalCount: 0,
      maxRenewalsAllowed: 2,
      status: 'Returned',
      isOverdue: false,
      overdueDays: 0,
      issuedBy: 'librarian',
      receivedBy: 'librarian'
    };

    service.returnBook(request).subscribe(res => {
      expect(res.status).toBe('Returned');
      expect(res.returnDateUtc).toBeDefined();
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/circulation/return');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockLoan);
  });

  it('should renew an active loan', () => {
    const request: RenewLoanRequest = {
      loanId: 'loan-1',
      notes: 'Patron extension request'
    };

    const mockLoan: Loan = {
      id: 'loan-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      memberEmail: 'john@example.com',
      bookCopyId: 'copy-1',
      copyBarcode: 'BAR-001',
      bookTitle: 'Clean Code',
      branchId: 'branch-1',
      branchName: 'Main Library',
      issueDateUtc: '2026-11-27T10:00:00Z',
      dueDateUtc: '2026-12-25T10:00:00Z',
      renewalCount: 1,
      maxRenewalsAllowed: 2,
      status: 'Active',
      isOverdue: false,
      overdueDays: 0,
      issuedBy: 'librarian'
    };

    service.renewLoan(request).subscribe(res => {
      expect(res.renewalCount).toBe(1);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/circulation/renew');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockLoan);
  });

  it('should query active loans with filter', () => {
    const mockPaged: PagedList<Loan> = {
      items: [],
      totalCount: 0,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 0,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getActiveLoans({ searchTerm: 'Clean', pageNumber: 1, pageSize: 10 }).subscribe(res => {
      expect(res.items).toEqual([]);
    });

    const req = httpMock.expectOne(r => r.url.includes('/api/v1/circulation/loans/active'));
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('searchTerm')).toBe('Clean');
    req.flush(mockPaged);
  });

  it('should fetch circulation stats', () => {
    const mockStats: CirculationStats = {
      totalActiveLoans: 15,
      totalOverdueLoans: 2,
      totalReturnedToday: 7,
      totalIssuedToday: 9,
      totalRenewedToday: 3
    };

    service.getStats().subscribe(stats => {
      expect(stats.totalActiveLoans).toBe(15);
      expect(stats.totalOverdueLoans).toBe(2);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/circulation/stats');
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });
});
