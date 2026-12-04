import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NotificationService } from '../../core/services/notification.service';
import { SignalrNotificationService } from '../../core/services/signalr-notification.service';
import {
  NotificationDto,
  NotificationPreferenceDto,
  NotificationSummaryDto,
  NotificationTemplateDto
} from '../../core/models/notification.models';

@Component({
  selector: 'app-notification-center',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="notification-center-container">
      <!-- Header -->
      <div class="header-section">
        <div class="title-meta">
          <h1>Notification Center</h1>
          <p class="subtitle">
            Enterprise real-time communications, circulation notices, reservation alerts, and channel preferences
          </p>
        </div>
        <div class="header-actions">
          <div class="connection-status" [class.connected]="signalrService.connected()">
            <span class="status-dot"></span>
            <span class="status-label">{{ signalrService.connected() ? 'SignalR Live WebSocket' : 'Offline / Polling' }}</span>
          </div>
          <button class="btn btn-outline" (click)="loadAllData()">
            🔄 Refresh
          </button>
          <button class="btn btn-primary" (click)="markAllAsRead()" [disabled]="loading()">
            ✓ Mark All As Read
          </button>
        </div>
      </div>

      <!-- KPI Summary Cards -->
      <div class="kpi-grid">
        <div class="kpi-card">
          <div class="kpi-label">Total Notifications</div>
          <div class="kpi-value">{{ summary()?.totalCount ?? notifications().length }}</div>
        </div>
        <div class="kpi-card highlight">
          <div class="kpi-label">Unread Alerts</div>
          <div class="kpi-value">{{ signalrService.liveUnreadCount() || (summary()?.unreadCount ?? 0) }}</div>
        </div>
        <div class="kpi-card">
          <div class="kpi-label">Delivered Messages</div>
          <div class="kpi-value">{{ summary()?.sentCount ?? 0 }}</div>
        </div>
        <div class="kpi-card">
          <div class="kpi-label">Active Templates</div>
          <div class="kpi-value">{{ templates().length }}</div>
        </div>
      </div>

      <!-- Tab Navigation -->
      <div class="tab-bar">
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'alerts'"
          (click)="activeTab.set('alerts')"
        >
          🔔 In-App Alerts ({{ notifications().length }})
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'preferences'"
          (click)="activeTab.set('preferences')"
        >
          ⚙️ Notification Preferences
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'templates'"
          (click)="activeTab.set('templates')"
        >
          📄 Templates Reference
        </button>
      </div>

      <!-- Tab 1: Alerts Stream -->
      <div *ngIf="activeTab() === 'alerts'" class="tab-content">
        <!-- Filter Toolbar -->
        <div class="filter-toolbar">
          <div class="search-box">
            <input
              type="text"
              placeholder="Search notifications by subject or message..."
              [(ngModel)]="searchQuery"
              (input)="applyFilter()"
            />
          </div>
          <div class="filter-chips">
            <button
              class="chip"
              [class.active]="selectedCategory() === 'all'"
              (click)="setCategory('all')"
            >
              All
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'unread'"
              (click)="setCategory('unread')"
            >
              Unread Only
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'Circulation'"
              (click)="setCategory('Circulation')"
            >
              Circulation
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'Reservations'"
              (click)="setCategory('Reservations')"
            >
              Reservations
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'Fines'"
              (click)="setCategory('Fines')"
            >
              Fines
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'Procurement'"
              (click)="setCategory('Procurement')"
            >
              Procurement
            </button>
            <button
              class="chip"
              [class.active]="selectedCategory() === 'System'"
              (click)="setCategory('System')"
            >
              System
            </button>
          </div>
        </div>

        <!-- Notification List -->
        <div class="notification-list" *ngIf="filteredNotifications().length > 0; else emptyState">
          <div
            *ngFor="let item of filteredNotifications()"
            class="notification-card"
            [class.unread]="!item.isRead"
          >
            <div class="card-icon">
              {{ getCategoryIcon(item.type) }}
            </div>
            <div class="card-body">
              <div class="card-header-line">
                <span class="badge" [class]="'badge-' + item.type.toLowerCase()">{{ item.type }}</span>
                <span class="channel-tag">{{ item.channel }}</span>
                <span class="timestamp">{{ item.createdAtUtc | date:'short' }}</span>
                <span *ngIf="!item.isRead" class="unread-dot" title="Unread"></span>
              </div>
              <h3 class="subject-title">{{ item.subject }}</h3>
              <p class="body-text">{{ item.body }}</p>
              <div class="card-footer-meta">
                <span *ngIf="item.recipient" class="recipient-info">To: {{ item.recipient }}</span>
                <span *ngIf="item.status" class="status-pill">{{ item.status }}</span>
              </div>
            </div>
            <div class="card-actions">
              <button
                *ngIf="item.navigationUrl"
                class="btn btn-sm btn-primary"
                (click)="navigateTo(item)"
              >
                View Target ↗
              </button>
              <button
                *ngIf="!item.isRead"
                class="btn btn-sm btn-outline"
                (click)="markAsRead(item)"
              >
                Mark Read
              </button>
            </div>
          </div>
        </div>

        <ng-template #emptyState>
          <div class="empty-state">
            <span class="empty-icon">📭</span>
            <h3>No notifications to display</h3>
            <p>You're all caught up! New alerts and notices will appear here in real-time.</p>
          </div>
        </ng-template>
      </div>

      <!-- Tab 2: Notification Preferences -->
      <div *ngIf="activeTab() === 'preferences'" class="tab-content">
        <div class="info-banner">
          <span class="info-icon">ℹ️</span>
          <div>
            <strong>Delivery Channel Preferences</strong>
            <p>Choose how you want to receive library notifications. Security alerts and mandatory system messages cannot be disabled.</p>
          </div>
        </div>

        <div class="preferences-table-card">
          <table class="data-table">
            <thead>
              <tr>
                <th>Category</th>
                <th>In-App Alert</th>
                <th>Email Delivery</th>
                <th>Requirement</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let pref of preferences()">
                <td>
                  <div class="cat-cell">
                    <span class="cat-icon">{{ getPrefIcon(pref.category) }}</span>
                    <div>
                      <strong>{{ pref.category }}</strong>
                      <div class="cat-desc">{{ getPrefDescription(pref.category) }}</div>
                    </div>
                  </div>
                </td>
                <td>
                  <label class="toggle-switch">
                    <input
                      type="checkbox"
                      [(ngModel)]="pref.inAppEnabled"
                      [disabled]="pref.isMandatory"
                    />
                    <span class="slider"></span>
                  </label>
                </td>
                <td>
                  <label class="toggle-switch">
                    <input
                      type="checkbox"
                      [(ngModel)]="pref.emailEnabled"
                      [disabled]="pref.isMandatory"
                    />
                    <span class="slider"></span>
                  </label>
                </td>
                <td>
                  <span *ngIf="pref.isMandatory" class="badge badge-mandatory">Mandatory (Security)</span>
                  <span *ngIf="!pref.isMandatory" class="badge badge-optional">Configurable</span>
                </td>
              </tr>
            </tbody>
          </table>

          <div class="pref-actions">
            <span *ngIf="prefSaveSuccess()" class="success-message">✓ Preferences successfully updated!</span>
            <button class="btn btn-primary" (click)="savePreferences()" [disabled]="savingPrefs()">
              {{ savingPrefs() ? 'Saving...' : 'Save Preferences' }}
            </button>
          </div>
        </div>
      </div>

      <!-- Tab 3: Templates Reference -->
      <div *ngIf="activeTab() === 'templates'" class="tab-content">
        <div class="templates-grid">
          <div *ngFor="let t of templates()" class="template-card">
            <div class="template-header">
              <span class="template-code">{{ t.templateCode }}</span>
              <span class="badge" [class.badge-active]="t.isActive">{{ t.isActive ? 'Active' : 'Inactive' }}</span>
            </div>
            <h4>{{ t.name }}</h4>
            <div class="template-detail">
              <strong>Channel:</strong> {{ t.channel }}
            </div>
            <div class="template-detail">
              <strong>Subject:</strong> <code>{{ t.subjectTemplate }}</code>
            </div>
            <div class="template-detail">
              <strong>Body:</strong>
              <pre class="body-preview">{{ t.bodyTemplate }}</pre>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .notification-center-container {
      padding: 1.5rem;
      max-width: 1300px;
      margin: 0 auto;
      font-family: inherit;
    }
    .header-section {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
      flex-wrap: wrap;
      gap: 1rem;
    }
    .title-meta h1 {
      margin: 0 0 0.25rem 0;
      font-size: 1.75rem;
      font-weight: 700;
      color: #1e293b;
    }
    .subtitle {
      margin: 0;
      color: #64748b;
      font-size: 0.95rem;
    }
    .header-actions {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }
    .connection-status {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      padding: 0.35rem 0.75rem;
      border-radius: 9999px;
      font-size: 0.8rem;
      font-weight: 600;
      background: #f1f5f9;
      color: #64748b;
    }
    .connection-status.connected {
      background: #dcfce7;
      color: #15803d;
    }
    .status-dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #94a3b8;
    }
    .connection-status.connected .status-dot {
      background: #22c55e;
    }
    .btn {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      font-weight: 600;
      cursor: pointer;
      border: 1px solid transparent;
      font-size: 0.875rem;
      transition: all 0.2s;
    }
    .btn-primary {
      background: #3b82f6;
      color: white;
    }
    .btn-primary:hover {
      background: #2563eb;
    }
    .btn-outline {
      background: white;
      border-color: #cbd5e1;
      color: #475569;
    }
    .btn-outline:hover {
      background: #f8fafc;
    }
    .btn-sm {
      padding: 0.35rem 0.75rem;
      font-size: 0.8rem;
    }
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .kpi-card {
      background: white;
      padding: 1.25rem;
      border-radius: 8px;
      border: 1px solid #e2e8f0;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }
    .kpi-card.highlight {
      border-left: 4px solid #3b82f6;
    }
    .kpi-label {
      font-size: 0.825rem;
      color: #64748b;
      text-transform: uppercase;
      font-weight: 600;
      margin-bottom: 0.25rem;
    }
    .kpi-value {
      font-size: 1.75rem;
      font-weight: 700;
      color: #0f172a;
    }
    .tab-bar {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
      margin-bottom: 1.5rem;
    }
    .tab-btn {
      background: none;
      border: none;
      padding: 0.75rem 1.25rem;
      font-weight: 600;
      font-size: 0.95rem;
      color: #64748b;
      cursor: pointer;
      border-bottom: 2px solid transparent;
      margin-bottom: -2px;
    }
    .tab-btn.active {
      color: #3b82f6;
      border-bottom-color: #3b82f6;
    }
    .filter-toolbar {
      display: flex;
      flex-wrap: wrap;
      gap: 1rem;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.25rem;
    }
    .search-box input {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      border: 1px solid #cbd5e1;
      width: 320px;
      font-size: 0.875rem;
    }
    .filter-chips {
      display: flex;
      gap: 0.5rem;
      flex-wrap: wrap;
    }
    .chip {
      background: white;
      border: 1px solid #cbd5e1;
      padding: 0.35rem 0.85rem;
      border-radius: 9999px;
      font-size: 0.8rem;
      font-weight: 600;
      color: #475569;
      cursor: pointer;
    }
    .chip.active {
      background: #3b82f6;
      color: white;
      border-color: #3b82f6;
    }
    .notification-list {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }
    .notification-card {
      display: flex;
      gap: 1rem;
      background: white;
      padding: 1rem 1.25rem;
      border-radius: 8px;
      border: 1px solid #e2e8f0;
      transition: all 0.15s ease-in-out;
    }
    .notification-card.unread {
      border-left: 4px solid #3b82f6;
      background: #f8faff;
    }
    .card-icon {
      font-size: 1.5rem;
      align-self: flex-start;
      padding-top: 0.25rem;
    }
    .card-body {
      flex: 1;
    }
    .card-header-line {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      margin-bottom: 0.35rem;
    }
    .badge {
      font-size: 0.7rem;
      font-weight: 700;
      padding: 0.2rem 0.5rem;
      border-radius: 4px;
      text-transform: uppercase;
      background: #e2e8f0;
      color: #334155;
    }
    .badge-mandatory {
      background: #fee2e2;
      color: #991b1b;
    }
    .badge-optional {
      background: #dbeafe;
      color: #1e40af;
    }
    .channel-tag {
      font-size: 0.75rem;
      color: #94a3b8;
    }
    .timestamp {
      font-size: 0.75rem;
      color: #64748b;
      margin-left: auto;
    }
    .unread-dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #3b82f6;
    }
    .subject-title {
      margin: 0 0 0.35rem 0;
      font-size: 1rem;
      font-weight: 600;
      color: #1e293b;
    }
    .body-text {
      margin: 0 0 0.5rem 0;
      font-size: 0.875rem;
      color: #475569;
      line-height: 1.4;
    }
    .card-footer-meta {
      display: flex;
      gap: 0.75rem;
      font-size: 0.75rem;
      color: #64748b;
    }
    .status-pill {
      background: #f1f5f9;
      padding: 0.1rem 0.4rem;
      border-radius: 4px;
    }
    .card-actions {
      display: flex;
      flex-direction: column;
      gap: 0.4rem;
      align-self: center;
    }
    .empty-state {
      text-align: center;
      padding: 4rem 1rem;
      background: white;
      border-radius: 8px;
      border: 1px dashed #cbd5e1;
    }
    .empty-icon {
      font-size: 3rem;
      margin-bottom: 0.75rem;
      display: block;
    }
    .info-banner {
      display: flex;
      gap: 0.75rem;
      background: #eff6ff;
      border: 1px solid #bfdbfe;
      padding: 1rem;
      border-radius: 8px;
      margin-bottom: 1.5rem;
      color: #1e40af;
    }
    .preferences-table-card {
      background: white;
      border-radius: 8px;
      border: 1px solid #e2e8f0;
      padding: 1rem;
    }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      text-align: left;
    }
    .data-table th, .data-table td {
      padding: 0.875rem;
      border-bottom: 1px solid #e2e8f0;
    }
    .cat-cell {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }
    .cat-desc {
      font-size: 0.8rem;
      color: #64748b;
    }
    .toggle-switch {
      position: relative;
      display: inline-block;
      width: 44px;
      height: 24px;
    }
    .toggle-switch input {
      opacity: 0;
      width: 0;
      height: 0;
    }
    .slider {
      position: absolute;
      cursor: pointer;
      top: 0; left: 0; right: 0; bottom: 0;
      background-color: #ccc;
      transition: .3s;
      border-radius: 24px;
    }
    .slider:before {
      position: absolute;
      content: "";
      height: 18px; width: 18px;
      left: 3px; bottom: 3px;
      background-color: white;
      transition: .3s;
      border-radius: 50%;
    }
    input:checked + .slider {
      background-color: #3b82f6;
    }
    input:checked + .slider:before {
      transform: translateX(20px);
    }
    input:disabled + .slider {
      opacity: 0.5;
      cursor: not-allowed;
    }
    .pref-actions {
      display: flex;
      justify-content: flex-end;
      align-items: center;
      gap: 1rem;
      margin-top: 1.25rem;
    }
    .success-message {
      color: #16a34a;
      font-weight: 600;
      font-size: 0.875rem;
    }
    .templates-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
      gap: 1rem;
    }
    .template-card {
      background: white;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1rem 1.25rem;
    }
    .template-header {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.5rem;
    }
    .template-code {
      font-family: monospace;
      font-weight: 700;
      color: #3b82f6;
    }
    .badge-active {
      background: #dcfce7;
      color: #15803d;
    }
    .template-detail {
      font-size: 0.85rem;
      color: #475569;
      margin-top: 0.4rem;
    }
    .body-preview {
      background: #f8fafc;
      padding: 0.5rem;
      border-radius: 4px;
      font-size: 0.775rem;
      white-space: pre-wrap;
      word-break: break-word;
      margin-top: 0.25rem;
      border: 1px solid #e2e8f0;
    }
  `]
})
export class NotificationCenterComponent implements OnInit {
  private notificationService = inject(NotificationService);
  public signalrService = inject(SignalrNotificationService);
  private router = inject(Router);

  public activeTab = signal<'alerts' | 'preferences' | 'templates'>('alerts');
  public selectedCategory = signal<string>('all');
  public searchQuery = '';

  public notifications = signal<NotificationDto[]>([]);
  public preferences = signal<NotificationPreferenceDto[]>([]);
  public templates = signal<NotificationTemplateDto[]>([]);
  public summary = signal<NotificationSummaryDto | null>(null);

  public loading = signal<boolean>(false);
  public savingPrefs = signal<boolean>(false);
  public prefSaveSuccess = signal<boolean>(false);

  ngOnInit(): void {
    this.signalrService.connect();
    this.loadAllData();
  }

  public loadAllData(): void {
    this.loading.set(true);

    this.notificationService.getNotifications({ pageSize: 50 }).subscribe({
      next: (res) => {
        this.notifications.set(res.items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.notificationService.getSummary().subscribe({
      next: (sum) => this.summary.set(sum)
    });

    this.notificationService.getPreferences().subscribe({
      next: (prefs) => this.preferences.set(prefs)
    });

    this.notificationService.getTemplates().subscribe({
      next: (tpls) => this.templates.set(tpls)
    });
  }

  public filteredNotifications(): NotificationDto[] {
    const list = this.notifications();
    const cat = this.selectedCategory();
    const query = this.searchQuery.trim().toLowerCase();

    return list.filter((item) => {
      // Category filter
      if (cat === 'unread' && item.isRead) return false;
      if (cat !== 'all' && cat !== 'unread') {
        const itemCat = this.resolveCategory(item.type);
        if (itemCat !== cat) return false;
      }

      // Query filter
      if (query) {
        const matchSubject = item.subject?.toLowerCase().includes(query);
        const matchBody = item.body?.toLowerCase().includes(query);
        if (!matchSubject && !matchBody) return false;
      }

      return true;
    });
  }

  public setCategory(cat: string): void {
    this.selectedCategory.set(cat);
  }

  public applyFilter(): void {
    // Triggers change detection for filteredNotifications
  }

  public markAsRead(item: NotificationDto): void {
    this.notificationService.markAsRead(item.id).subscribe({
      next: () => {
        item.isRead = true;
        const currentCount = this.signalrService.liveUnreadCount();
        if (currentCount > 0) {
          this.signalrService.liveUnreadCount.set(currentCount - 1);
        }
      }
    });
  }

  public markAllAsRead(): void {
    this.loading.set(true);
    this.notificationService.markAllAsRead().subscribe({
      next: () => {
        this.notifications.update((list) =>
          list.map((n) => ({ ...n, isRead: true }))
        );
        this.signalrService.liveUnreadCount.set(0);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  public navigateTo(item: NotificationDto): void {
    if (!item.isRead) {
      this.markAsRead(item);
    }
    if (item.navigationUrl) {
      this.router.navigateByUrl(item.navigationUrl);
    }
  }

  public savePreferences(): void {
    this.savingPrefs.set(true);
    this.prefSaveSuccess.set(false);

    const payload = this.preferences().map((p) => ({
      category: p.category,
      inAppEnabled: p.inAppEnabled,
      emailEnabled: p.emailEnabled
    }));

    this.notificationService.updatePreferences(payload).subscribe({
      next: () => {
        this.savingPrefs.set(false);
        this.prefSaveSuccess.set(true);
        setTimeout(() => this.prefSaveSuccess.set(false), 3000);
      },
      error: () => this.savingPrefs.set(false)
    });
  }

  public getCategoryIcon(type: string): string {
    const cat = this.resolveCategory(type);
    return this.getPrefIcon(cat);
  }

  public getPrefIcon(category: string): string {
    switch (category) {
      case 'Circulation': return '📖';
      case 'Reservations': return '🔖';
      case 'Fines': return '💰';
      case 'Membership': return '💳';
      case 'Procurement': return '📦';
      default: return '🔔';
    }
  }

  public getPrefDescription(category: string): string {
    switch (category) {
      case 'Circulation': return 'Loan due date reminders, renewal alerts, and overdue return notices';
      case 'Reservations': return 'Book availability alerts for pickup and reservation queue status changes';
      case 'Fines': return 'Fine assessment alerts and payment receipts';
      case 'Membership': return 'Membership expiration notices and renewal confirmations';
      case 'Procurement': return 'Purchase order updates, vendor alerts, and stock receipt confirmations';
      default: return 'Security alerts, password resets, and critical system announcements';
    }
  }

  private resolveCategory(type: string): string {
    switch (type) {
      case 'DueReminder':
      case 'OverdueNotice':
      case 'RenewalAlert':
        return 'Circulation';
      case 'HoldAvailable':
      case 'HoldExpiring':
      case 'HoldCancelled':
        return 'Reservations';
      case 'FineAlert':
      case 'PaymentReceipt':
        return 'Fines';
      case 'MembershipExpiring':
      case 'MemberRegistered':
        return 'Membership';
      case 'ProcurementAlert':
      case 'PurchaseOrderAlert':
        return 'Procurement';
      default:
        return 'System';
    }
  }
}
