import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  PagedList,
  Loan,
  LoanDetail,
  LoanFilterRequest,
  IssueBookRequest,
  ReturnBookRequest,
  RenewLoanRequest,
  CirculationStats
} from '../models/circulation.models';

@Injectable({
  providedIn: 'root'
})
export class CirculationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  issueBook(request: IssueBookRequest): Observable<Loan> {
    return this.http.post<Loan>(`${this.apiUrl}/circulation/issue`, request);
  }

  returnBook(request: ReturnBookRequest): Observable<Loan> {
    return this.http.post<Loan>(`${this.apiUrl}/circulation/return`, request);
  }

  renewLoan(request: RenewLoanRequest): Observable<Loan> {
    return this.http.post<Loan>(`${this.apiUrl}/circulation/renew`, request);
  }

  getLoans(filter?: LoanFilterRequest): Observable<PagedList<Loan>> {
    const params = this.buildFilterParams(filter);
    return this.http.get<PagedList<Loan>>(`${this.apiUrl}/circulation/loans`, { params });
  }

  getLoanById(id: string): Observable<LoanDetail> {
    return this.http.get<LoanDetail>(`${this.apiUrl}/circulation/loans/${id}`);
  }

  getActiveLoans(filter?: LoanFilterRequest): Observable<PagedList<Loan>> {
    const params = this.buildFilterParams(filter);
    return this.http.get<PagedList<Loan>>(`${this.apiUrl}/circulation/loans/active`, { params });
  }

  getOverdueLoans(filter?: LoanFilterRequest): Observable<PagedList<Loan>> {
    const params = this.buildFilterParams(filter);
    return this.http.get<PagedList<Loan>>(`${this.apiUrl}/circulation/loans/overdue`, { params });
  }

  getMemberLoans(memberId: string): Observable<Loan[]> {
    return this.http.get<Loan[]>(`${this.apiUrl}/circulation/loans/member/${memberId}`);
  }

  getStats(branchId?: string): Observable<CirculationStats> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<CirculationStats>(`${this.apiUrl}/circulation/stats`, { params });
  }

  processOverdue(): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/circulation/process-overdue`, {});
  }

  private buildFilterParams(filter?: LoanFilterRequest): HttpParams {
    let params = new HttpParams();
    if (!filter) return params;

    if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
    if (filter.memberId) params = params.set('memberId', filter.memberId);
    if (filter.bookCopyId) params = params.set('bookCopyId', filter.bookCopyId);
    if (filter.branchId) params = params.set('branchId', filter.branchId);
    if (filter.status) params = params.set('status', filter.status);
    if (filter.isOverdue !== undefined && filter.isOverdue !== null) params = params.set('isOverdue', filter.isOverdue.toString());
    if (filter.dueDateFrom) params = params.set('dueDateFrom', filter.dueDateFrom);
    if (filter.dueDateTo) params = params.set('dueDateTo', filter.dueDateTo);
    if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
    if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());

    return params;
  }
}
