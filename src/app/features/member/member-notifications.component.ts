import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { NotificationDto, NotificationPreferenceDto } from '../../core/models/notification.models';
import { PagedList } from '../../core/models/circulation.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-member-notifications',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    LoadingSpinnerComponent,
    AlertComponent,
    PaginationComponent
  ],
  template: `
    <div class="notifications-page">
      <div class="page-header">
        <div>
          <h2>Notification Center & Delivery Preferences</h2>
          <p class="text-muted">Review library notices, hold pickup alerts, due date reminders, and configure notification channels.</p>
        </div>
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-nav">
        <button class="tab-btn" [class.active]="activeTab === 'inbox'" (click)="setTab('inbox')">
          Inbox Notices
          <span *ngIf="unreadCount > 0" class="tab-count">{{ unreadCount }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'preferences'" (click)="setTab('preferences')">
          Channel Preferences
        </button>
      </div>

      <!-- Tab 1: Inbox Notices -->
      <div *ngIf="activeTab === 'inbox'" class="tab-pane">
        <!-- Controls row -->
        <div class="inbox-controls">
          <div class="filter-group">
            <button
              class="filter-pill"
              [class.active]="!unreadOnlyFilter"
              (click)="toggleUnreadFilter(false)">
              All Notices
            </button>
            <button
              class="filter-pill"
              [class.active]="unreadOnlyFilter"
              (click)="toggleUnreadFilter(true)">
              Unread Only
            </button>
          </div>

          <button
            class="btn-mark-all"
            [disabled]="unreadCount === 0 || markingAll"
            (click)="markAllAsRead()">
            {{ markingAll ? 'Marking All...' : 'Mark All as Read' }}
          </button>
        </div>

        <div *ngIf="loadingNotifs" class="loading-wrap">
          <app-loading-spinner text="Loading your notifications..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorNotifs" type="danger" [dismissible]="false">{{ errorNotifs }}</app-alert>

        <div *ngIf="!loadingNotifs && notifsPaged?.items?.length === 0" class="empty-state">
          <span class="empty-icon">📭</span>
          <h3>No Notifications</h3>
          <p class="text-muted">You are completely up-to-date with library announcements and circulation notices.</p>
        </div>

        <div *ngIf="!loadingNotifs && notifsPaged && notifsPaged.items.length > 0" class="notifs-list">
          <div
            *ngFor="let n of notifsPaged.items"
            class="notif-item"
            [class.unread]="!n.isRead">
            <div class="notif-indicator">
              <span class="dot" *ngIf="!n.isRead"></span>
            </div>

            <div class="notif-body">
              <div class="notif-top">
                <h4 class="notif-subject">{{ n.subject }}</h4>
                <span class="notif-time">{{ n.createdAtUtc | date:'medium' }}</span>
              </div>
              <p class="notif-message">{{ n.body }}</p>
              <div class="notif-bottom">
                <span class="category-pill">{{ n.channel || 'In-App' }}</span>
                <button
                  *ngIf="!n.isRead"
                  class="btn-mark-single"
                  [disabled]="markingId === n.id"
                  (click)="markSingleAsRead(n)">
                  {{ markingId === n.id ? 'Saving...' : 'Mark Read' }}
                </button>
              </div>
            </div>
          </div>

          <app-pagination
            *ngIf="notifsPaged.totalPages > 1"
            [pageNumber]="notifsPaged.pageNumber"
            [pageSize]="notifsPaged.pageSize"
            [totalCount]="notifsPaged.totalCount"
            [totalPages]="notifsPaged.totalPages"
            (pageChange)="onNotifPageChange($event)">
          </app-pagination>
        </div>
      </div>

      <!-- Tab 2: Channel Preferences -->
      <div *ngIf="activeTab === 'preferences'" class="tab-pane">
        <div *ngIf="loadingPrefs" class="loading-wrap">
          <app-loading-spinner text="Loading notification preferences..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorPrefs" type="danger" [dismissible]="false">{{ errorPrefs }}</app-alert>

        <div *ngIf="!loadingPrefs" class="prefs-card">
          <div class="prefs-header">
            <h3>Notification Delivery Matrix</h3>
            <p class="text-muted">Choose which channels you want to receive specific library alert categories on.</p>
          </div>

          <div class="prefs-table-wrap">
            <table class="prefs-table">
              <thead>
                <tr>
                  <th>Category</th>
                  <th class="text-center">In-App Notice</th>
                  <th class="text-center">Email Alert</th>
                  <th>Policy</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let p of preferences">
                  <td>
                    <strong>{{ formatCategory(p.category) }}</strong>
                    <div class="category-desc">{{ getCategoryDescription(p.category) }}</div>
                  </td>
                  <td class="text-center">
                    <input
                      type="checkbox"
                      [(ngModel)]="p.inAppEnabled"
                      [disabled]="p.isMandatory"
                    />
                  </td>
                  <td class="text-center">
                    <input
                      type="checkbox"
                      [(ngModel)]="p.emailEnabled"
                      [disabled]="p.isMandatory"
                    />
                  </td>
                  <td>
                    <span *ngIf="p.isMandatory" class="mandatory-tag">Mandatory Notice</span>
                    <span *ngIf="!p.isMandatory" class="optional-tag">Configurable</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="prefs-actions">
            <button
              class="btn-save-prefs"
              [disabled]="savingPrefs"
              (click)="savePreferences()">
              {{ savingPrefs ? 'Saving Preferences...' : 'Save Channel Preferences' }}
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .notifications-page { display: flex; flex-direction: column; gap: 1.5rem; }
    .page-header h2 { margin: 0 0 0.35rem 0; font-size: 1.5rem; color: #0f172a; }
    .tabs-nav {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
    }
    .tab-btn {
      background: none;
      border: none;
      padding: 0.75rem 1.25rem;
      font-size: 0.95rem;
      font-weight: 600;
      color: #64748b;
      cursor: pointer;
      position: relative;
      bottom: -2px;
      border-bottom: 2px solid transparent;
      display: flex;
      align-items: center;
      gap: 0.5rem;
      transition: all 0.2s;
      &.active {
        color: #2563eb;
        border-bottom-color: #2563eb;
      }
      &:hover:not(.active) { color: #1e293b; }
    }
    .tab-count {
      background: #dc2626;
      color: #fff;
      font-size: 0.75rem;
      padding: 0.1rem 0.5rem;
      border-radius: 9999px;
      font-weight: 700;
    }
    .inbox-controls {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 0.75rem;
      margin-bottom: 1rem;
    }
    .filter-group { display: flex; gap: 0.5rem; }
    .filter-pill {
      background: #f1f5f9;
      border: 1px solid #cbd5e1;
      border-radius: 9999px;
      padding: 0.35rem 0.85rem;
      font-size: 0.825rem;
      font-weight: 600;
      color: #475569;
      cursor: pointer;
      &.active {
        background: #2563eb;
        color: #fff;
        border-color: #2563eb;
      }
    }
    .btn-mark-all {
      background: transparent;
      border: 1px solid #cbd5e1;
      padding: 0.35rem 0.85rem;
      border-radius: 6px;
      font-size: 0.825rem;
      font-weight: 600;
      color: #334155;
      cursor: pointer;
      &:hover:not(:disabled) { background: #f8fafc; }
      &:disabled { opacity: 0.5; cursor: not-allowed; }
    }
    .loading-wrap { display: flex; justify-content: center; padding: 3rem 0; }
    .empty-state {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      text-align: center;
      padding: 3rem 1.5rem;
      .empty-icon { font-size: 2.5rem; }
      h3 { margin: 0.75rem 0 0.35rem 0; font-size: 1.2rem; color: #1e293b; }
      p { margin-bottom: 0; font-size: 0.9rem; }
    }
    .notifs-list { display: flex; flex-direction: column; gap: 0.75rem; }
    .notif-item {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1rem 1.25rem;
      display: flex;
      gap: 1rem;
      align-items: flex-start;
      transition: all 0.2s;
      &.unread {
        background: #f0f7ff;
        border-left: 4px solid #2563eb;
      }
    }
    .notif-indicator {
      width: 12px;
      display: flex;
      align-items: center;
      justify-content: center;
      padding-top: 0.25rem;
    }
    .dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #2563eb;
    }
    .notif-body { flex: 1 1 auto; }
    .notif-top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 0.35rem;
    }
    .notif-subject {
      margin: 0;
      font-size: 0.95rem;
      font-weight: 700;
      color: #0f172a;
    }
    .notif-time {
      font-size: 0.775rem;
      color: #64748b;
    }
    .notif-message {
      margin: 0 0 0.5rem 0;
      font-size: 0.85rem;
      color: #334155;
      line-height: 1.4;
    }
    .notif-bottom {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .category-pill {
      font-size: 0.725rem;
      background: #e2e8f0;
      color: #475569;
      padding: 0.15rem 0.5rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .btn-mark-single {
      background: none;
      border: none;
      color: #2563eb;
      font-size: 0.8rem;
      font-weight: 600;
      cursor: pointer;
      &:hover { text-decoration: underline; }
    }
    .prefs-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.5rem;
    }
    .prefs-header {
      margin-bottom: 1.25rem;
      h3 { margin: 0 0 0.25rem 0; font-size: 1.15rem; color: #1e293b; }
      p { margin: 0; font-size: 0.85rem; }
    }
    .prefs-table-wrap { overflow-x: auto; margin-bottom: 1.5rem; }
    .prefs-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
      th, td { padding: 0.85rem 1rem; border-bottom: 1px solid #e2e8f0; }
      th { background: #f8fafc; font-weight: 600; color: #475569; }
      .text-center { text-align: center; }
    }
    .category-desc {
      font-size: 0.775rem;
      color: #64748b;
      margin-top: 0.2rem;
    }
    .mandatory-tag {
      font-size: 0.725rem;
      background: #fee2e2;
      color: #b91c1c;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .optional-tag {
      font-size: 0.725rem;
      background: #f1f5f9;
      color: #64748b;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
    }
    .prefs-actions { display: flex; justify-content: flex-end; }
    .btn-save-prefs {
      background: #2563eb;
      color: #fff;
      border: none;
      padding: 0.6rem 1.5rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 600;
      cursor: pointer;
      &:hover:not(:disabled) { background: #1d4ed8; }
      &:disabled { background: #cbd5e1; cursor: not-allowed; }
    }
  `]
})
export class MemberNotificationsComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly toast = inject(ToastService);
  private readonly cdr = inject(ChangeDetectorRef);

  activeTab: 'inbox' | 'preferences' = 'inbox';

  // Inbox state
  loadingNotifs = true;
  errorNotifs: string | null = null;
  notifsPaged: PagedList<NotificationDto> | null = null;
  currentNotifPage = 1;
  unreadOnlyFilter = false;
  unreadCount = 0;
  markingAll = false;
  markingId: string | null = null;

  // Preferences state
  loadingPrefs = false;
  errorPrefs: string | null = null;
  preferences: NotificationPreferenceDto[] = [];
  savingPrefs = false;

  ngOnInit(): void {
    this.loadUnreadCount();
    this.loadNotifs(1);
  }

  setTab(tab: 'inbox' | 'preferences'): void {
    this.activeTab = tab;
    if (tab === 'preferences' && this.preferences.length === 0) {
      this.loadPreferences();
    }
  }

  loadUnreadCount(): void {
    this.memberPortalService.getUnreadNotificationCount().subscribe({
      next: (res) => {
        this.unreadCount = res?.count || 0;
        this.cdr.markForCheck();
      },
      error: () => {}
    });
  }

  loadNotifs(page: number): void {
    this.loadingNotifs = true;
    this.errorNotifs = null;
    this.memberPortalService.getNotifications(page, 15, this.unreadOnlyFilter).subscribe({
      next: (res) => {
        this.notifsPaged = res;
        this.currentNotifPage = page;
        this.loadingNotifs = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorNotifs = err.error?.detail || err.error?.message || 'Failed to load notifications.';
        this.loadingNotifs = false;
        this.cdr.markForCheck();
      }
    });
  }

  toggleUnreadFilter(unreadOnly: boolean): void {
    this.unreadOnlyFilter = unreadOnly;
    this.loadNotifs(1);
  }

  onNotifPageChange(page: number): void {
    this.loadNotifs(page);
  }

  markSingleAsRead(n: NotificationDto): void {
    this.markingId = n.id;
    this.memberPortalService.markNotificationRead(n.id).subscribe({
      next: () => {
        n.isRead = true;
        this.markingId = null;
        this.unreadCount = Math.max(0, this.unreadCount - 1);
        this.cdr.markForCheck();
      },
      error: () => {
        this.markingId = null;
        this.cdr.markForCheck();
      }
    });
  }

  markAllAsRead(): void {
    this.markingAll = true;
    this.memberPortalService.markAllNotificationsRead().subscribe({
      next: () => {
        this.toast.success('All notifications marked as read.', 'Success');
        this.markingAll = false;
        this.unreadCount = 0;
        this.cdr.markForCheck();
        this.loadNotifs(this.currentNotifPage);
      },
      error: () => {
        this.markingAll = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadPreferences(): void {
    this.loadingPrefs = true;
    this.errorPrefs = null;
    this.memberPortalService.getNotificationPreferences().subscribe({
      next: (res) => {
        this.preferences = res || [];
        this.loadingPrefs = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorPrefs = err.error?.detail || err.error?.message || 'Failed to load preferences.';
        this.loadingPrefs = false;
        this.cdr.markForCheck();
      }
    });
  }

  savePreferences(): void {
    this.savingPrefs = true;
    this.memberPortalService.updateNotificationPreferences(this.preferences).subscribe({
      next: () => {
        this.toast.success('Your communication preferences have been saved.', 'Preferences Updated');
        this.savingPrefs = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Failed to update preferences.';
        this.toast.error(msg, 'Save Error');
        this.savingPrefs = false;
        this.cdr.markForCheck();
      }
    });
  }

  formatCategory(category: string): string {
    switch (category) {
      case 'Circulation': return 'Loan Due & Renewal Alerts';
      case 'Reservation': return 'Hold & Pickup Notices';
      case 'Overdue': return 'Overdue & Late Notices';
      case 'Fine': return 'Fine & Payment Confirmations';
      default: return category;
    }
  }

  getCategoryDescription(category: string): string {
    switch (category) {
      case 'Circulation': return 'Reminders before due dates and renewal status notifications.';
      case 'Reservation': return 'Alerts when held books are ready for pickup at your branch.';
      case 'Overdue': return 'Urgent alerts for overdue materials and potential suspensions.';
      case 'Fine': return 'Fee assessments and payment transaction acknowledgments.';
      default: return 'System administrative notices.';
    }
  }
}
