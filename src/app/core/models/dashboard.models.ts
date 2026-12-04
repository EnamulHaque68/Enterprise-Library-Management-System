export interface SystemHealthSummaryDto {
  overallStatus: string; // Operational, Degraded, Critical
  databaseHealthy: boolean;
  backgroundWorkersHealthy: boolean;
  fileStorageHealthy: boolean;
  databaseLatencyMs: number;
  lastCheckedUtc: string;
}

export interface TenantSummaryMetricDto {
  tenantId: string;
  identifier: string;
  name: string;
  status: string;
  usersCount: number;
  booksCount: number;
  createdAtUtc: string;
}

export interface PlatformAdminDashboardDto {
  totalTenants: number;
  activeTenants: number;
  suspendedTenants: number;
  totalInstitutions: number;
  totalLibraries: number;
  totalBranches: number;
  totalPlatformUsers: number;
  totalGlobalBooks: number;
  totalGlobalCopies: number;
  systemHealth: SystemHealthSummaryDto;
  recentTenants: TenantSummaryMetricDto[];
}

export interface BranchOperationalSummaryDto {
  branchId: string;
  branchName: string;
  branchCode: string;
  totalCopies: number;
  availableCopies: number;
  activeLoans: number;
  overdueLoans: number;
  readyHolds: number;
  registeredStaffCount: number;
}

export interface InstitutionAdminDashboardDto {
  tenantId: string;
  tenantName: string;
  totalCatalogTitles: number;
  totalPhysicalCopies: number;
  totalAvailableCopies: number;
  totalBorrowedCopies: number;
  totalReservedCopies: number;
  totalLostOrDamagedCopies: number;
  totalMembers: number;
  activeMembers: number;
  expiredMembers: number;
  issuesToday: number;
  returnsToday: number;
  renewalsToday: number;
  totalActiveLoans: number;
  totalOverdueLoans: number;
  overdueRatePercentage: number;
  totalPendingReservations: number;
  totalHoldsReadyForPickup: number;
  totalOutstandingFines: number;
  totalCollectedFines: number;
  totalWaivedFines: number;
  totalDigitalResources: number;
  totalDigitalAccessEvents: number;
  branchSummaries: BranchOperationalSummaryDto[];
}

export interface OverdueAlertDto {
  loanId: string;
  memberName: string;
  memberNumber: string;
  bookTitle: string;
  barcode: string;
  dueDateUtc: string;
  daysOverdue: number;
  currentFine: number;
}

export interface ReadyHoldDeskItemDto {
  reservationId: string;
  memberName: string;
  memberNumber: string;
  bookTitle: string;
  barcode: string;
  holdReadySinceUtc: string;
  holdShelfExpiryDateUtc: string;
}

export interface UpcomingDeskEventDto {
  eventId: string;
  title: string;
  startDateTimeUtc: string;
  venue: string;
  registeredCount: number;
  maxCapacity: number;
}

export interface LibrarianDashboardDto {
  branchId: string;
  branchName: string;
  issuesToday: number;
  returnsToday: number;
  renewalsToday: number;
  totalBranchCopies: number;
  availableBranchCopies: number;
  readyHoldsCount: number;
  pendingHoldsCount: number;
  overdueLoansCount: number;
  topOverdueAlerts: OverdueAlertDto[];
  readyHoldShelfItems: ReadyHoldDeskItemDto[];
  upcomingEvents: UpcomingDeskEventDto[];
}
