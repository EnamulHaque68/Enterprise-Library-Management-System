import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  NotificationDto,
  NotificationFilterRequest,
  NotificationPreferenceDto,
  NotificationSummaryDto,
  NotificationTemplateDto,
  NotificationUnreadCountDto,
  PagedList
} from '../models/notification.models';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/notifications';

  getNotifications(filter: NotificationFilterRequest = {}): Observable<PagedList<NotificationDto>> {
    let params = new HttpParams();
    if (filter.userId) params = params.set('userId', filter.userId);
    if (filter.memberId) params = params.set('memberId', filter.memberId);
    if (filter.type) params = params.set('type', filter.type);
    if (filter.channel) params = params.set('channel', filter.channel);
    if (filter.status) params = params.set('status', filter.status);
    if (filter.isRead !== undefined && filter.isRead !== null) params = params.set('isRead', filter.isRead.toString());
    if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
    if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
    if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());

    return this.http.get<PagedList<NotificationDto>>(this.baseUrl, { params });
  }

  getNotificationById(id: string): Observable<NotificationDto> {
    return this.http.get<NotificationDto>(`${this.baseUrl}/${id}`);
  }

  getUnreadCount(): Observable<NotificationUnreadCountDto> {
    return this.http.get<NotificationUnreadCountDto>(`${this.baseUrl}/unread-count`);
  }

  markAsRead(id: string): Observable<{ success: boolean }> {
    return this.http.post<{ success: boolean }>(`${this.baseUrl}/${id}/read`, {});
  }

  markAllAsRead(): Observable<{ count: number }> {
    return this.http.post<{ count: number }>(`${this.baseUrl}/read-all`, {});
  }

  retryNotification(id: string): Observable<{ success: boolean }> {
    return this.http.post<{ success: boolean }>(`${this.baseUrl}/${id}/retry`, {});
  }

  getSummary(): Observable<NotificationSummaryDto> {
    return this.http.get<NotificationSummaryDto>(`${this.baseUrl}/summary`);
  }

  getPreferences(): Observable<NotificationPreferenceDto[]> {
    return this.http.get<NotificationPreferenceDto[]>(`${this.baseUrl}/preferences`);
  }

  updatePreferences(preferences: { category: string; inAppEnabled: boolean; emailEnabled: boolean }[]): Observable<{ success: boolean }> {
    return this.http.put<{ success: boolean }>(`${this.baseUrl}/preferences`, { preferences });
  }

  getTemplates(): Observable<NotificationTemplateDto[]> {
    return this.http.get<NotificationTemplateDto[]>(`${this.baseUrl}/templates`);
  }

  getTemplateByCode(code: string): Observable<NotificationTemplateDto> {
    return this.http.get<NotificationTemplateDto>(`${this.baseUrl}/templates/${code}`);
  }

  updateTemplate(id: string, req: Partial<NotificationTemplateDto>): Observable<NotificationTemplateDto> {
    return this.http.put<NotificationTemplateDto>(`${this.baseUrl}/templates/${id}`, req);
  }
}
