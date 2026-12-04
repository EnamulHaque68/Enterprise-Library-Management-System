import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  SystemSettingDto,
  BatchUpdateSettingsRequest,
  EffectiveSettingsDto,
  LibraryPolicyDto,
  UpdateLibraryPolicyRequest
} from '../models/settings.models';

@Injectable({
  providedIn: 'root'
})
export class SettingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/settings';
  private readonly policyUrl = '/api/v1/policies';

  getAllSettings(scope?: string, scopeId?: string): Observable<SystemSettingDto[]> {
    let params = new HttpParams();
    if (scope) params = params.set('scope', scope);
    if (scopeId) params = params.set('scopeId', scopeId);
    return this.http.get<SystemSettingDto[]>(this.baseUrl, { params });
  }

  getSettingsByCategory(category: string, scope?: string, scopeId?: string): Observable<SystemSettingDto[]> {
    let params = new HttpParams();
    if (scope) params = params.set('scope', scope);
    if (scopeId) params = params.set('scopeId', scopeId);
    return this.http.get<SystemSettingDto[]>(`${this.baseUrl}/${category}`, { params });
  }

  updateSettings(
    category: string,
    request: BatchUpdateSettingsRequest,
    scope?: string,
    scopeId?: string
  ): Observable<boolean> {
    let params = new HttpParams();
    if (scope) params = params.set('scope', scope);
    if (scopeId) params = params.set('scopeId', scopeId);
    return this.http.put<boolean>(`${this.baseUrl}/${category}`, request, { params });
  }

  getEffectiveSettings(branchId?: string): Observable<EffectiveSettingsDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<EffectiveSettingsDto>(`${this.baseUrl}/effective`, { params });
  }

  resetCategoryToDefaults(category: string, scope?: string, scopeId?: string): Observable<boolean> {
    let params = new HttpParams();
    if (scope) params = params.set('scope', scope);
    if (scopeId) params = params.set('scopeId', scopeId);
    return this.http.post<boolean>(`${this.baseUrl}/${category}/reset`, {}, { params });
  }

  getPolicy(branchId?: string): Observable<LibraryPolicyDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.get<LibraryPolicyDto>(this.policyUrl, { params });
  }

  updatePolicy(request: UpdateLibraryPolicyRequest, branchId?: string): Observable<LibraryPolicyDto> {
    let params = new HttpParams();
    if (branchId) params = params.set('branchId', branchId);
    return this.http.put<LibraryPolicyDto>(this.policyUrl, request, { params });
  }
}
