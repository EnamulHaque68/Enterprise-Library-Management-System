import { Loan, PagedList } from './circulation.models';
import { Reservation } from './reservation.models';
import { FineChargeDto, PaymentDto } from './finance.models';
import { NotificationDto, NotificationPreferenceDto } from './notification.models';

export interface MemberDashboardDto {
  memberId: string;
  userId: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  membershipNumber: string;
  membershipTypeName: string;
  membershipStatus: string;
  membershipExpiryDate: string;
  daysUntilExpiry: number;
  isMembershipExpired: boolean;
  branchName?: string;
  primaryCardBarcode?: string;
  activeLoansCount: number;
  overdueLoansCount: number;
  activeReservationsCount: number;
  readyForPickupReservationsCount: number;
  outstandingFineBalance: number;
  unreadNotificationsCount: number;
  recentLoans: Loan[];
  activeReservations: Reservation[];
}

export interface LibraryCardItem {
  id: string;
  tenantId: string;
  memberId: string;
  cardNumber: string;
  barcode: string;
  issueDate: string;
  expiryDate: string;
  status: string;
  isPrimary: boolean;
  notes?: string;
}

export interface MemberProfileDto {
  memberId: string;
  userId: string;
  username: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  dateOfBirth?: string;
  memberCategory: string;
  membershipNumber: string;
  membershipTypeName: string;
  branchName?: string;
  institutionName?: string;
  status: string;
  membershipStartDate: string;
  membershipExpiryDate: string;
  primaryCardBarcode?: string;
  cards: LibraryCardItem[];
}

export interface UpdateMyProfileRequest {
  phoneNumber?: string;
  address?: string;
}

export interface MembershipRenewalItem {
  id: string;
  membershipTypeName: string;
  previousExpiryDate: string;
  newExpiryDate: string;
  renewalDate: string;
  feePaid: number;
  paymentReference?: string;
  processedBy?: string;
  notes?: string;
}

export interface MemberStatusHistoryItem {
  id: string;
  previousStatus: string;
  newStatus: string;
  reason: string;
  changedAtUtc: string;
  changedBy?: string;
}

export interface MemberMembershipInfoDto {
  membershipNumber: string;
  membershipTypeName: string;
  membershipTypeCode: string;
  status: string;
  startDate: string;
  expiryDate: string;
  daysRemaining: number;
  isExpired: boolean;
  maxAllowedLoans: number;
  loanPeriodDays: number;
  maxRenewalsAllowed: number;
  gracePeriodDays: number;
  dailyFineAmount: number;
  canRenewOnline: boolean;
  renewalHistory: MembershipRenewalItem[];
  statusHistory: MemberStatusHistoryItem[];
}

export interface CreateMyReservationRequest {
  bookId: string;
  pickupBranchId?: string;
  notes?: string;
}

export interface CancelMyReservationRequest {
  reason?: string;
}

export interface RenewMyLoanRequest {
  notes?: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

export interface PaymentReceiptDto {
  receiptNumber: string;
  paymentId: string;
  tenantId: string;
  tenantName: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  memberEmail: string;
  paymentDateUtc: string;
  amount: number;
  paymentMethod: string;
  transactionReference?: string;
  receivedBy: string;
  lineItems: PaymentReceiptLineItemDto[];
  notes?: string;
}

export interface PaymentReceiptLineItemDto {
  fineChargeId: string;
  reason: string;
  bookTitle?: string;
  amountAllocated: number;
  remainingFineAmount: number;
}
