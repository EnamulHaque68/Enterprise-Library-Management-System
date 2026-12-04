import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container.component';

@Component({
  selector: 'app-member-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, ToastContainerComponent],
  template: `
    <div class="member-wrapper">
      <!-- Top Navigation Bar -->
      <header class="member-header">
        <div class="container header-container">
          <div class="brand-group">
            <a routerLink="/member" class="brand">
              <span class="brand-icon">📚</span>
              <span class="brand-name">Patron Portal</span>
            </a>
            <span class="badge-portal">Member Self-Service</span>
          </div>

          <div class="header-actions">
            <a routerLink="/opac" class="nav-link opac-link" title="Search Library Catalog">
              <span class="icon">🔍</span> Search OPAC
            </a>

            <a routerLink="/member/notifications" class="notif-bell" title="Notifications">
              <span class="bell-icon">🔔</span>
              <span *ngIf="unreadNotifCount > 0" class="notif-badge">{{ unreadNotifCount }}</span>
            </a>

            <div class="user-badge" *ngIf="authService.currentUser() as user">
              <div class="user-avatar">{{ getUserInitials(user.firstName, user.lastName) }}</div>
              <div class="user-info">
                <span class="user-name">{{ user.firstName }} {{ user.lastName }}</span>
                <span class="user-role">{{ user.email }}</span>
              </div>
            </div>

            <button class="btn-logout" (click)="logout()" title="Sign Out">
              <span>Sign Out</span>
            </button>
          </div>
        </div>
      </header>

      <!-- Sub-Navigation Bar for Member Modules -->
      <nav class="member-subnav">
        <div class="container subnav-container">
          <a routerLink="/member" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">
            <span class="nav-icon">📊</span> Dashboard
          </a>
          <a routerLink="/member/loans" routerLinkActive="active">
            <span class="nav-icon">📖</span> My Loans
          </a>
          <a routerLink="/member/reservations" routerLinkActive="active">
            <span class="nav-icon">📌</span> Holds & Reservations
          </a>
          <a routerLink="/member/digital" routerLinkActive="active">
            <span class="nav-icon">💾</span> E-Library
          </a>
          <a routerLink="/member/events" routerLinkActive="active">
            <span class="nav-icon">📅</span> Events
          </a>
          <a routerLink="/member/reading-programs" routerLinkActive="active">
            <span class="nav-icon">🏆</span> Reading Challenges
          </a>
          <a routerLink="/member/finance" routerLinkActive="active">
            <span class="nav-icon">💳</span> Fines & Payments
          </a>
          <a routerLink="/member/membership" routerLinkActive="active">
            <span class="nav-icon">🪪</span> Membership
          </a>
          <a routerLink="/member/profile" routerLinkActive="active">
            <span class="nav-icon">👤</span> My Profile
          </a>
          <a routerLink="/member/notifications" routerLinkActive="active">
            <span class="nav-icon">🔔</span> Notifications
            <span *ngIf="unreadNotifCount > 0" class="subnav-pill">{{ unreadNotifCount }}</span>
          </a>
          <a routerLink="/member/security" routerLinkActive="active">
            <span class="nav-icon">🔒</span> Security
          </a>
        </div>
      </nav>

      <!-- Main Portal Content -->
      <main class="member-content">
        <div class="container">
          <router-outlet></router-outlet>
        </div>
      </main>

      <!-- Footer -->
      <footer class="member-footer">
        <div class="container footer-content">
          <p class="text-muted">Enterprise Library Management System &copy; 2026. All rights reserved.</p>
          <div class="footer-links">
            <a routerLink="/opac">Public OPAC</a>
            <span>&bull;</span>
            <a routerLink="/member/profile">Account Help</a>
          </div>
        </div>
      </footer>

      <app-toast-container></app-toast-container>
    </div>
  `,
  styles: [`
    .member-wrapper {
      display: flex;
      flex-direction: column;
      min-height: 100vh;
      background-color: var(--color-bg-app, #f8fafc);
      color: var(--color-text-main, #0f172a);
    }
    .member-header {
      background-color: #ffffff;
      border-bottom: 1px solid #e2e8f0;
      padding: 0.75rem 0;
      position: sticky;
      top: 0;
      z-index: 100;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }
    .header-container {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 1rem;
    }
    .brand-group {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }
    .brand {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 1.25rem;
      font-weight: 700;
      color: #1e3a8a;
      text-decoration: none;
    }
    .badge-portal {
      font-size: 0.75rem;
      font-weight: 600;
      background: #eff6ff;
      color: #2563eb;
      padding: 0.2rem 0.55rem;
      border-radius: 9999px;
      border: 1px solid #bfdbfe;
    }
    .header-actions {
      display: flex;
      align-items: center;
      gap: 1.25rem;
    }
    .opac-link {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      font-size: 0.875rem;
      font-weight: 500;
      color: #475569;
      text-decoration: none;
      padding: 0.4rem 0.75rem;
      border-radius: 6px;
      background: #f1f5f9;
      transition: all 0.2s;
      &:hover { background: #e2e8f0; color: #1e293b; }
    }
    .notif-bell {
      position: relative;
      font-size: 1.2rem;
      text-decoration: none;
      padding: 0.4rem;
      cursor: pointer;
    }
    .notif-badge {
      position: absolute;
      top: -2px;
      right: -2px;
      background: #dc2626;
      color: #fff;
      font-size: 0.7rem;
      font-weight: 700;
      min-width: 1.15rem;
      height: 1.15rem;
      border-radius: 9999px;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 0 0.25rem;
    }
    .user-badge {
      display: flex;
      align-items: center;
      gap: 0.6rem;
      padding-left: 0.5rem;
      border-left: 1px solid #e2e8f0;
    }
    .user-avatar {
      width: 2.25rem;
      height: 2.25rem;
      border-radius: 9999px;
      background: #2563eb;
      color: #fff;
      font-weight: 600;
      font-size: 0.85rem;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .user-info {
      display: flex;
      flex-direction: column;
      line-height: 1.2;
    }
    .user-name {
      font-weight: 600;
      font-size: 0.875rem;
      color: #1e293b;
    }
    .user-role {
      font-size: 0.75rem;
      color: #64748b;
    }
    .btn-logout {
      background: transparent;
      border: 1px solid #cbd5e1;
      padding: 0.35rem 0.75rem;
      border-radius: 6px;
      font-size: 0.825rem;
      color: #b91c1c;
      cursor: pointer;
      font-weight: 500;
      transition: all 0.2s;
      &:hover { background: #fef2f2; border-color: #fca5a5; }
    }
    .member-subnav {
      background: #ffffff;
      border-bottom: 1px solid #e2e8f0;
      box-shadow: 0 1px 2px rgba(0,0,0,0.02);
    }
    .subnav-container {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      overflow-x: auto;
      white-space: nowrap;
      padding: 0 1rem;
      scrollbar-width: thin;

      a {
        display: flex;
        align-items: center;
        gap: 0.4rem;
        padding: 0.75rem 0.85rem;
        font-size: 0.875rem;
        font-weight: 500;
        color: #475569;
        text-decoration: none;
        border-bottom: 2px solid transparent;
        transition: all 0.15s ease-in-out;

        &:hover {
          color: #2563eb;
          background: #f8fafc;
        }

        &.active {
          color: #2563eb;
          border-bottom-color: #2563eb;
          font-weight: 600;
        }
      }
    }
    .subnav-pill {
      background: #ef4444;
      color: white;
      font-size: 0.7rem;
      font-weight: 700;
      padding: 0.1rem 0.4rem;
      border-radius: 9999px;
      margin-left: 0.25rem;
    }
    .member-content {
      flex: 1 1 auto;
      padding: 2rem 0;
    }
    .member-footer {
      background: #ffffff;
      border-top: 1px solid #e2e8f0;
      padding: 1.25rem 0;
      font-size: 0.825rem;
    }
    .footer-content {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 0.5rem;
    }
    .footer-links {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      a { color: #64748b; text-decoration: none; &:hover { color: #2563eb; } }
    }
    @media (max-width: 768px) {
      .header-container { flex-direction: column; align-items: flex-start; gap: 0.75rem; }
      .header-actions { width: 100%; justify-content: space-between; }
      .user-info { display: none; }
    }
  `]
})
export class MemberLayoutComponent implements OnInit {
  readonly authService = inject(AuthService);
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  unreadNotifCount = 0;

  ngOnInit(): void {
    this.loadUnreadCount();
  }

  loadUnreadCount(): void {
    this.memberPortalService.getUnreadNotificationCount().subscribe({
      next: (res) => {
        this.unreadNotifCount = res?.count || 0;
        this.cdr.markForCheck();
      },
      error: () => {}
    });
  }

  getUserInitials(first?: string, last?: string): string {
    const f = first ? first[0].toUpperCase() : '';
    const l = last ? last[0].toUpperCase() : '';
    return f + l || 'M';
  }

  logout(): void {
    this.authService.logout();
  }
}
