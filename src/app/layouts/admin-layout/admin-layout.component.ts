import { Component, OnInit, computed, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container.component';
import { NotificationService } from '../../core/services/notification.service';
import { SignalrNotificationService } from '../../core/services/signalr-notification.service';
import { NotificationDto } from '../../core/models/notification.models';
import { AuthService } from '../../core/services/auth.service';
import { PermissionService } from '../../core/services/permission.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, ToastContainerComponent],
  template: `
    <div class="admin-wrapper" [class.sidebar-collapsed]="isSidebarCollapsed()">
      <!-- Sidebar Navigation -->
      <aside class="sidebar" aria-label="Staff navigation">
        <div class="sidebar-brand">
          <span class="brand-icon" aria-hidden="true">
            <svg viewBox="0 0 36 36" width="26" height="26" fill="none">
              <rect x="2" y="2" width="32" height="32" rx="8" fill="rgba(255,255,255,0.14)"/>
              <path d="M8 12C8 10.8 9 10 10.2 10C13.6 10 16.4 11 18 12.8V26C16.2 24.4 13.5 23.6 10.2 23.6C9 23.6 8 22.8 8 21.6V12Z" fill="#4ade80"/>
              <path d="M28 12C28 10.8 27 10 25.8 10C22.4 10 19.6 11 18 12.8V26C19.8 24.4 22.5 23.6 25.8 23.6C27 23.6 28 22.8 28 21.6V12Z" fill="#93c5fd"/>
            </svg>
          </span>
          <div class="brand-meta">
            <span class="brand-text">Enterprise LMS</span>
            <span class="brand-sub">Library Management System</span>
          </div>
        </div>
        <nav class="sidebar-nav">
          <ng-container *ngIf="isSuperAdmin()">
            <div class="nav-section-title">PLATFORM</div>
            <a routerLink="/platform-admin" routerLinkActive="active" class="nav-item">
              <span class="nav-icon" aria-hidden="true">🏢</span>
              <span class="nav-label">Platform Admin</span>
            </a>
          </ng-container>

          <div class="nav-section-title">INSTITUTION</div>
          <a *ngIf="canViewInstitutionAdmin()" routerLink="/institution-admin" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">⚙️</span>
            <span class="nav-label">Institution Admin</span>
          </a>
          <a routerLink="/librarian" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">📖</span>
            <span class="nav-label">Circulation Desk</span>
          </a>
          <a *ngIf="hasPermission('Reservations.View')" routerLink="/reservations" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">🔖</span>
            <span class="nav-label">Reservations & Holds</span>
          </a>
          <a *ngIf="hasPermission('Finance.View')" routerLink="/finance" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">💰</span>
            <span class="nav-label">Fines & Payments</span>
          </a>
          <a *ngIf="hasPermission('Procurement.View')" routerLink="/procurement" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">📦</span>
            <span class="nav-label">Procurement & Vendors</span>
          </a>
          <a *ngIf="hasPermission('Digital.View')" routerLink="/digital-library" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">💾</span>
            <span class="nav-label">Digital Library</span>
          </a>
          <a *ngIf="hasPermission('Events.View')" routerLink="/events" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">📅</span>
            <span class="nav-label">Events & Programs</span>
          </a>

          <div class="nav-section-title">COMMUNICATION</div>
          <a routerLink="/notifications" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">🔔</span>
            <span class="nav-label">Notification Center</span>
          </a>

          <div class="nav-section-title">SYSTEM & DATA</div>
          <a routerLink="/search" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">🔎</span>
            <span class="nav-label">Global Search</span>
          </a>
          <a *ngIf="hasAnyPermission(['Books.Import', 'Members.Import', 'Reports.Export'])" routerLink="/import-export" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">📦</span>
            <span class="nav-label">Import & Export</span>
          </a>
          <a *ngIf="hasPermission('Integrations.View')" routerLink="/integrations" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">⚡</span>
            <span class="nav-label">Integrations & APIs</span>
          </a>

          <ng-container *ngIf="hasAnyPermission(['Reports.View', 'Analytics.View'])">
            <div class="nav-section-title">REPORTS & ANALYTICS</div>
            <a *ngIf="hasPermission('Reports.View')" routerLink="/reports" routerLinkActive="active" class="nav-item">
              <span class="nav-icon" aria-hidden="true">📊</span>
              <span class="nav-label">Reports Center</span>
            </a>
            <a *ngIf="hasPermission('Analytics.View')" routerLink="/analytics" routerLinkActive="active" class="nav-item">
              <span class="nav-icon" aria-hidden="true">📈</span>
              <span class="nav-label">Analytics Dashboard</span>
            </a>
          </ng-container>

          <ng-container *ngIf="hasAnyPermission(['Settings.View', 'Settings.Manage', 'AuditLogs.View'])">
            <div class="nav-section-title">ADMINISTRATION</div>
            <a *ngIf="hasAnyPermission(['Settings.View', 'Settings.Manage'])" routerLink="/settings" routerLinkActive="active" class="nav-item">
              <span class="nav-icon" aria-hidden="true">⚙️</span>
              <span class="nav-label">System Settings</span>
            </a>
            <a *ngIf="hasPermission('AuditLogs.View')" routerLink="/audit-logs" routerLinkActive="active" class="nav-item">
              <span class="nav-icon" aria-hidden="true">🛡️</span>
              <span class="nav-label">Audit Logs</span>
            </a>
          </ng-container>

          <div class="nav-section-title">PORTALS</div>
          <a routerLink="/member" routerLinkActive="active" class="nav-item">
            <span class="nav-icon" aria-hidden="true">👤</span>
            <span class="nav-label">Member Portal</span>
          </a>
          <a routerLink="/opac" class="nav-item">
            <span class="nav-icon" aria-hidden="true">🔍</span>
            <span class="nav-label">Public OPAC</span>
          </a>
        </nav>
      </aside>

      <!-- Main Layout Body -->
      <div class="main-container">
        <!-- Top Navigation Bar -->
        <header class="topbar">
          <div class="topbar-left">
            <button
              type="button"
              class="sidebar-toggle"
              (click)="toggleSidebar()"
              [attr.aria-expanded]="!isSidebarCollapsed()"
              aria-label="Toggle navigation sidebar"
            >
              ☰
            </button>
            <div class="tenant-badge">
              <span class="tenant-indicator"></span>
              <span class="tenant-name">Default Institution</span>
            </div>
          </div>

          <a routerLink="/search" class="topbar-search-pill" title="Open Global Search">
            <span>🔍 Search tenants, users, books, or any resource...</span>
            <kbd>Ctrl + K</kbd>
          </a>

          <div class="topbar-right">
            <div class="notification-bell-container" (keydown.escape)="showNotificationsDropdown.set(false)">
              <button
                type="button"
                class="notification-bell-btn"
                (click)="toggleNotificationDropdown()"
                [attr.aria-expanded]="showNotificationsDropdown()"
                aria-label="Notifications"
                title="Notifications"
              >
                🔔
                <span *ngIf="unreadCount() > 0" class="badge-count">{{ unreadCount() > 99 ? '99+' : unreadCount() }}</span>
              </button>

              <!-- Quick Notification Dropdown -->
              <div *ngIf="showNotificationsDropdown()" class="notification-dropdown" role="region" aria-label="Recent notifications">
                <div class="dropdown-header">
                  <strong>Notifications</strong>
                  <a routerLink="/notifications" (click)="showNotificationsDropdown.set(false)" class="view-all-link">View All</a>
                </div>
                <div class="dropdown-body">
                  <div *ngIf="recentNotifications().length === 0" class="dropdown-empty">
                    No recent notifications
                  </div>
                  <div
                    *ngFor="let item of recentNotifications()"
                    class="dropdown-item"
                    [class.unread]="!item.isRead"
                    (click)="openNotification(item)"
                  >
                    <div class="item-title">{{ item.subject }}</div>
                    <div class="item-preview">{{ item.body }}</div>
                    <div class="item-time">{{ item.createdAtUtc | date:'shortTime' }}</div>
                  </div>
                </div>
                <div class="dropdown-footer">
                  <button type="button" class="btn-link" (click)="markAllDropdownRead()">Mark all as read</button>
                </div>
              </div>
            </div>

            <div class="user-profile">
              <div class="avatar" aria-hidden="true">{{ userInitials() }}</div>
              <div class="user-meta">
                <span class="user-name">{{ userDisplayName() }}</span>
                <span class="user-role">{{ userPrimaryRole() }}</span>
              </div>
              <button
                type="button"
                class="btn-signout"
                (click)="logout()"
                aria-label="Sign out"
                title="Sign out"
              >
                Sign Out
              </button>
            </div>
          </div>
        </header>

        <!-- Main Content Area -->
        <main class="content-area">
          <router-outlet></router-outlet>
        </main>
      </div>

      <app-toast-container></app-toast-container>
    </div>
  `,
  styles: [`
    .admin-wrapper {
      display: flex;
      min-height: 100vh;
      background-color: var(--color-bg-app);
    }

    .sidebar {
      width: 250px;
      background: linear-gradient(180deg, #064e3b 0%, #065f46 58%, #047857 100%);
      color: var(--color-text-inverse);
      display: flex;
      flex-direction: column;
      flex-shrink: 0;
      position: sticky;
      top: 0;
      height: 100vh;
      overflow-y: auto;
      transition: width var(--transition-normal);
      z-index: 100;
    }

    .sidebar-brand {
      height: 62px;
      display: flex;
      align-items: center;
      gap: 0.65rem;
      padding: 0 1rem;
      border-bottom: 1px solid rgba(255, 255, 255, 0.12);
    }

    .brand-meta {
      display: flex;
      flex-direction: column;
      line-height: 1.15;
    }

    .brand-text {
      font-size: 0.98rem;
      font-weight: 700;
      letter-spacing: -0.02em;
      color: #ffffff;
    }

    .brand-sub {
      font-size: 0.66rem;
      color: rgba(255, 255, 255, 0.72);
    }

    .topbar-search-pill {
      display: inline-flex;
      align-items: center;
      justify-content: space-between;
      gap: 1rem;
      min-width: 260px;
      padding: 0.36rem 0.75rem;
      border-radius: 9999px;
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      color: #64748b;
      font-size: 0.78rem;
      text-decoration: none;
    }
    .topbar-search-pill:hover { border-color: #86efac; background: #f0fdf4; color: #15803d; }
    .topbar-search-pill kbd { font-size: 0.68rem; padding: 0.1rem 0.35rem; background: #fff; border: 1px solid #cbd5e1; border-radius: 4px; color: #475569; }
    @media (max-width: 960px) { .topbar-search-pill { display: none; } }

    .sidebar-nav {
      padding: var(--space-4) var(--space-3);
      display: flex;
      flex-direction: column;
      gap: var(--space-1);
    }

    .nav-section-title {
      font-size: 0.65rem;
      font-weight: 700;
      color: rgba(255, 255, 255, 0.5);
      letter-spacing: 0.08em;
      margin: var(--space-3) var(--space-2) var(--space-1);
    }

    .nav-item {
      display: flex;
      align-items: center;
      gap: var(--space-3);
      padding: var(--space-2) var(--space-3);
      border-radius: var(--radius-md);
      color: rgba(255, 255, 255, 0.85);
      font-size: var(--font-size-sm);
      text-decoration: none;
      transition: background-color var(--transition-fast);

      &:hover {
        background-color: rgba(255, 255, 255, 0.1);
        color: #ffffff;
        text-decoration: none;
      }

      &.active {
        background-color: rgba(255, 255, 255, 0.18);
        box-shadow: inset 3px 0 0 #4ade80;
        color: #ffffff;
        font-weight: 600;
      }
    }

    .main-container {
      flex: 1 1 auto;
      display: flex;
      flex-direction: column;
      min-width: 0;
    }

    .topbar {
      height: 60px;
      background-color: var(--color-bg-surface);
      border-bottom: 1px solid var(--color-border);
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 0 var(--space-6);
      position: sticky;
      top: 0;
      z-index: 50;
    }

    .topbar-left {
      display: flex;
      align-items: center;
      gap: var(--space-4);
    }

    .sidebar-toggle {
      background: none;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-sm);
      padding: 4px 8px;
      cursor: pointer;
      font-size: var(--font-size-md);
    }

    .tenant-badge {
      display: flex;
      align-items: center;
      gap: var(--space-2);
      font-size: var(--font-size-xs);
      background-color: var(--color-bg-muted);
      padding: var(--space-1) var(--space-3);
      border-radius: var(--radius-full);
      color: var(--color-text-muted);
    }

    .tenant-indicator {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background-color: var(--color-success);
    }

    .topbar-right {
      display: flex;
      align-items: center;
      gap: var(--space-5);
    }

    .notification-bell-container {
      position: relative;
    }

    .notification-bell-btn {
      background: none;
      border: none;
      font-size: var(--font-size-lg);
      cursor: pointer;
      position: relative;
      padding: 4px;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .badge-count {
      position: absolute;
      top: -2px;
      right: -4px;
      background-color: #ef4444;
      color: white;
      font-size: 0.65rem;
      font-weight: 700;
      padding: 1px 5px;
      border-radius: 9999px;
      line-height: 1;
      border: 1px solid white;
    }

    .notification-dropdown {
      position: absolute;
      top: 100%;
      right: 0;
      margin-top: 8px;
      width: 320px;
      background: white;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
      z-index: 1000;
      overflow: hidden;
    }

    .dropdown-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 10px 14px;
      border-bottom: 1px solid var(--color-border);
      font-size: 0.85rem;
      background: #f8fafc;
    }

    .view-all-link {
      font-size: 0.75rem;
      color: #3b82f6;
      text-decoration: none;
      font-weight: 600;
    }

    .dropdown-body {
      max-height: 280px;
      overflow-y: auto;
    }

    .dropdown-empty {
      padding: 20px;
      text-align: center;
      color: #94a3b8;
      font-size: 0.8rem;
    }

    .dropdown-item {
      padding: 10px 14px;
      border-bottom: 1px solid #f1f5f9;
      cursor: pointer;
      transition: background 0.15s;
    }

    .dropdown-item:hover {
      background: #f8fafc;
    }

    .dropdown-item.unread {
      background: #eff6ff;
      border-left: 3px solid #3b82f6;
    }

    .item-title {
      font-size: 0.8rem;
      font-weight: 600;
      color: #1e293b;
      margin-bottom: 2px;
    }

    .item-preview {
      font-size: 0.75rem;
      color: #64748b;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }

    .item-time {
      font-size: 0.65rem;
      color: #94a3b8;
      margin-top: 4px;
    }

    .dropdown-footer {
      padding: 8px 14px;
      text-align: center;
      border-top: 1px solid var(--color-border);
      background: #f8fafc;
    }

    .btn-link {
      background: none;
      border: none;
      color: #3b82f6;
      font-size: 0.75rem;
      font-weight: 600;
      cursor: pointer;
    }

    .notification-bell {
      font-size: var(--font-size-lg);
      cursor: pointer;
      position: relative;
    }

    .badge-dot {
      position: absolute;
      top: 0;
      right: 0;
      width: 8px;
      height: 8px;
      background-color: var(--color-danger);
      border-radius: 50%;
    }

    .user-profile {
      display: flex;
      align-items: center;
      gap: var(--space-3);
    }

    .avatar {
      width: 34px;
      height: 34px;
      border-radius: 50%;
      background-color: var(--color-secondary);
      color: #ffffff;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: var(--font-size-xs);
      font-weight: 600;
    }

    .user-meta {
      display: flex;
      flex-direction: column;
    }

    .user-name {
      font-size: var(--font-size-xs);
      font-weight: 600;
      color: var(--color-text-main);
    }

    .user-role {
      font-size: 0.65rem;
      color: var(--color-text-muted);
    }

    .btn-signout {
      margin-left: var(--space-2);
      padding: var(--space-1) var(--space-3);
      border-radius: var(--radius-md);
      border: 1px solid var(--color-border);
      background-color: var(--color-bg-surface);
      color: var(--color-text-main);
      font-size: var(--font-size-xs);
      font-weight: 500;
      cursor: pointer;
      transition: background-color var(--transition-fast), border-color var(--transition-fast);

      &:hover {
        background-color: var(--color-danger-bg);
        border-color: var(--color-danger);
        color: var(--color-danger);
      }
    }

    .content-area {
      flex: 1 1 auto;
      padding: var(--space-6);
    }

    .sidebar-collapsed .sidebar {
      width: 68px;
      .brand-text, .nav-label, .nav-section-title {
        display: none;
      }
    }

    @media (max-width: 768px) {
      .sidebar {
        position: fixed;
        height: 100vh;
        left: -250px;
      }
      .sidebar-collapsed .sidebar {
        left: 0;
        width: 250px;
        .brand-text, .nav-label, .nav-section-title {
          display: block;
        }
      }
    }
  `]
})
export class AdminLayoutComponent implements OnInit {
  private notificationService = inject(NotificationService);
  public signalrService = inject(SignalrNotificationService);
  private authService = inject(AuthService);
  private permissionService = inject(PermissionService);
  private router = inject(Router);

  public isSidebarCollapsed = signal(false);
  public showNotificationsDropdown = signal(false);
  public recentNotifications = signal<NotificationDto[]>([]);
  public unreadCount = signal<number>(0);

  public readonly userDisplayName = computed(() => {
    const u = this.authService.currentUser();
    if (!u) return 'Staff User';
    const full = `${u.firstName || ''} ${u.lastName || ''}`.trim();
    return full || u.username || u.email;
  });

  public readonly userPrimaryRole = computed(() => {
    const roles = this.authService.currentUser()?.roles;
    return roles && roles.length > 0 ? roles[0] : 'Staff';
  });

  public readonly userInitials = computed(() => {
    const name = this.userDisplayName();
    const parts = name.split(/\s+/).filter(Boolean);
    if (parts.length >= 2) {
      return `${parts[0][0]}${parts[1][0]}`.toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  });

  ngOnInit(): void {
    this.signalrService.connect();
    this.refreshNotificationSummary();
  }

  isSuperAdmin(): boolean {
    return this.permissionService.hasAnyRole(['SuperAdmin', 'PlatformAdmin']);
  }

  canViewInstitutionAdmin(): boolean {
    return this.permissionService.hasAnyRole(['SuperAdmin', 'InstitutionAdmin']);
  }

  hasPermission(permission: string): boolean {
    return this.permissionService.hasPermission(permission);
  }

  hasAnyPermission(permissions: string[]): boolean {
    return this.permissionService.hasAnyPermission(permissions);
  }

  logout(): void {
    this.authService.logout();
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed.update(val => !val);
  }

  toggleNotificationDropdown(): void {
    const isShowing = !this.showNotificationsDropdown();
    this.showNotificationsDropdown.set(isShowing);
    if (isShowing) {
      this.refreshNotificationSummary();
    }
  }

  refreshNotificationSummary(): void {
    this.notificationService.getUnreadCount().subscribe({
      next: (res) => {
        this.unreadCount.set(res.unreadCount);
        this.signalrService.liveUnreadCount.set(res.unreadCount);
      }
    });

    this.notificationService.getNotifications({ pageSize: 5 }).subscribe({
      next: (res) => this.recentNotifications.set(res.items)
    });
  }

  openNotification(item: NotificationDto): void {
    this.showNotificationsDropdown.set(false);
    if (!item.isRead) {
      this.notificationService.markAsRead(item.id).subscribe({
        next: () => {
          item.isRead = true;
          this.refreshNotificationSummary();
        }
      });
    }

    if (item.navigationUrl) {
      this.router.navigateByUrl(item.navigationUrl);
    } else {
      this.router.navigateByUrl('/notifications');
    }
  }

  markAllDropdownRead(): void {
    this.notificationService.markAllAsRead().subscribe({
      next: () => {
        this.unreadCount.set(0);
        this.signalrService.liveUnreadCount.set(0);
        this.recentNotifications.update(list => list.map(n => ({ ...n, isRead: true })));
      }
    });
  }
}
