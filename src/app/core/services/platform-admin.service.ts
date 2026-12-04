import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  PlatformTenantDetailDto,
  UpdateTenantStatusRequest,
  PlatformSystemDiagnosticsDto
} from '../models/platform-admin.models';

@Injectable({
  providedIn: 'root'
})
export class PlatformAdminService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/platform-admin';

  getAllTenants(): Observable<PlatformTenantDetailDto[]> {
    return this.http.get<PlatformTenantDetailDto[]>(`${this.baseUrl}/tenants`);
  }

  getTenantById(tenantId: string): Observable<PlatformTenantDetailDto> {
    return this.http.get<PlatformTenantDetailDto>(`${this.baseUrl}/tenants/${tenantId}`);
  }

  updateTenantStatus(tenantId: string, request: UpdateTenantStatusRequest): Observable<boolean> {
    return this.http.put<boolean>(`${this.baseUrl}/tenants/${tenantId}/status`, request);
  }

  getDiagnostics(): Observable<PlatformSystemDiagnosticsDto> {
    return this.http.get<PlatformSystemDiagnosticsDto>(`${this.baseUrl}/diagnostics`);
  }
}
