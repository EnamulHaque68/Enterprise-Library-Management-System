import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  PlatformAdminDashboardDto,
  InstitutionAdminDashboardDto,
  LibrarianDashboardDto
} from '../models/dashboard.models';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/dashboards';

  getPlatformAdminDashboard(): Observable<PlatformAdminDashboardDto> {
    return this.http.get<PlatformAdminDashboardDto>(`${this.baseUrl}/platform`);
  }

  getInstitutionAdminDashboard(branchId?: string): Observable<InstitutionAdminDashboardDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<InstitutionAdminDashboardDto>(`${this.baseUrl}/institution`, { params });
  }

  getLibrarianDashboard(branchId?: string): Observable<LibrarianDashboardDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<LibrarianDashboardDto>(`${this.baseUrl}/librarian`, { params });
  }
}
