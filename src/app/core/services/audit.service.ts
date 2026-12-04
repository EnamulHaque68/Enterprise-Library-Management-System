import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AuditLogDto,
  AuditLogFilterDto,
  PagedAuditLogResult,
  AuditTimelineItemDto
} from '../models/audit.models';

@Injectable({
  providedIn: 'root'
})
export class AuditService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/audit-logs';

  getAuditLogs(filter?: AuditLogFilterDto): Observable<PagedAuditLogResult> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.userId) params = params.set('userId', filter.userId);
      if (filter.entityType) params = params.set('entityType', filter.entityType);
      if (filter.entityId) params = params.set('entityId', filter.entityId);
      if (filter.action) params = params.set('action', filter.action);
      if (filter.fromDate) {
        const fromIso = filter.fromDate.includes('T') ? filter.fromDate : `${filter.fromDate}T00:00:00Z`;
        params = params.set('fromUtc', fromIso);
      }
      if (filter.toDate) {
        const toIso = filter.toDate.includes('T') ? filter.toDate : `${filter.toDate}T23:59:59Z`;
        params = params.set('toUtc', toIso);
      }
      if (filter.searchTerm?.trim()) params = params.set('searchTerm', filter.searchTerm.trim());
    }
    return this.http.get<PagedAuditLogResult>(this.baseUrl, { params });
  }

  getAuditLogById(id: string): Observable<AuditLogDto> {
    return this.http.get<AuditLogDto>(`${this.baseUrl}/${id}`);
  }

  getUserActivity(userId: string, limit: number = 20): Observable<AuditTimelineItemDto[]> {
    const params = new HttpParams().set('limit', limit.toString());
    return this.http.get<AuditTimelineItemDto[]>(`${this.baseUrl}/user-activity/${userId}`, { params });
  }

  getEntityActivity(entityType: string, entityId: string): Observable<AuditTimelineItemDto[]> {
    return this.http.get<AuditTimelineItemDto[]>(`${this.baseUrl}/entity-activity/${entityType}/${entityId}`);
  }

  exportAuditLogs(filter: AuditLogFilterDto): Observable<Blob> {
    const payload = {
      userId: filter.userId || null,
      entityType: filter.entityType || null,
      entityId: filter.entityId || null,
      action: filter.action || null,
      searchTerm: filter.searchTerm?.trim() || null,
      fromUtc: filter.fromDate ? (filter.fromDate.includes('T') ? filter.fromDate : `${filter.fromDate}T00:00:00Z`) : null,
      toUtc: filter.toDate ? (filter.toDate.includes('T') ? filter.toDate : `${filter.toDate}T23:59:59Z`) : null
    };
    return this.http.post(`${this.baseUrl}/export`, payload, {
      responseType: 'blob'
    });
  }
}
