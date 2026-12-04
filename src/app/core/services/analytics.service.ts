import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CirculationAnalyticsDto,
  CatalogAnalyticsDto,
  MemberAnalyticsDto,
  FinancialAnalyticsDto,
  DigitalAndEventsAnalyticsDto,
  ComprehensiveAnalyticsDto
} from '../models/analytics.models';

@Injectable({
  providedIn: 'root'
})
export class AnalyticsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/analytics';

  getComprehensiveAnalytics(fromDate?: string, toDate?: string, branchId?: string): Observable<ComprehensiveAnalyticsDto> {
    let params = new HttpParams();
    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<ComprehensiveAnalyticsDto>(`${this.baseUrl}/comprehensive`, { params });
  }

  getCirculationAnalytics(fromDate?: string, toDate?: string, branchId?: string): Observable<CirculationAnalyticsDto> {
    let params = new HttpParams();
    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<CirculationAnalyticsDto>(`${this.baseUrl}/circulation`, { params });
  }

  getCatalogAnalytics(branchId?: string): Observable<CatalogAnalyticsDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<CatalogAnalyticsDto>(`${this.baseUrl}/catalog`, { params });
  }

  getMemberAnalytics(): Observable<MemberAnalyticsDto> {
    return this.http.get<MemberAnalyticsDto>(`${this.baseUrl}/members`);
  }

  getFinancialAnalytics(fromDate?: string, toDate?: string): Observable<FinancialAnalyticsDto> {
    let params = new HttpParams();
    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    return this.http.get<FinancialAnalyticsDto>(`${this.baseUrl}/financial`, { params });
  }

  getDigitalAndEventsAnalytics(): Observable<DigitalAndEventsAnalyticsDto> {
    return this.http.get<DigitalAndEventsAnalyticsDto>(`${this.baseUrl}/digital-events`);
  }
}
