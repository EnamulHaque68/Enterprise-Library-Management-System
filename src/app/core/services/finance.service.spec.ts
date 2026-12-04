import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { FinanceService } from './finance.service';
import {
  FineChargeDto,
  PaymentDto,
  AssessFineRequest,
  WaiveFineRequest,
  RecordPaymentRequest,
  FinanceStatsDto
} from '../models/finance.models';

describe('FinanceService', () => {
  let service: FinanceService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        FinanceService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(FinanceService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should assess fine via POST', () => {
    const mockRequest: AssessFineRequest = {
      memberId: 'mem-123',
      amount: 15.50,
      reason: 'Damage',
      description: 'Water damaged cover'
    };

    const mockResponse: FineChargeDto = {
      id: 'fine-1',
      tenantId: 'tenant-1',
      memberId: 'mem-123',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      memberEmail: 'john@example.com',
      amount: 15.50,
      paidAmount: 0,
      waivedAmount: 0,
      remainingAmount: 15.50,
      reason: 'Damage',
      status: 'Unpaid',
      chargeDateUtc: new Date().toISOString()
    };

    service.assessFine(mockRequest).subscribe(fine => {
      expect(fine).toEqual(mockResponse);
      expect(fine.amount).toBe(15.50);
      expect(fine.reason).toBe('Damage');
    });

    const req = httpTesting.expectOne('/api/v1/finance/fines');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(mockRequest);
    req.flush(mockResponse);
  });

  it('should waive fine via POST', () => {
    const fineId = 'fine-123';
    const mockRequest: WaiveFineRequest = {
      amount: 5.00,
      reason: 'Administrative waiver for student'
    };

    const mockResponse: FineChargeDto = {
      id: fineId,
      tenantId: 'tenant-1',
      memberId: 'mem-123',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      memberEmail: 'john@example.com',
      amount: 15.50,
      paidAmount: 0,
      waivedAmount: 5.00,
      remainingAmount: 10.50,
      reason: 'Damage',
      status: 'PartiallyPaid',
      chargeDateUtc: new Date().toISOString()
    };

    service.waiveFine(fineId, mockRequest).subscribe(fine => {
      expect(fine.waivedAmount).toBe(5.00);
      expect(fine.remainingAmount).toBe(10.50);
    });

    const req = httpTesting.expectOne(`/api/v1/finance/fines/${fineId}/waive`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(mockRequest);
    req.flush(mockResponse);
  });

  it('should record payment via POST', () => {
    const mockRequest: RecordPaymentRequest = {
      memberId: 'mem-123',
      amount: 25.00,
      paymentMethod: 'Cash',
      notes: 'Paid at desk'
    };

    const mockResponse: PaymentDto = {
      id: 'pay-1',
      tenantId: 'tenant-1',
      memberId: 'mem-123',
      memberName: 'John Doe',
      membershipNumber: 'MEM-001',
      amount: 25.00,
      paymentMethod: 'Cash',
      paymentDateUtc: new Date().toISOString(),
      status: 'Completed',
      receiptNumber: 'REC-20261127-ABC123'
    };

    service.recordPayment(mockRequest).subscribe(payment => {
      expect(payment).toEqual(mockResponse);
      expect(payment.receiptNumber).toBe('REC-20261127-ABC123');
      expect(payment.amount).toBe(25.00);
    });

    const req = httpTesting.expectOne('/api/v1/finance/payments');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(mockRequest);
    req.flush(mockResponse);
  });

  it('should fetch financial stats via GET', () => {
    const mockStats: FinanceStatsDto = {
      totalOutstandingFines: 1250.75,
      totalCollectedToday: 340.00,
      totalWaivedToday: 25.00,
      totalUnpaidChargesCount: 42,
      totalPaymentsTodayCount: 14
    };

    service.getStats().subscribe(stats => {
      expect(stats.totalOutstandingFines).toBe(1250.75);
      expect(stats.totalCollectedToday).toBe(340.00);
      expect(stats.totalUnpaidChargesCount).toBe(42);
    });

    const req = httpTesting.expectOne('/api/v1/finance/stats');
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });

  it('should calculate overdue fine via GET', () => {
    const loanId = 'loan-999';
    service.calculateOverdueFine(loanId).subscribe(calc => {
      expect(calc.daysOverdue).toBe(5);
      expect(calc.calculatedFineAmount).toBe(2.50);
    });

    const req = httpTesting.expectOne(`/api/v1/finance/calculate-overdue/${loanId}`);
    expect(req.request.method).toBe('GET');
    req.flush({
      loanId,
      daysOverdue: 5,
      gracePeriodDays: 0,
      chargeableDays: 5,
      dailyRate: 0.50,
      maxFineAmount: 20.00,
      calculatedFineAmount: 2.50
    });
  });
});
