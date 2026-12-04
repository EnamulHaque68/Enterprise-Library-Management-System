import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { NotificationService } from './notification.service';
import {
  NotificationDto,
  NotificationPreferenceDto,
  NotificationSummaryDto,
  NotificationTemplateDto,
  PagedList
} from '../models/notification.models';

describe('NotificationService', () => {
  let service: NotificationService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        NotificationService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(NotificationService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get paged notifications with filter params', () => {
    const mockPaged: PagedList<NotificationDto> = {
      items: [
        {
          id: 'n-1',
          type: 'DueReminder',
          channel: 'InApp',
          recipient: 'user@test.org',
          subject: 'Due Date Alert',
          body: 'Your book is due tomorrow.',
          status: 'Sent',
          isRead: false,
          createdAtUtc: '2026-11-28T00:00:00Z'
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getNotifications({ isRead: false, pageSize: 20 }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].subject).toBe('Due Date Alert');
    });

    const req = httpTesting.expectOne(r => r.url === '/api/v1/notifications' && r.params.get('isRead') === 'false');
    expect(req.request.method).toBe('GET');
    req.flush(mockPaged);
  });

  it('should fetch unread count', () => {
    service.getUnreadCount().subscribe(res => {
      expect(res.unreadCount).toBe(4);
    });

    const req = httpTesting.expectOne('/api/v1/notifications/unread-count');
    expect(req.request.method).toBe('GET');
    req.flush({ unreadCount: 4 });
  });

  it('should mark a notification as read', () => {
    service.markAsRead('n-123').subscribe(res => {
      expect(res.success).toBe(true);
    });

    const req = httpTesting.expectOne('/api/v1/notifications/n-123/read');
    expect(req.request.method).toBe('POST');
    req.flush({ success: true });
  });

  it('should mark all notifications as read', () => {
    service.markAllAsRead().subscribe(res => {
      expect(res.count).toBe(5);
    });

    const req = httpTesting.expectOne('/api/v1/notifications/read-all');
    expect(req.request.method).toBe('POST');
    req.flush({ count: 5 });
  });

  it('should fetch user preferences', () => {
    const mockPrefs: NotificationPreferenceDto[] = [
      { id: 'p-1', userId: 'u-1', category: 'Circulation', inAppEnabled: true, emailEnabled: true, isMandatory: false },
      { id: 'p-2', userId: 'u-1', category: 'System', inAppEnabled: true, emailEnabled: true, isMandatory: true }
    ];

    service.getPreferences().subscribe(prefs => {
      expect(prefs.length).toBe(2);
      expect(prefs[1].isMandatory).toBe(true);
    });

    const req = httpTesting.expectOne('/api/v1/notifications/preferences');
    expect(req.request.method).toBe('GET');
    req.flush(mockPrefs);
  });

  it('should update user preferences', () => {
    const payload = [
      { category: 'Circulation', inAppEnabled: false, emailEnabled: true }
    ];

    service.updatePreferences(payload).subscribe(res => {
      expect(res.success).toBe(true);
    });

    const req = httpTesting.expectOne('/api/v1/notifications/preferences');
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ preferences: payload });
    req.flush({ success: true });
  });

  it('should fetch notification templates', () => {
    const mockTemplates: NotificationTemplateDto[] = [
      {
        id: 't-1',
        templateCode: 'LOAN_DUE_REMINDER',
        name: 'Due Reminder',
        channel: 'Email',
        subjectTemplate: 'Due Soon',
        bodyTemplate: 'Book {{Title}} is due',
        isActive: true
      }
    ];

    service.getTemplates().subscribe(templates => {
      expect(templates.length).toBe(1);
      expect(templates[0].templateCode).toBe('LOAN_DUE_REMINDER');
    });

    const req = httpTesting.expectOne('/api/v1/notifications/templates');
    expect(req.request.method).toBe('GET');
    req.flush(mockTemplates);
  });
});
