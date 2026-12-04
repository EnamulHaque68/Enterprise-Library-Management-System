import { Loan, PagedList } from './circulation.models';

export interface Reservation {
  id: string;
  tenantId: string;
  bookId: string;
  bookTitle: string;
  bookIsbn?: string;
  bookCoverImageUrl?: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  memberEmail: string;
  branchId: string;
  branchName: string;
  reservedDateUtc: string;
  queuePosition: number;
  status: string; // Queued, Allocated, ReadyForPickup, Fulfilled, Cancelled, Expired
  expiryDateUtc?: string;
  pickupDeadlineUtc?: string;
  cancellationReason?: string;
  cancelledBy?: string;
  cancelledAtUtc?: string;
  fulfilledAtUtc?: string;
  notes?: string;
  allocatedBookCopyId?: string;
  allocatedCopyBarcode?: string;
  holdExpiresAtUtc?: string;
  rowVersion?: string;
}

export interface ReservationHold {
  id: string;
  reservationId: string;
  bookCopyId: string;
  copyBarcode: string;
  holdPlacedAtUtc: string;
  holdExpiresAtUtc: string;
  notifiedAtUtc?: string;
  collectedAtUtc?: string;
  status: string; // Active, Collected, Expired, Cancelled
  allocatedBy?: string;
  notes?: string;
}

export interface ReservationDetail extends Reservation {
  holds: ReservationHold[];
}

export interface CreateReservationRequest {
  bookId: string;
  memberId?: string;
  memberBarcodeOrNumber?: string;
  branchId?: string;
  notes?: string;
}

export interface CancelReservationRequest {
  reason: string;
}

export interface AllocateReservationRequest {
  bookCopyId?: string;
  copyBarcode?: string;
  holdDurationDays?: number;
  notes?: string;
}

export interface FulfillReservationRequest {
  dueDateOverride?: string;
  notes?: string;
}

export interface ReservationFilterRequest {
  searchTerm?: string;
  bookId?: string;
  memberId?: string;
  branchId?: string;
  status?: string;
  activeOnly?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface ReservationQueueSummary {
  bookId: string;
  bookTitle: string;
  bookIsbn?: string;
  totalWaitingInQueue: number;
  totalAllocated: number;
  waitingReservations: Reservation[];
}

export interface ReservationStats {
  totalQueued: number;
  totalReadyForPickup: number;
  totalFulfilledToday: number;
  totalCancelled: number;
  totalExpired: number;
}
