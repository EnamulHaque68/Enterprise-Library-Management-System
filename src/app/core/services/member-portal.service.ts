import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Loan, PagedList } from '../models/circulation.models';
import { Reservation } from '../models/reservation.models';
import { FineChargeDto, PaymentDto } from '../models/finance.models';
import { NotificationDto, NotificationPreferenceDto } from '../models/notification.models';
import {
  MemberDashboardDto,
  MemberProfileDto,
  UpdateMyProfileRequest,
  MemberMembershipInfoDto,
  CreateMyReservationRequest,
  CancelMyReservationRequest,
  RenewMyLoanRequest,
  ChangePasswordRequest,
  PaymentReceiptDto
} from '../models/member-portal.models';

@Injectable({
  providedIn: 'root'
})
export class MemberPortalService {
  private readonly baseUrl = `${environment.apiUrl}/member-portal`;

  constructor(private http: HttpClient) {}

  // 1. Dashboard
  getDashboard(): Observable<MemberDashboardDto> {
    return this.http.get<MemberDashboardDto>(`${this.baseUrl}/dashboard`);
  }

  // 2. Profile
  getProfile(): Observable<MemberProfileDto> {
    return this.http.get<MemberProfileDto>(`${this.baseUrl}/profile`);
  }

  updateProfile(request: UpdateMyProfileRequest): Observable<MemberProfileDto> {
    return this.http.put<MemberProfileDto>(`${this.baseUrl}/profile`, request);
  }

  // 3. Membership
  getMembershipInfo(): Observable<MemberMembershipInfoDto> {
    return this.http.get<MemberMembershipInfoDto>(`${this.baseUrl}/membership`);
  }

  // 4. Loans & Renewals
  getActiveLoans(): Observable<Loan[]> {
    return this.http.get<Loan[]>(`${this.baseUrl}/loans/active`);
  }

  getLoanHistory(pageNumber = 1, pageSize = 10): Observable<PagedList<Loan>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedList<Loan>>(`${this.baseUrl}/loans/history`, { params });
  }

  renewLoan(loanId: string, notes?: string): Observable<Loan> {
    return this.http.post<Loan>(`${this.baseUrl}/loans/${loanId}/renew`, { notes });
  }

  // 5. Reservations
  getActiveReservations(): Observable<Reservation[]> {
    return this.http.get<Reservation[]>(`${this.baseUrl}/reservations/active`);
  }

  getReservationHistory(pageNumber = 1, pageSize = 10): Observable<PagedList<Reservation>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedList<Reservation>>(`${this.baseUrl}/reservations/history`, { params });
  }

  createReservation(request: CreateMyReservationRequest): Observable<Reservation> {
    return this.http.post<Reservation>(`${this.baseUrl}/reservations`, request);
  }

  cancelReservation(reservationId: string, reason?: string): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/reservations/${reservationId}/cancel`, { reason });
  }

  // 6. Fines & Payments
  getFinancialSummary(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/fines/summary`);
  }

  getOutstandingFines(): Observable<FineChargeDto[]> {
    return this.http.get<FineChargeDto[]>(`${this.baseUrl}/fines/outstanding`);
  }

  getPaymentHistory(pageNumber = 1, pageSize = 10): Observable<PagedList<PaymentDto>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedList<PaymentDto>>(`${this.baseUrl}/payments/history`, { params });
  }

  getPaymentReceipt(paymentId: string): Observable<PaymentReceiptDto> {
    return this.http.get<PaymentReceiptDto>(`${this.baseUrl}/payments/${paymentId}/receipt`);
  }

  // 7. Notifications
  getNotifications(pageNumber = 1, pageSize = 20, unreadOnly = false): Observable<PagedList<NotificationDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    if (unreadOnly) {
      params = params.set('unreadOnly', 'true');
    }
    return this.http.get<PagedList<NotificationDto>>(`${this.baseUrl}/notifications`, { params });
  }

  getUnreadNotificationCount(): Observable<{ count: number }> {
    return this.http.get<{ count: number }>(`${this.baseUrl}/notifications/unread-count`);
  }

  markNotificationRead(notificationId: string): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/notifications/${notificationId}/read`, {});
  }

  markAllNotificationsRead(): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/notifications/mark-all-read`, {});
  }

  getNotificationPreferences(): Observable<NotificationPreferenceDto[]> {
    return this.http.get<NotificationPreferenceDto[]>(`${this.baseUrl}/notifications/preferences`);
  }

  updateNotificationPreferences(preferences: NotificationPreferenceDto[]): Observable<boolean> {
    return this.http.put<boolean>(`${this.baseUrl}/notifications/preferences`, preferences);
  }

  // 8. Account Security
  changePassword(request: ChangePasswordRequest): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/security/change-password`, request);
  }
}
