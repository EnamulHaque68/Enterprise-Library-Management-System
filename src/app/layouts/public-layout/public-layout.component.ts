import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container.component';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-public-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, ToastContainerComponent],
  template: `
    <div class="public-wrapper">
      <header class="public-header">
        <div class="container header-container">
          <a routerLink="/opac" class="brand">
            <span class="brand-icon">🏛️</span>
            <div class="brand-text">
              <span class="brand-name">Public Library OPAC</span>
              <span class="brand-sub">Discovery Portal</span>
            </div>
          </a>

          <nav class="public-nav">
            <a routerLink="/opac" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">Home</a>
            <a routerLink="/opac/search" routerLinkActive="active">Search Catalog</a>

            @if (authService.isAuthenticated()) {
              <a [routerLink]="authService.getDefaultRouteForUser()" class="btn-portal">
                <span>Dashboard</span>
              </a>
              <button type="button" class="btn-logout" (click)="authService.logout()">
                Sign Out
              </button>
            } @else {
              <a routerLink="/auth/login" class="btn-login">Sign In</a>
            }
          </nav>
        </div>
      </header>

      <main class="public-content">
        <div class="container">
          <router-outlet></router-outlet>
        </div>
      </main>

      <footer class="public-footer">
        <div class="container footer-container">
          <div class="footer-col">
            <h4>🏛️ Enterprise OPAC</h4>
            <p>Providing seamless, tenant-aware public discovery and real-time physical collection availability.</p>
          </div>
          <div class="footer-col">
            <h4>Catalog Links</h4>
            <div class="footer-links">
              <a routerLink="/opac">Home Discovery</a>
              <a routerLink="/opac/search">Advanced Search</a>
              <a routerLink="/auth/login">Member Card Login</a>
            </div>
          </div>
          <div class="footer-col">
            <h4>Staff Portal</h4>
            <div class="footer-links">
              <a routerLink="/platform-admin">Platform Administration</a>
              <a routerLink="/auth/login">Librarian Access</a>
            </div>
          </div>
        </div>
        <div class="footer-bottom">
          <p>© 2026 Enterprise Library Management System. All rights reserved.</p>
        </div>
      </footer>

      <app-toast-container></app-toast-container>
    </div>
  `,
  styles: [`
    .public-wrapper {
      display: flex;
      flex-direction: column;
      min-height: 100vh;
      background-color: var(--color-bg-app, #f8fafc);
    }
    .public-header {
      background-color: var(--color-bg-surface, #ffffff);
      border-bottom: 1px solid var(--color-border, #e2e8f0);
      padding: var(--space-4) 0;
      position: sticky;
      top: 0;
      z-index: 50;
      box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.05);
    }
    .header-container {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .brand {
      display: flex;
      align-items: center;
      gap: var(--space-3);
      text-decoration: none;
    }
    .brand-icon {
      font-size: 1.8rem;
    }
    .brand-text {
      display: flex;
      flex-direction: column;
    }
    .brand-name {
      font-size: var(--font-size-md, 1rem);
      font-weight: 800;
      color: var(--color-primary, #2563eb);
      line-height: 1.2;
    }
    .brand-sub {
      font-size: 10px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: #64748b;
    }
    .public-nav {
      display: flex;
      align-items: center;
      gap: var(--space-5);
      font-size: var(--font-size-sm);

      a {
        color: var(--color-text-main, #334155);
        font-weight: 500;
        text-decoration: none;
        transition: color 0.2s;
        &:hover { color: var(--color-primary, #2563eb); }
        &.active {
          color: var(--color-primary, #2563eb);
          font-weight: 700;
        }
      }
    }
    .btn-login, .btn-portal {
      background-color: var(--color-primary, #2563eb);
      color: #ffffff !important;
      padding: var(--space-2) var(--space-4);
      border-radius: var(--radius-md);
      font-weight: 600;
      text-decoration: none;
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
      &:hover { background-color: var(--color-primary-hover, #1d4ed8); }
    }
    .btn-logout {
      background: none;
      border: 1px solid var(--color-border, #cbd5e1);
      color: #64748b;
      padding: var(--space-2) var(--space-3);
      border-radius: var(--radius-md);
      font-weight: 500;
      font-size: var(--font-size-sm);
      cursor: pointer;
      transition: all 0.2s;
      &:hover {
        background-color: #f1f5f9;
        color: #ef4444;
        border-color: #fca5a5;
      }
    }
    .public-content {
      flex: 1 1 auto;
      padding: var(--space-8) 0;
    }
    .public-footer {
      background-color: #0f172a;
      color: #cbd5e1;
      padding: var(--space-10) 0 var(--space-4);
      margin-top: auto;
    }
    .footer-container {
      display: grid;
      grid-template-columns: 2fr 1fr 1fr;
      gap: var(--space-8);
      margin-bottom: var(--space-8);
    }
    @media (max-width: 768px) {
      .footer-container {
        grid-template-columns: 1fr;
      }
    }
    .footer-col h4 {
      color: #ffffff;
      font-size: var(--font-size-sm);
      font-weight: 700;
      margin-bottom: var(--space-3);
    }
    .footer-col p {
      font-size: var(--font-size-xs);
      line-height: 1.6;
      color: #94a3b8;
    }
    .footer-links {
      display: flex;
      flex-direction: column;
      gap: var(--space-2);
      font-size: var(--font-size-xs);
      a {
        color: #94a3b8;
        text-decoration: none;
        &:hover { color: #ffffff; }
      }
    }
    .footer-bottom {
      border-top: 1px solid #1e293b;
      padding-top: var(--space-4);
      text-align: center;
      font-size: 11px;
      color: #64748b;
    }
  `]
})
export class PublicLayoutComponent {
  readonly authService = inject(AuthService);
}
