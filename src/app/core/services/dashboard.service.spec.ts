import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { DashboardService } from './dashboard.service';
import {
  PlatformAdminDashboardDto,
  InstitutionAdminDashboardDto,
  LibrarianDashboardDto
} from '../models/dashboard.models';

describe('DashboardService', () => {
  let service: DashboardService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        DashboardService
      ]
    });

    service = TestBed.inject(DashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch Platform Admin Dashboard data', () => {
    const mockPlatform: PlatformAdminDashboardDto = {
      totalTenants: 12,
      activeTenants: 10,
      suspendedTenants: 2,
      totalInstitutions: 15,
      totalLibraries: 20,
      totalBranches: 45,
      totalPlatformUsers: 450,
      totalGlobalBooks: 25000,
      totalGlobalCopies: 75000,
      systemHealth: {
        overallStatus: 'Operational',
        databaseHealthy: true,
        backgroundWorkersHealthy: true,
        fileStorageHealthy: true,
        databaseLatencyMs: 4.2,
        lastCheckedUtc: '2026-11-29T00:00:00Z'
      },
      recentTenants: [
        {
          tenantId: 'tenant-1',
          identifier: 'UNIV-TECH',
          name: 'Tech University',
          status: 'Active',
          usersCount: 150,
          booksCount: 12000,
          createdAtUtc: '2026-01-01T00:00:00Z'
        }
      ]
    };

    service.getPlatformAdminDashboard().subscribe((res) => {
      expect(res.totalTenants).toBe(12);
      expect(res.activeTenants).toBe(10);
      expect(res.recentTenants.length).toBe(1);
      expect(res.recentTenants[0].identifier).toBe('UNIV-TECH');
    });

    const req = httpMock.expectOne('/api/v1/dashboards/platform');
    expect(req.request.method).toBe('GET');
    req.flush(mockPlatform);
  });

  it('should fetch Institution Admin Dashboard data', () => {
    const mockInstitution: InstitutionAdminDashboardDto = {
      tenantId: 'tenant-1',
      tenantName: 'Tech University',
      totalCatalogTitles: 5200,
      totalPhysicalCopies: 14000,
      totalAvailableCopies: 12000,
      totalBorrowedCopies: 1800,
      totalReservedCopies: 150,
      totalLostOrDamagedCopies: 50,
      totalMembers: 1250,
      activeMembers: 1100,
      expiredMembers: 150,
      issuesToday: 45,
      returnsToday: 30,
      renewalsToday: 12,
      totalActiveLoans: 310,
      totalOverdueLoans: 25,
      overdueRatePercentage: 8.06,
      totalPendingReservations: 14,
      totalHoldsReadyForPickup: 8,
      totalOutstandingFines: 450.50,
      totalCollectedFines: 1200.00,
      totalWaivedFines: 50.00,
      totalDigitalResources: 300,
      totalDigitalAccessEvents: 1500,
      branchSummaries: [
        {
          branchId: 'b-1',
          branchName: 'Main Branch',
          branchCode: 'MB-01',
          totalCopies: 8000,
          availableCopies: 7000,
          activeLoans: 200,
          overdueLoans: 15,
          readyHolds: 5,
          registeredStaffCount: 4
        }
      ]
    };

    service.getInstitutionAdminDashboard().subscribe((res) => {
      expect(res.totalCatalogTitles).toBe(5200);
      expect(res.totalActiveLoans).toBe(310);
      expect(res.branchSummaries[0].branchName).toBe('Main Branch');
    });

    const req = httpMock.expectOne('/api/v1/dashboards/institution');
    expect(req.request.method).toBe('GET');
    req.flush(mockInstitution);
  });

  it('should fetch Librarian Desk Dashboard with optional branchId', () => {
    const mockLibrarian: LibrarianDashboardDto = {
      branchId: 'branch-north',
      branchName: 'North Wing',
      issuesToday: 42,
      returnsToday: 38,
      renewalsToday: 7,
      totalBranchCopies: 5000,
      availableBranchCopies: 4500,
      readyHoldsCount: 5,
      pendingHoldsCount: 3,
      overdueLoansCount: 3,
      topOverdueAlerts: [
        {
          loanId: 'loan-1',
          memberName: 'Jane Smith',
          memberNumber: 'MEM-001',
          bookTitle: 'Design Patterns',
          barcode: 'BAR-001',
          dueDateUtc: '2026-11-20T00:00:00Z',
          daysOverdue: 9,
          currentFine: 9.00
        }
      ],
      readyHoldShelfItems: [
        {
          reservationId: 'res-1',
          memberName: 'John Doe',
          memberNumber: 'MEM-002',
          bookTitle: 'Clean Code',
          barcode: 'BAR-002',
          holdReadySinceUtc: '2026-11-28T00:00:00Z',
          holdShelfExpiryDateUtc: '2026-11-30T18:00:00Z'
        }
      ],
      upcomingEvents: []
    };

    const branchId = 'branch-north';
    service.getLibrarianDashboard(branchId).subscribe((res) => {
      expect(res.issuesToday).toBe(42);
      expect(res.readyHoldShelfItems.length).toBe(1);
      expect(res.topOverdueAlerts[0].daysOverdue).toBe(9);
    });

    const req = httpMock.expectOne(`/api/v1/dashboards/librarian?branchId=${branchId}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockLibrarian);
  });
});
