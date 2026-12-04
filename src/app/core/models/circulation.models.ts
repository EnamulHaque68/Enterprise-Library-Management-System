export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface Loan {
  id: string;
  tenantId: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  memberEmail: string;
  bookCopyId: string;
  copyBarcode: string;
  accessionNumber?: string;
  bookTitle: string;
  bookIsbn?: string;
  bookCoverImageUrl?: string;
  branchId: string;
  branchName: string;
  issueDateUtc: string;
  dueDateUtc: string;
  returnDateUtc?: string;
  renewalCount: number;
  maxRenewalsAllowed: number;
  status: string; // Active, Returned, Overdue, Lost, ClaimedReturned
  isOverdue: boolean;
  overdueDays: number;
  issuedBy: string;
  receivedBy?: string;
  notes?: string;
  rowVersion?: string;
}

export interface LoanRenewal {
  id: string;
  loanId: string;
  oldDueDateUtc: string;
  newDueDateUtc: string;
  renewalDateUtc: string;
  renewedBy: string;
  notes?: string;
}

export interface ReturnInspection {
  id: string;
  loanId: string;
  bookCopyId: string;
  conditionOnReturn: string;
  damageNoted: boolean;
  damageFee: number;
  inspectedBy: string;
  inspectedAtUtc: string;
  notes?: string;
}

export interface LoanDetail extends Loan {
  renewals: LoanRenewal[];
  returnInspection?: ReturnInspection;
}

export interface LoanFilterRequest {
  searchTerm?: string;
  memberId?: string;
  bookCopyId?: string;
  branchId?: string;
  status?: string;
  isOverdue?: boolean;
  dueDateFrom?: string;
  dueDateTo?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface IssueBookRequest {
  memberId?: string;
  memberBarcodeOrNumber?: string;
  bookCopyId?: string;
  copyBarcode?: string;
  branchId?: string;
  dueDateOverride?: string;
  notes?: string;
}

export interface ReturnBookRequest {
  loanId?: string;
  bookCopyId?: string;
  copyBarcode?: string;
  conditionOnReturn: string;
  damageNoted?: boolean;
  damageFee?: number;
  notes?: string;
}

export interface RenewLoanRequest {
  loanId?: string;
  copyBarcode?: string;
  newDueDateOverride?: string;
  notes?: string;
}

export interface CirculationStats {
  totalActiveLoans: number;
  totalOverdueLoans: number;
  totalReturnedToday: number;
  totalIssuedToday: number;
  totalRenewedToday: number;
}
