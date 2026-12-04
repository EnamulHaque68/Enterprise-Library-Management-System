import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { ReservationService } from './reservation.service';
import {
  Reservation,
  ReservationDetail,
  CreateReservationRequest,
  CancelReservationRequest,
  AllocateReservationRequest,
  FulfillReservationRequest,
  ReservationQueueSummary,
  ReservationStats
} from '../models/reservation.models';
import { Loan, PagedList } from '../models/circulation.models';

describe('ReservationService', () => {
  let service: ReservationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        ReservationService
      ]
    });

    service = TestBed.inject(ReservationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should create a reservation', () => {
    const request: CreateReservationRequest = {
      bookId: 'book-1',
      memberBarcodeOrNumber: 'MEM-001',
      notes: 'Hold for patron'
    };

    const mockRes: Reservation = {
      id: 'res-1',
      tenantId: 'tenant-1',
      bookId: 'book-1',
      bookTitle: 'Structure and Interpretation of Computer Programs',
      memberId: 'mem-1',
      memberName: 'Alan Kay',
      membershipNumber: 'MEM-001',
      memberEmail: 'alan@smalltalk.org',
      branchId: 'branch-1',
      branchName: 'Main Library',
      reservedDateUtc: '2026-11-27T10:00:00Z',
      queuePosition: 1,
      status: 'Queued'
    };

    service.createReservation(request).subscribe(res => {
      expect(res.id).toBe('res-1');
      expect(res.queuePosition).toBe(1);
      expect(res.status).toBe('Queued');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/reservations');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockRes);
  });

  it('should allocate a physical copy to reservation', () => {
    const request: AllocateReservationRequest = {
      copyBarcode: 'BAR-001',
      holdDurationDays: 3
    };

    const mockRes: Reservation = {
      id: 'res-1',
      tenantId: 'tenant-1',
      bookId: 'book-1',
      bookTitle: 'SICP',
      memberId: 'mem-1',
      memberName: 'Alan Kay',
      membershipNumber: 'MEM-001',
      memberEmail: 'alan@smalltalk.org',
      branchId: 'branch-1',
      branchName: 'Main Library',
      reservedDateUtc: '2026-11-27T10:00:00Z',
      queuePosition: 1,
      status: 'ReadyForPickup',
      allocatedCopyBarcode: 'BAR-001'
    };

    service.allocateCopy('res-1', request).subscribe(res => {
      expect(res.status).toBe('ReadyForPickup');
      expect(res.allocatedCopyBarcode).toBe('BAR-001');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/reservations/res-1/allocate');
    expect(req.request.method).toBe('POST');
    req.flush(mockRes);
  });

  it('should fulfill a reservation and return loan record', () => {
    const request: FulfillReservationRequest = {
      notes: 'Patron picked up at desk'
    };

    const mockLoan: Loan = {
      id: 'loan-1',
      tenantId: 'tenant-1',
      memberId: 'mem-1',
      memberName: 'Alan Kay',
      membershipNumber: 'MEM-001',
      memberEmail: 'alan@smalltalk.org',
      bookCopyId: 'copy-1',
      copyBarcode: 'BAR-001',
      bookTitle: 'SICP',
      branchId: 'branch-1',
      branchName: 'Main Library',
      issueDateUtc: '2026-11-27T12:00:00Z',
      dueDateUtc: '2026-12-11T12:00:00Z',
      renewalCount: 0,
      maxRenewalsAllowed: 2,
      status: 'Active',
      isOverdue: false,
      overdueDays: 0,
      issuedBy: 'librarian'
    };

    service.fulfillReservation('res-1', request).subscribe(loan => {
      expect(loan.id).toBe('loan-1');
      expect(loan.status).toBe('Active');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/reservations/res-1/fulfill');
    expect(req.request.method).toBe('POST');
    req.flush(mockLoan);
  });

  it('should cancel an active reservation', () => {
    const request: CancelReservationRequest = {
      reason: 'No longer needed'
    };

    const mockRes: Reservation = {
      id: 'res-1',
      tenantId: 'tenant-1',
      bookId: 'book-1',
      bookTitle: 'SICP',
      memberId: 'mem-1',
      memberName: 'Alan Kay',
      membershipNumber: 'MEM-001',
      memberEmail: 'alan@smalltalk.org',
      branchId: 'branch-1',
      branchName: 'Main Library',
      reservedDateUtc: '2026-11-27T10:00:00Z',
      queuePosition: 1,
      status: 'Cancelled',
      cancellationReason: 'No longer needed'
    };

    service.cancelReservation('res-1', request).subscribe(res => {
      expect(res.status).toBe('Cancelled');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/reservations/res-1/cancel');
    expect(req.request.method).toBe('POST');
    req.flush(mockRes);
  });

  it('should fetch reservation queue for a book', () => {
    const mockSummary: ReservationQueueSummary = {
      bookId: 'book-1',
      bookTitle: 'SICP',
      totalWaitingInQueue: 3,
      totalAllocated: 1,
      waitingReservations: []
    };

    service.getQueueByBook('book-1').subscribe(summary => {
      expect(summary.totalWaitingInQueue).toBe(3);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/reservations/book/book-1/queue');
    expect(req.request.method).toBe('GET');
    req.flush(mockSummary);
  });
});
