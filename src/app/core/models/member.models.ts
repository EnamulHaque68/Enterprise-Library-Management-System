export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface Member {
  id: string;
  tenantId: string;
  userId?: string;
  institutionId?: string;
  institutionName?: string;
  branchId?: string;
  branchName?: string;
  membershipTypeId: string;
  membershipTypeName: string;
  membershipTypeCode: string;
  membershipNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  dateOfBirth?: string;
  memberCategory: string;
  status: string;
  membershipStartDate: string;
  membershipExpiryDate: string;
  totalActiveLoans: number;
  overdueLoansCount: number;
  outstandingFineBalance: number;
  notes?: string;
  hasPortalAccess: boolean;
  primaryCardBarcode?: string;
  createdAtUtc: string;
  lastModifiedAtUtc?: string;
}

export interface MemberDetail extends Member {
  userEmail?: string;
  userUsername?: string;
  libraryCards: LibraryCard[];
  statusHistories: MemberStatusHistory[];
  renewals: MembershipRenewal[];
}

export interface MemberFilterRequest {
  searchTerm?: string;
  status?: string;
  memberCategory?: string;
  membershipTypeId?: string;
  branchId?: string;
  institutionId?: string;
  isExpired?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface CreateMemberRequest {
  institutionId?: string;
  branchId?: string;
  membershipTypeId: string;
  membershipNumber?: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  dateOfBirth?: string;
  memberCategory: string;
  membershipStartDate?: string;
  notes?: string;
  initialCardBarcode?: string;
  linkToUserId?: string;
}

export interface UpdateMemberRequest {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  dateOfBirth?: string;
  memberCategory: string;
  membershipTypeId: string;
  branchId?: string;
  notes?: string;
}

export interface ChangeMemberStatusRequest {
  newStatus: string;
  reason: string;
}

export interface LinkUserAccountRequest {
  userId: string;
}

export interface MemberEligibility {
  memberId: string;
  membershipNumber: string;
  fullName: string;
  status: string;
  isEligible: boolean;
  maxAllowedLoans: number;
  currentActiveLoans: number;
  overdueLoansCount: number;
  outstandingFineBalance: number;
  maxFineThreshold: number;
  membershipExpiryDate: string;
  isExpired: boolean;
  ineligibilityReasons: string[];
}

export interface LibraryCard {
  id: string;
  tenantId: string;
  memberId: string;
  memberName: string;
  cardNumber: string;
  barcode: string;
  issueDate: string;
  expiryDate: string;
  status: string;
  isPrimary: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface IssueLibraryCardRequest {
  memberId: string;
  cardNumber?: string;
  barcode?: string;
  expiryDate?: string;
  isPrimary?: boolean;
  notes?: string;
}

export interface UpdateLibraryCardStatusRequest {
  status: string;
  notes?: string;
}

export interface MembershipType {
  id: string;
  tenantId: string;
  name: string;
  code: string;
  description?: string;
  category?: string;
  durationMonths: number;
  membershipFee: number;
  maxSimultaneousLoans: number;
  loanPeriodDays: number;
  gracePeriodDays: number;
  maxRenewalCount: number;
  dailyFineAmount: number;
  maxFineThreshold: number;
  requiresApproval: boolean;
  isActive: boolean;
  activeMemberCount: number;
  createdAtUtc: string;
}

export interface CreateMembershipTypeRequest {
  name: string;
  code: string;
  description?: string;
  category?: string;
  durationMonths: number;
  membershipFee: number;
  maxSimultaneousLoans: number;
  loanPeriodDays: number;
  gracePeriodDays: number;
  maxRenewalCount: number;
  dailyFineAmount: number;
  maxFineThreshold: number;
  requiresApproval: boolean;
  isActive: boolean;
}

export interface UpdateMembershipTypeRequest {
  name: string;
  description?: string;
  category?: string;
  durationMonths: number;
  membershipFee: number;
  maxSimultaneousLoans: number;
  loanPeriodDays: number;
  gracePeriodDays: number;
  maxRenewalCount: number;
  dailyFineAmount: number;
  maxFineThreshold: number;
  requiresApproval: boolean;
  isActive: boolean;
}

export interface MembershipRenewal {
  id: string;
  tenantId: string;
  memberId: string;
  memberName: string;
  membershipTypeId: string;
  membershipTypeName: string;
  previousExpiryDate: string;
  newExpiryDate: string;
  renewalDate: string;
  feePaid: number;
  paymentReference?: string;
  processedBy?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface RenewMembershipRequest {
  membershipTypeId?: string;
  extensionMonths?: number;
  feePaid?: number;
  paymentReference?: string;
  notes?: string;
}

export interface MemberStatusHistory {
  id: string;
  memberId: string;
  previousStatus: string;
  newStatus: string;
  reason: string;
  changedAtUtc: string;
  changedBy?: string;
}
