export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface FineChargeDto {
  id: string;
  tenantId: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  memberEmail: string;
  loanId?: string;
  bookTitle?: string;
  copyBarcode?: string;
  amount: number;
  paidAmount: number;
  waivedAmount: number;
  remainingAmount: number;
  reason: string; // Overdue, Damage, LostBook, CardReplacement, Other
  status: string; // Unpaid, PartiallyPaid, Paid, Waived, Cancelled
  chargeDateUtc: string;
  description?: string;
  notes?: string;
  rowVersion?: string;
}

export interface FineChargeDetailDto extends FineChargeDto {
  allocations: PaymentAllocationDto[];
  adjustments: FineAdjustmentDto[];
}

export interface FineAdjustmentDto {
  id: string;
  fineChargeId: string;
  adjustmentType: string;
  amount: number;
  reason: string;
  adjustedBy?: string;
  adjustedAtUtc: string;
}

export interface PaymentDto {
  id: string;
  tenantId: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  amount: number;
  paymentMethod: string;
  transactionReference?: string;
  paymentDateUtc: string;
  receivedBy?: string;
  status: string;
  receiptNumber: string;
  notes?: string;
  rowVersion?: string;
}

export interface PaymentDetailDto extends PaymentDto {
  allocations: PaymentAllocationDto[];
}

export interface PaymentAllocationDto {
  id: string;
  paymentId: string;
  fineChargeId: string;
  allocatedAmount: number;
  allocatedAtUtc: string;
  fineReason: string;
  bookTitle?: string;
}

export interface AssessFineRequest {
  memberId?: string;
  memberBarcodeOrNumber?: string;
  loanId?: string;
  amount: number;
  reason: string;
  description?: string;
  notes?: string;
}

export interface WaiveFineRequest {
  amount?: number;
  reason: string;
  adjustmentType?: string;
}

export interface RecordPaymentRequest {
  memberId?: string;
  memberBarcodeOrNumber?: string;
  amount: number;
  paymentMethod: string;
  transactionReference?: string;
  notes?: string;
  specificFineChargeId?: string;
}

export interface FineFilterRequest {
  searchTerm?: string;
  memberId?: string;
  loanId?: string;
  reason?: string;
  status?: string;
  unpaidOnly?: boolean;
  pageNumber: number;
  pageSize: number;
}

export interface PaymentFilterRequest {
  searchTerm?: string;
  memberId?: string;
  paymentMethod?: string;
  startDateUtc?: string;
  endDateUtc?: string;
  pageNumber: number;
  pageSize: number;
}

export interface PaymentReceiptDto {
  receiptNumber: string;
  tenantName: string;
  paymentDateUtc: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  amount: number;
  paymentMethod: string;
  transactionReference?: string;
  receivedBy?: string;
  notes?: string;
  memberRemainingBalance: number;
  lines: PaymentReceiptLineDto[];
}

export interface PaymentReceiptLineDto {
  fineChargeId: string;
  reason: string;
  bookTitle?: string;
  chargeTotalAmount: number;
  amountAllocated: number;
  remainingOnCharge: number;
}

export interface FineCalculationResultDto {
  loanId: string;
  daysOverdue: number;
  gracePeriodDays: number;
  chargeableDays: number;
  dailyRate: number;
  maxFineAmount: number;
  calculatedFineAmount: number;
}

export interface MemberFinancialSummaryDto {
  memberId: string;
  memberName: string;
  membershipNumber: string;
  totalOutstandingBalance: number;
  totalPaidAmount: number;
  totalWaivedAmount: number;
  unpaidFinesCount: number;
  maxFineThreshold: number;
  canBorrow: boolean;
}

export interface FinanceStatsDto {
  totalOutstandingFines: number;
  totalCollectedToday: number;
  totalWaivedToday: number;
  totalUnpaidChargesCount: number;
  totalPaymentsTodayCount: number;
}
