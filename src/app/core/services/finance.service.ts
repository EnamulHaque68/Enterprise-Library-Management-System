import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  FineChargeDto,
  FineChargeDetailDto,
  PaymentDto,
  PaymentDetailDto,
  PaymentReceiptDto,
  AssessFineRequest,
  WaiveFineRequest,
  RecordPaymentRequest,
  FineFilterRequest,
  PaymentFilterRequest,
  MemberFinancialSummaryDto,
  FinanceStatsDto,
  FineCalculationResultDto,
  PagedList
} from '../models/finance.models';

@Injectable({
  providedIn: 'root'
})
export class FinanceService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/finance';

  assessFine(request: AssessFineRequest): Observable<FineChargeDto> {
    return this.http.post<FineChargeDto>(`${this.baseUrl}/fines`, request);
  }

  waiveFine(fineId: string, request: WaiveFineRequest): Observable<FineChargeDto> {
    return this.http.post<FineChargeDto>(`${this.baseUrl}/fines/${fineId}/waive`, request);
  }

  recordPayment(request: RecordPaymentRequest): Observable<PaymentDto> {
    return this.http.post<PaymentDto>(`${this.baseUrl}/payments`, request);
  }

  getFineById(id: string): Observable<FineChargeDetailDto> {
    return this.http.get<FineChargeDetailDto>(`${this.baseUrl}/fines/${id}`);
  }

  getPagedFines(request: FineFilterRequest): Observable<PagedList<FineChargeDto>> {
    let params = new HttpParams()
      .set('pageNumber', request.pageNumber.toString())
      .set('pageSize', request.pageSize.toString());

    if (request.searchTerm) params = params.set('searchTerm', request.searchTerm);
    if (request.memberId) params = params.set('memberId', request.memberId);
    if (request.loanId) params = params.set('loanId', request.loanId);
    if (request.reason) params = params.set('reason', request.reason);
    if (request.status) params = params.set('status', request.status);
    if (request.unpaidOnly !== undefined) params = params.set('unpaidOnly', request.unpaidOnly.toString());

    return this.http.get<PagedList<FineChargeDto>>(`${this.baseUrl}/fines`, { params });
  }

  getOutstandingFinesByMember(memberId: string): Observable<FineChargeDto[]> {
    return this.http.get<FineChargeDto[]>(`${this.baseUrl}/fines/member/${memberId}/outstanding`);
  }

  getMemberFinancialSummary(memberId: string): Observable<MemberFinancialSummaryDto> {
    return this.http.get<MemberFinancialSummaryDto>(`${this.baseUrl}/fines/member/${memberId}/summary`);
  }

  getPaymentById(id: string): Observable<PaymentDetailDto> {
    return this.http.get<PaymentDetailDto>(`${this.baseUrl}/payments/${id}`);
  }

  getPagedPayments(request: PaymentFilterRequest): Observable<PagedList<PaymentDto>> {
    let params = new HttpParams()
      .set('pageNumber', request.pageNumber.toString())
      .set('pageSize', request.pageSize.toString());

    if (request.searchTerm) params = params.set('searchTerm', request.searchTerm);
    if (request.memberId) params = params.set('memberId', request.memberId);
    if (request.paymentMethod) params = params.set('paymentMethod', request.paymentMethod);
    if (request.startDateUtc) params = params.set('startDateUtc', request.startDateUtc);
    if (request.endDateUtc) params = params.set('endDateUtc', request.endDateUtc);

    return this.http.get<PagedList<PaymentDto>>(`${this.baseUrl}/payments`, { params });
  }

  getReceiptByPaymentId(paymentId: string): Observable<PaymentReceiptDto> {
    return this.http.get<PaymentReceiptDto>(`${this.baseUrl}/receipts/${paymentId}`);
  }

  getReceiptByNumber(receiptNumber: string): Observable<PaymentReceiptDto> {
    return this.http.get<PaymentReceiptDto>(`${this.baseUrl}/receipts/number/${encodeURIComponent(receiptNumber)}`);
  }

  getStats(): Observable<FinanceStatsDto> {
    return this.http.get<FinanceStatsDto>(`${this.baseUrl}/stats`);
  }

  calculateOverdueFine(loanId: string, returnDateUtc?: string): Observable<FineCalculationResultDto> {
    let params = new HttpParams();
    if (returnDateUtc) params = params.set('returnDateUtc', returnDateUtc);
    return this.http.get<FineCalculationResultDto>(`${this.baseUrl}/calculate-overdue/${loanId}`, { params });
  }
}
