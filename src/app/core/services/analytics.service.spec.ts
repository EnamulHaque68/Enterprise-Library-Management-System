import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { AnalyticsService } from './analytics.service';
import {
  ComprehensiveAnalyticsDto,
  CirculationAnalyticsDto,
  CatalogAnalyticsDto,
  MemberAnalyticsDto,
  FinancialAnalyticsDto,
  DigitalAndEventsAnalyticsDto
} from '../models/analytics.models';

describe('AnalyticsService', () => {
  let service: AnalyticsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        AnalyticsService
      ]
    });

    service = TestBed.inject(AnalyticsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch comprehensive analytics with date range and branch parameters', () => {
    const mockComprehensive: ComprehensiveAnalyticsDto = {
      circulation: {
        circulationTrends: [{ period: '2026-11', primaryValue: 100, secondaryValue: 80 }],
        topBorrowedBooks: [{ bookId: 'b-1', title: 'Clean Architecture', author: 'Robert Martin', borrowCount: 15 }],
        loansByCategory: [{ label: 'Technology', count: 100, percentage: 100 }],
        loansByBranch: [{ label: 'Main', count: 100, percentage: 100 }],
        totalLoansInPeriod: 100,
        totalReturnsInPeriod: 80,
        averageLoanDurationDays: 14.2
      },
      catalog: {
        collectionGrowth: [],
        formatBreakdown: [{ label: 'Hardcover', count: 50, percentage: 100 }],
        languageBreakdown: [{ label: 'English', count: 50, percentage: 100 }],
        categoryBreakdown: [{ label: 'Technology', count: 50, percentage: 100 }],
        totalUniqueTitles: 30,
        totalCopies: 50
      },
      members: {
        membershipGrowth: [],
        statusBreakdown: [{ label: 'Active', count: 200, percentage: 100 }],
        membershipTypeBreakdown: [{ label: 'Student', count: 200, percentage: 100 }],
        totalMembers: 200,
        activeMembers: 200,
        activePercentage: 100
      },
      financial: {
        monthlyAssessedVsCollected: [{ period: '2026-11', primaryValue: 500, secondaryValue: 400 }],
        fineTypeBreakdown: [{ label: 'Overdue', count: 500, percentage: 100 }],
        agingBreakdown: [{ label: '<30 Days', count: 100, percentage: 100 }],
        totalAssessedAmount: 500,
        totalCollectedAmount: 400,
        totalWaivedAmount: 0,
        totalOutstandingAmount: 100
      },
      digitalAndEvents: {
        digitalAccessByFormat: [{ label: 'PDF', count: 300, percentage: 100 }],
        eventAttendanceByCategory: [{ label: 'Workshop', count: 50, percentage: 100 }],
        totalDigitalDownloads: 300,
        totalEventRegistrations: 60,
        totalEventAttendees: 50,
        eventAttendanceRate: 83.3,
        readingProgramEnrollments: 40,
        readingProgramCompletions: 25
      }
    };

    service.getComprehensiveAnalytics('2026-11-01T00:00:00Z', '2026-11-30T23:59:59Z', 'branch-1').subscribe((res) => {
      expect(res.circulation.totalLoansInPeriod).toBe(100);
      expect(res.catalog.totalCopies).toBe(50);
      expect(res.members.totalMembers).toBe(200);
      expect(res.financial.totalAssessedAmount).toBe(500);
      expect(res.digitalAndEvents.eventAttendanceRate).toBe(83.3);
    });

    const req = httpMock.expectOne((r) =>
      r.url === '/api/v1/analytics/comprehensive' &&
      r.params.get('fromDate') === '2026-11-01T00:00:00Z' &&
      r.params.get('toDate') === '2026-11-30T23:59:59Z' &&
      r.params.get('branchId') === 'branch-1'
    );
    expect(req.request.method).toBe('GET');
    req.flush(mockComprehensive);
  });

  it('should fetch financial analytics independently', () => {
    const mockFinancial: FinancialAnalyticsDto = {
      monthlyAssessedVsCollected: [],
      fineTypeBreakdown: [],
      agingBreakdown: [],
      totalAssessedAmount: 1200,
      totalCollectedAmount: 950,
      totalWaivedAmount: 50,
      totalOutstandingAmount: 200
    };

    service.getFinancialAnalytics().subscribe((res) => {
      expect(res.totalAssessedAmount).toBe(1200);
      expect(res.totalOutstandingAmount).toBe(200);
    });

    const req = httpMock.expectOne('/api/v1/analytics/financial');
    expect(req.request.method).toBe('GET');
    req.flush(mockFinancial);
  });
});
