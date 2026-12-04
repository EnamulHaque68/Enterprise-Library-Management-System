export interface TimeSeriesPointDto {
  period: string;
  primaryValue: number;
  secondaryValue: number;
}

export interface DistributionItemDto {
  label: string;
  count: number;
  amount?: number | null;
  percentage: number;
}

export interface TopBorrowedBookDto {
  bookId: string;
  title: string;
  author: string;
  isbn?: string;
  borrowCount: number;
}

export interface CirculationAnalyticsDto {
  circulationTrends: TimeSeriesPointDto[];
  topBorrowedBooks: TopBorrowedBookDto[];
  loansByCategory: DistributionItemDto[];
  loansByBranch: DistributionItemDto[];
  loanStatusBreakdown?: DistributionItemDto[];
  totalLoansInPeriod: number;
  totalReturnsInPeriod: number;
  averageLoanDurationDays: number;
  activeLoansCount?: number;
  overdueLoansCount?: number;
  overdueRatePercentage?: number;
  onTimeReturnRatePercentage?: number;
  totalRenewalsInPeriod?: number;
  activeReservationsCount?: number;
  fulfilledReservationsInPeriod?: number;
  holdFulfillmentRatePercentage?: number;
  collectionTurnoverRate?: number;
}

export interface CatalogAnalyticsDto {
  collectionGrowth: TimeSeriesPointDto[];
  formatBreakdown: DistributionItemDto[];
  languageBreakdown: DistributionItemDto[];
  categoryBreakdown: DistributionItemDto[];
  copyStatusBreakdown?: DistributionItemDto[];
  conditionBreakdown?: DistributionItemDto[];
  publisherBreakdown?: DistributionItemDto[];
  totalUniqueTitles: number;
  totalCopies: number;
  availableCopiesCount?: number;
  issuedCopiesCount?: number;
  reservedCopiesCount?: number;
  maintenanceOrLostCopiesCount?: number;
  utilizationRatePercentage?: number;
  totalCollectionValue?: number;
  completedStocktakesCount?: number;
}

export interface MemberAnalyticsDto {
  membershipGrowth: TimeSeriesPointDto[];
  statusBreakdown: DistributionItemDto[];
  membershipTypeBreakdown: DistributionItemDto[];
  membersByBranch?: DistributionItemDto[];
  totalMembers: number;
  activeMembers: number;
  activePercentage: number;
  suspendedMembers?: number;
  borrowingPatronsCount?: number;
  averageLoansPerMember?: number;
  delinquentPatronsCount?: number;
  expiringSoonCount?: number;
  activeLibraryCardsCount?: number;
}

export interface FinancialAnalyticsDto {
  monthlyAssessedVsCollected: TimeSeriesPointDto[];
  fineTypeBreakdown: DistributionItemDto[];
  agingBreakdown: DistributionItemDto[];
  paymentMethodBreakdown?: DistributionItemDto[];
  totalAssessedAmount: number;
  totalCollectedAmount: number;
  totalWaivedAmount: number;
  totalOutstandingAmount: number;
  collectionRatePercentage?: number;
  waiverRatePercentage?: number;
  totalTransactionsCount?: number;
  unpaidAccountsCount?: number;
  averageFineAmount?: number;
  totalProcurementSpend?: number;
  purchaseOrdersCount?: number;
}

export interface DigitalAndEventsAnalyticsDto {
  monthlyDigitalUsage?: TimeSeriesPointDto[];
  digitalAccessByFormat: DistributionItemDto[];
  eventAttendanceByCategory: DistributionItemDto[];
  totalDigitalTitles?: number;
  totalDigitalViews?: number;
  totalDigitalDownloads: number;
  totalEventsCount?: number;
  upcomingEventsCount?: number;
  totalEventRegistrations: number;
  totalEventAttendees: number;
  eventAttendanceRate: number;
  readingProgramEnrollments: number;
  readingProgramCompletions: number;
  readingProgramCompletionRate?: number;
}

export interface ComprehensiveAnalyticsDto {
  circulation: CirculationAnalyticsDto;
  catalog: CatalogAnalyticsDto;
  members: MemberAnalyticsDto;
  financial: FinancialAnalyticsDto;
  digitalAndEvents: DigitalAndEventsAnalyticsDto;
}
