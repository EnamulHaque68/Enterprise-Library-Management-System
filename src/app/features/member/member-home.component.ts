import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { MemberDashboardDto } from '../../core/models/member-portal.models';
import { Loan } from '../../core/models/circulation.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { LmsCurrencyPipe } from '../../shared/pipes/lms-currency.pipe';

@Component({
  selector: 'app-member-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LoadingSpinnerComponent,
    AlertComponent,
    LmsCurrencyPipe
  ],
  template: `
    <div class="dashboard-page">
      <!-- Loading State -->
      <div *ngIf="loading" class="loading-wrap">
        <app-loading-spinner text="Loading your dashboard..."></app-loading-spinner>
      </div>

      <!-- Error State -->
      <app-alert *ngIf="error" type="danger" [dismissible]="false" class="mb-4">
        {{ error }}
      </app-alert>

      <div *ngIf="!loading && !dashboard" class="p-8 text-center bg-white rounded-lg border border-slate-200 my-4 shadow-sm">
        <p class="text-slate-600 mb-4">{{ error || 'Unable to load your member dashboard records at this time.' }}</p>
        <button (click)="loadDashboard()" class="btn btn-primary" type="button">🔄 Retry Loading Dashboard</button>
      </div>

      <div *ngIf="!loading && dashboard as d" class="dashboard-content">
        <!-- Welcome Hero -->
        <div class="welcome-banner">
          <div class="welcome-text">
            <h2>Welcome back, {{ d.fullName }}!</h2>
            <p class="text-muted">
              Membership # <strong>{{ d.membershipNumber }}</strong> &bull;
              Plan: <strong>{{ d.membershipTypeName }}</strong> &bull;
              Home Branch: <strong>{{ d.branchName || 'Main Campus' }}</strong>
            </p>
          </div>
          <div class="membership-pill" [class.expired]="d.isMembershipExpired" [class.warning]="d.daysUntilExpiry <= 14 && !d.isMembershipExpired">
            <span class="status-dot"></span>
            <span>{{ d.membershipStatus }}</span>
            <span class="expiry-sub" *ngIf="!d.isMembershipExpired">({{ d.daysUntilExpiry }} days left)</span>
            <span class="expiry-sub" *ngIf="d.isMembershipExpired">(Expired)</span>
          </div>
        </div>

        <!-- Priority Alerts -->
        <app-alert *ngIf="d.overdueLoansCount > 0" type="danger" [dismissible]="false" class="alert-box">
          ⚠️ You have <strong>{{ d.overdueLoansCount }} overdue item(s)</strong>. Please return or renew them immediately to avoid additional daily fines.
        </app-alert>

        <app-alert *ngIf="d.readyForPickupReservationsCount > 0" type="success" [dismissible]="false" class="alert-box">
          🎉 Good news! <strong>{{ d.readyForPickupReservationsCount }} reserved item(s)</strong> are ready for pickup at your library branch.
        </app-alert>

        <app-alert *ngIf="d.outstandingFineBalance > 0" type="warning" [dismissible]="false" class="alert-box">
          💳 Outstanding balance: <strong>{{ d.outstandingFineBalance | lmsCurrency }}</strong>. Please settle your account with the circulation desk or online.
        </app-alert>

        <!-- Metric KPI Cards -->
        <div class="kpi-grid">
          <div class="kpi-card" routerLink="/member/loans">
            <div class="kpi-header">
              <span class="kpi-title">Active Loans</span>
              <span class="kpi-icon">📖</span>
            </div>
            <div class="kpi-value">{{ d.activeLoansCount }}</div>
            <div class="kpi-footer">
              <span *ngIf="d.overdueLoansCount > 0" class="text-danger font-semibold">{{ d.overdueLoansCount }} overdue</span>
              <span *ngIf="d.overdueLoansCount === 0" class="text-success">All on schedule</span>
            </div>
          </div>

          <div class="kpi-card" routerLink="/member/reservations">
            <div class="kpi-header">
              <span class="kpi-title">Holds & Requests</span>
              <span class="kpi-icon">📌</span>
            </div>
            <div class="kpi-value">{{ d.activeReservationsCount }}</div>
            <div class="kpi-footer">
              <span *ngIf="d.readyForPickupReservationsCount > 0" class="text-success font-semibold">{{ d.readyForPickupReservationsCount }} ready for pickup</span>
              <span *ngIf="d.readyForPickupReservationsCount === 0" class="text-muted">In queue</span>
            </div>
          </div>

          <div class="kpi-card" routerLink="/member/finance">
            <div class="kpi-header">
              <span class="kpi-title">Fines & Balance</span>
              <span class="kpi-icon">💳</span>
            </div>
            <div class="kpi-value" [class.text-danger]="d.outstandingFineBalance > 0">{{ d.outstandingFineBalance | lmsCurrency }}</div>
            <div class="kpi-footer">
              <span *ngIf="d.outstandingFineBalance === 0" class="text-success">Account clean</span>
              <span *ngIf="d.outstandingFineBalance > 0" class="text-danger font-semibold">Action required</span>
            </div>
          </div>

          <div class="kpi-card" routerLink="/member/notifications">
            <div class="kpi-header">
              <span class="kpi-title">Notifications</span>
              <span class="kpi-icon">🔔</span>
            </div>
            <div class="kpi-value">{{ d.unreadNotificationsCount }}</div>
            <div class="kpi-footer">
              <span *ngIf="d.unreadNotificationsCount > 0" class="text-primary font-semibold">Unread messages</span>
              <span *ngIf="d.unreadNotificationsCount === 0" class="text-muted">All caught up</span>
            </div>
          </div>
        </div>

        <!-- Dashboard Two-Column Sections -->
        <div class="sections-grid">
          <!-- Active Loans Section -->
          <div class="section-column">
            <div class="section-card">
              <div class="section-card-header">
                <div>
                  <h3 class="section-title">Currently Borrowed Books</h3>
                  <p class="section-subtitle">Books in your possession requiring return or renewal</p>
                </div>
                <a routerLink="/member/loans" class="section-link">View All Loans &rarr;</a>
              </div>

              <div *ngIf="d.recentLoans.length === 0" class="empty-list">
                <span class="empty-icon">📚</span>
                <p>You have no active loans right now.</p>
                <a routerLink="/opac" class="btn-browse">Search Catalog</a>
              </div>

              <div *ngIf="d.recentLoans.length > 0" class="items-list">
                <div *ngFor="let loan of d.recentLoans" class="loan-item" [class.overdue-border]="loan.isOverdue">
                  <div class="loan-info">
                    <h4 class="book-title">{{ loan.bookTitle }}</h4>
                    <p class="loan-meta">
                      Barcode: <code>{{ loan.copyBarcode }}</code> &bull;
                      Due: <strong>{{ loan.dueDateUtc | date:'mediumDate' }}</strong>
                    </p>
                    <div class="loan-badge-row">
                      <span *ngIf="loan.isOverdue" class="badge-overdue">Overdue by {{ loan.overdueDays }} day(s)</span>
                      <span *ngIf="!loan.isOverdue" class="badge-active">Due in {{ getRemainingDays(loan.dueDateUtc) }} days</span>
                      <span class="badge-renewal">Renewed: {{ loan.renewalCount }}/{{ loan.maxRenewalsAllowed }}</span>
                    </div>
                  </div>
                  <div class="loan-actions">
                    <button
                      class="btn-renew"
                      [disabled]="renewingLoanId === loan.id || loan.renewalCount >= loan.maxRenewalsAllowed"
                      (click)="onRenewLoan(loan)">
                      {{ renewingLoanId === loan.id ? 'Renewing...' : 'Renew' }}
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Active Holds Section -->
          <div class="section-column">
            <div class="section-card">
              <div class="section-card-header">
                <div>
                  <h3 class="section-title">Active Reservations</h3>
                  <p class="section-subtitle">Items waiting in queue or ready for collection</p>
                </div>
                <a routerLink="/member/reservations" class="section-link">View All Holds &rarr;</a>
              </div>

              <div *ngIf="d.activeReservations.length === 0" class="empty-list">
                <span class="empty-icon">📌</span>
                <p>No active reservations at the moment.</p>
                <a routerLink="/opac" class="btn-browse">Explore Catalog</a>
              </div>

              <div *ngIf="d.activeReservations.length > 0" class="items-list">
                <div *ngFor="let res of d.activeReservations" class="res-item" [class.ready-border]="res.status === 'ReadyForPickup'">
                  <div class="res-info">
                    <h4 class="book-title">{{ res.bookTitle }}</h4>
                    <p class="res-meta">
                      Pickup at: <strong>{{ res.branchName }}</strong> &bull;
                      Placed: {{ res.reservedDateUtc | date:'mediumDate' }}
                    </p>
                    <div class="res-badge-row">
                      <span *ngIf="res.status === 'ReadyForPickup'" class="badge-ready">Ready for Pickup</span>
                      <span *ngIf="res.status === 'Allocated'" class="badge-allocated">Allocated</span>
                      <span *ngIf="res.status === 'Queued'" class="badge-queued">Queue #{{ res.queuePosition }}</span>
                      <span *ngIf="res.pickupDeadlineUtc" class="badge-deadline">Collect by: {{ res.pickupDeadlineUtc | date:'shortDate' }}</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Quick Access Shortcuts -->
        <div class="shortcuts-row">
          <a routerLink="/opac" class="shortcut-tile">
            <span class="icon">🔍</span>
            <div class="shortcut-text">
              <strong>Browse Public Catalog</strong>
              <span>Search books, check real-time availability, authors & categories</span>
            </div>
          </a>
          <a routerLink="/member/profile" class="shortcut-tile">
            <span class="icon">🪪</span>
            <div class="shortcut-text">
              <strong>Digital Library Card</strong>
              <span>View your barcode, membership dates, and update contact info</span>
            </div>
          </a>
          <a routerLink="/member/finance" class="shortcut-tile">
            <span class="icon">🧾</span>
            <div class="shortcut-text">
              <strong>Payment Receipts</strong>
              <span>Review transaction history and view official receipts</span>
            </div>
          </a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-page {
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }
    .loading-wrap {
      display: flex;
      justify-content: center;
      padding: 3rem 0;
    }
    .welcome-banner {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
      background: #ffffff;
      padding: 1.5rem;
      border-radius: 10px;
      border: 1px solid #e2e8f0;
      box-shadow: 0 1px 3px rgba(0,0,0,0.03);
    }
    .welcome-text h2 {
      margin: 0 0 0.35rem 0;
      font-size: 1.5rem;
      color: #0f172a;
    }
    .membership-pill {
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.4rem 0.85rem;
      background: #dcfce7;
      color: #15803d;
      border: 1px solid #86efac;
      border-radius: 9999px;
      font-size: 0.875rem;
      font-weight: 600;
    }
    .membership-pill.warning {
      background: #fef3c7;
      color: #b45309;
      border-color: #fde68a;
    }
    .membership-pill.expired {
      background: #fee2e2;
      color: #b91c1c;
      border-color: #fca5a5;
    }
    .status-dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: currentColor;
    }
    .expiry-sub {
      font-size: 0.775rem;
      opacity: 0.85;
    }
    .alert-box {
      margin-bottom: 0.5rem;
    }
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
      gap: 1.25rem;
    }
    .kpi-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem;
      cursor: pointer;
      transition: all 0.2s ease;
      box-shadow: 0 1px 3px rgba(0,0,0,0.03);
      &:hover {
        transform: translateY(-2px);
        box-shadow: 0 6px 12px rgba(0,0,0,0.07);
        border-color: #93c5fd;
      }
    }
    .kpi-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 0.5rem;
    }
    .kpi-title {
      font-size: 0.875rem;
      font-weight: 600;
      color: #64748b;
    }
    .kpi-icon {
      font-size: 1.25rem;
    }
    .kpi-value {
      font-size: 2rem;
      font-weight: 700;
      color: #1e293b;
      line-height: 1.1;
      margin-bottom: 0.4rem;
    }
    .kpi-footer {
      font-size: 0.775rem;
    }
    .sections-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1.5rem;
    }
    @media (max-width: 900px) {
      .sections-grid { grid-template-columns: 1fr; }
    }
    .section-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      height: 100%;
    }
    .section-card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
      padding-bottom: 0.75rem;
      border-bottom: 1px solid #f1f5f9;
    }
    .section-title {
      font-size: 1.1rem;
      font-weight: 700;
      color: #1e293b;
      margin: 0;
    }
    .section-subtitle {
      font-size: 0.8rem;
      color: #64748b;
      margin: 0.2rem 0 0 0;
    }
    .section-link {
      font-size: 0.825rem;
      color: #2563eb;
      text-decoration: none;
      font-weight: 600;
      &:hover { text-decoration: underline; }
    }
    .empty-list {
      text-align: center;
      padding: 2.5rem 1rem;
      color: #64748b;
      p { margin: 0.5rem 0 1rem 0; font-size: 0.9rem; }
    }
    .empty-icon { font-size: 2.25rem; }
    .btn-browse {
      display: inline-block;
      padding: 0.45rem 1rem;
      background: #eff6ff;
      color: #2563eb;
      font-size: 0.825rem;
      font-weight: 600;
      border-radius: 6px;
      text-decoration: none;
      &:hover { background: #dbeafe; }
    }
    .items-list {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }
    .loan-item, .res-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.85rem;
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
    }
    .overdue-border { border-left: 4px solid #ef4444; }
    .ready-border { border-left: 4px solid #10b981; }
    .book-title {
      font-size: 0.95rem;
      font-weight: 600;
      color: #0f172a;
      margin: 0 0 0.25rem 0;
    }
    .loan-meta, .res-meta {
      font-size: 0.8rem;
      color: #475569;
      margin: 0 0 0.4rem 0;
    }
    .loan-badge-row, .res-badge-row {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      flex-wrap: wrap;
    }
    .badge-overdue {
      background: #fee2e2;
      color: #dc2626;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .badge-active {
      background: #dbeafe;
      color: #1d4ed8;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .badge-renewal {
      background: #f1f5f9;
      color: #475569;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
    }
    .badge-ready {
      background: #d1fae5;
      color: #059669;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .badge-allocated {
      background: #e0e7ff;
      color: #4338ca;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .badge-queued {
      background: #fef3c7;
      color: #d97706;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-weight: 600;
    }
    .badge-deadline {
      background: #f3e8ff;
      color: #7e22ce;
      font-size: 0.725rem;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
    }
    .btn-renew {
      background: #2563eb;
      color: white;
      border: none;
      padding: 0.4rem 0.75rem;
      border-radius: 6px;
      font-size: 0.8rem;
      font-weight: 600;
      cursor: pointer;
      &:hover:not(:disabled) { background: #1d4ed8; }
      &:disabled { background: #cbd5e1; cursor: not-allowed; }
    }
    .shortcuts-row {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
      gap: 1rem;
    }
    .shortcut-tile {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 1rem 1.25rem;
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      text-decoration: none;
      color: #1e293b;
      transition: all 0.2s;
      box-shadow: 0 1px 2px rgba(0,0,0,0.02);
      &:hover {
        border-color: #3b82f6;
        background: #f8fafc;
        transform: translateY(-1px);
      }
      .icon { font-size: 1.75rem; }
      .shortcut-text {
        display: flex;
        flex-direction: column;
        gap: 0.15rem;
        strong { font-size: 0.95rem; color: #1e293b; }
        span { font-size: 0.8rem; color: #64748b; }
      }
    }
  `]
})
export class MemberHomeComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly toast = inject(ToastService);
  private readonly cdr = inject(ChangeDetectorRef);

  loading = true;
  error: string | null = null;
  dashboard: MemberDashboardDto | null = null;
  renewingLoanId: string | null = null;

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.error = null;
    this.memberPortalService.getDashboard().subscribe({
      next: (data) => {
        this.dashboard = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.error?.message || 'Unable to load member dashboard. Please try again.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  getRemainingDays(dueDate: string): number {
    const due = new Date(dueDate).getTime();
    const now = new Date().getTime();
    const diff = Math.ceil((due - now) / (1000 * 60 * 60 * 24));
    return diff > 0 ? diff : 0;
  }

  onRenewLoan(loan: Loan): void {
    this.renewingLoanId = loan.id;
    this.memberPortalService.renewLoan(loan.id).subscribe({
      next: () => {
        this.toast.success(`Successfully renewed "${loan.bookTitle}".`, 'Loan Renewed');
        this.renewingLoanId = null;
        this.cdr.markForCheck();
        this.loadDashboard();
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Renewal failed. Circulation policy limit reached.';
        this.toast.error(msg, 'Renewal Error');
        this.renewingLoanId = null;
        this.cdr.markForCheck();
      }
    });
  }
}
