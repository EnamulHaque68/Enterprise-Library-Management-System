import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  Reservation,
  ReservationDetail,
  CreateReservationRequest,
  CancelReservationRequest,
  AllocateReservationRequest,
  FulfillReservationRequest,
  ReservationFilterRequest,
  ReservationQueueSummary,
  ReservationStats
} from '../models/reservation.models';
import { Loan, PagedList } from '../models/circulation.models';

@Injectable({
  providedIn: 'root'
})
export class ReservationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  createReservation(request: CreateReservationRequest): Observable<Reservation> {
    return this.http.post<Reservation>(`${this.apiUrl}/reservations`, request);
  }

  cancelReservation(id: string, request: CancelReservationRequest): Observable<Reservation> {
    return this.http.post<Reservation>(`${this.apiUrl}/reservations/${id}/cancel`, request);
  }

  allocateCopy(id: string, request: AllocateReservationRequest): Observable<Reservation> {
    return this.http.post<Reservation>(`${this.apiUrl}/reservations/${id}/allocate`, request);
  }

  fulfillReservation(id: string, request: FulfillReservationRequest): Observable<Loan> {
    return this.http.post<Loan>(`${this.apiUrl}/reservations/${id}/fulfill`, request);
  }

  getReservations(filter?: ReservationFilterRequest): Observable<PagedList<Reservation>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.bookId) params = params.set('bookId', filter.bookId);
      if (filter.memberId) params = params.set('memberId', filter.memberId);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.activeOnly !== undefined && filter.activeOnly !== null) params = params.set('activeOnly', filter.activeOnly.toString());
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<Reservation>>(`${this.apiUrl}/reservations`, { params });
  }

  getReservationById(id: string): Observable<ReservationDetail> {
    return this.http.get<ReservationDetail>(`${this.apiUrl}/reservations/${id}`);
  }

  getMemberReservations(memberId: string): Observable<Reservation[]> {
    return this.http.get<Reservation[]>(`${this.apiUrl}/reservations/member/${memberId}`);
  }

  getQueueByBook(bookId: string): Observable<ReservationQueueSummary> {
    return this.http.get<ReservationQueueSummary>(`${this.apiUrl}/reservations/book/${bookId}/queue`);
  }

  getReadyForPickup(branchId?: string): Observable<Reservation[]> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<Reservation[]>(`${this.apiUrl}/reservations/ready-for-pickup`, { params });
  }

  getStats(branchId?: string): Observable<ReservationStats> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<ReservationStats>(`${this.apiUrl}/reservations/stats`, { params });
  }

  processExpired(): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/reservations/process-expired`, {});
  }
}
