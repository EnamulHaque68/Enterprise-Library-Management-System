import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { Loan, PagedList } from '../../core/models/circulation.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-member-loans',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LoadingSpinnerComponent,
    AlertComponent,
    PaginationComponent
  ],
  template: `
    <div class="loans-page">
      <div class="page-header">
        <div>
          <h2>My Borrowed Books & Loan History</h2>
          <p class="text-muted">Track your active loans, monitor due dates, renew eligible titles, and review loan history.</p>
        </div>
        <a routerLink="/opac" class="btn-primary-link">+ Search Catalog for More</a>
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-nav">
        <button class="tab-btn" [class.active]="activeTab === 'active'" (click)="setTab('active')">
          Active Loans
          <span *ngIf="activeLoans.length > 0" class="tab-count">{{ activeLoans.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'history'" (click)="setTab('history')">
          Loan History
        </button>
      </div>

      <!-- Tab 1: Active Loans -->
      <div *ngIf="activeTab === 'active'" class="tab-pane">
        <div *ngIf="loadingActive" class="loading-wrap">
          <app-loading-spinner text="Fetching active loans..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorActive" type="danger" [dismissible]="false">{{ errorActive }}</app-alert>

        <div *ngIf="!loadingActive && activeLoans.length === 0" class="empty-state">
          <span class="empty-icon">📖</span>
          <h3>No Active Loans</h3>
          <p class="text-muted">You do not currently have any books checked out from the library.</p>
          <a routerLink="/opac" class="btn-browse">Browse Public Catalog</a>
        </div>

        <div *ngIf="!loadingActive && activeLoans.length > 0" class="loans-list">
          <div *ngFor="let loan of activeLoans" class="loan-card" [class.overdue]="loan.isOverdue">
            <div class="loan-main">
              <div class="loan-header">
                <h3 class="book-title">{{ loan.bookTitle }}</h3>
                <span class="status-badge" [class.overdue]="loan.isOverdue" [class.active]="!loan.isOverdue">
                  {{ loan.isOverdue ? 'Overdue' : 'On Loan' }}
                </span>
              </div>

              <div class="loan-details-grid">
                <div>
                  <span class="detail-label">Copy Barcode:</span>
                  <span class="detail-val"><code>{{ loan.copyBarcode }}</code></span>
                </div>
                <div>
                  <span class="detail-label">Library Branch:</span>
                  <span class="detail-val">{{ loan.branchName }}</span>
                </div>
                <div>
                  <span class="detail-label">Issue Date:</span>
                  <span class="detail-val">{{ loan.issueDateUtc | date:'mediumDate' }}</span>
                </div>
                <div>
                  <span class="detail-label">Due Date:</span>
                  <span class="detail-val font-semibold" [class.text-danger]="loan.isOverdue">
                    {{ loan.dueDateUtc | date:'mediumDate' }}
                  </span>
                </div>
              </div>

              <div class="loan-timeline-info">
                <span *ngIf="loan.isOverdue" class="badge-alert">
                  ⚠️ Overdue by {{ loan.overdueDays }} day(s). Daily fine applies.
                </span>
                <span *ngIf="!loan.isOverdue" class="badge-due-soon">
                  🕒 Due in {{ getDaysRemaining(loan.dueDateUtc) }} days
                </span>
                <span class="badge-renewals-info">
                  Renewals: {{ loan.renewalCount }} of {{ loan.maxRenewalsAllowed }} used
                </span>
              </div>
            </div>

            <div class="loan-actions">
              <button
                class="btn-renew"
                [disabled]="renewingLoanId === loan.id || loan.renewalCount >= loan.maxRenewalsAllowed"
                (click)="renewLoan(loan)">
                {{ renewingLoanId === loan.id ? 'Processing...' : 'Renew Book' }}
              </button>
              <div *ngIf="loan.renewalCount >= loan.maxRenewalsAllowed" class="renew-hint text-muted">
                Max renewals reached. Must be returned to desk.
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Tab 2: Loan History -->
      <div *ngIf="activeTab === 'history'" class="tab-pane">
        <div *ngIf="loadingHistory" class="loading-wrap">
          <app-loading-spinner text="Loading historical loans..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorHistory" type="danger" [dismissible]="false">{{ errorHistory }}</app-alert>

        <div *ngIf="!loadingHistory && historyPaged?.items?.length === 0" class="empty-state">
          <span class="empty-icon">📂</span>
          <h3>No Loan History</h3>
          <p class="text-muted">You have not completed any library loans yet.</p>
        </div>

        <div *ngIf="!loadingHistory && historyPaged && historyPaged.items.length > 0" class="history-content">
          <div class="table-wrap">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Title / Barcode</th>
                  <th>Branch</th>
                  <th>Issue Date</th>
                  <th>Due Date</th>
                  <th>Return Date</th>
                  <th>Status</th>
                  <th>Renewals</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let h of historyPaged.items">
                  <td>
                    <div class="font-semibold">{{ h.bookTitle }}</div>
                    <code class="text-xs text-muted">{{ h.copyBarcode }}</code>
                  </td>
                  <td>{{ h.branchName }}</td>
                  <td>{{ h.issueDateUtc | date:'shortDate' }}</td>
                  <td>{{ h.dueDateUtc | date:'shortDate' }}</td>
                  <td>
                    <span *ngIf="h.returnDateUtc">{{ h.returnDateUtc | date:'shortDate' }}</span>
                    <span *ngIf="!h.returnDateUtc" class="text-muted">&mdash;</span>
                  </td>
                  <td>
                    <span class="status-badge" [class.returned]="h.status === 'Returned'" [class.overdue]="h.status === 'Overdue'">
                      {{ h.status }}
                    </span>
                  </td>
                  <td>{{ h.renewalCount }} / {{ h.maxRenewalsAllowed }}</td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <app-pagination
            *ngIf="historyPaged.totalPages > 1"
            [pageNumber]="historyPaged.pageNumber"
            [pageSize]="historyPaged.pageSize"
            [totalCount]="historyPaged.totalCount"
            [totalPages]="historyPaged.totalPages"
            (pageChange)="onHistoryPageChange($event)">
          </app-pagination>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .loans-page { display: flex; flex-direction: column; gap: 1.5rem; }
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
      h2 { margin: 0 0 0.35rem 0; font-size: 1.5rem; color: #0f172a; }
    }
    .btn-primary-link {
      background: #2563eb;
      color: #fff;
      padding: 0.55rem 1.15rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 600;
      text-decoration: none;
      &:hover { background: #1d4ed8; }
    }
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
      background: #eff6ff;
      color: #2563eb;
      font-size: 0.75rem;
      padding: 0.1rem 0.5rem;
      border-radius: 9999px;
      font-weight: 700;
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
      p { margin-bottom: 1.25rem; font-size: 0.9rem; }
    }
    .btn-browse {
      display: inline-block;
      padding: 0.5rem 1.25rem;
      background: #2563eb;
      color: #fff;
      font-size: 0.875rem;
      font-weight: 600;
      border-radius: 6px;
      text-decoration: none;
      &:hover { background: #1d4ed8; }
    }
    .loans-list {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }
    .loan-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem 1.5rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 1.5rem;
      box-shadow: 0 1px 2px rgba(0,0,0,0.02);
      &.overdue { border-left: 5px solid #ef4444; }
    }
    @media (max-width: 768px) {
      .loan-card { flex-direction: column; align-items: flex-start; }
      .loan-actions { width: 100%; }
      .btn-renew { width: 100%; }
    }
    .loan-main { flex: 1 1 auto; }
    .loan-header {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      margin-bottom: 0.65rem;
    }
    .book-title {
      font-size: 1.15rem;
      font-weight: 700;
      color: #0f172a;
      margin: 0;
    }
    .status-badge {
      font-size: 0.75rem;
      font-weight: 600;
      padding: 0.15rem 0.5rem;
      border-radius: 9999px;
      background: #f1f5f9;
      color: #475569;
      &.active { background: #dbeafe; color: #1d4ed8; }
      &.overdue { background: #fee2e2; color: #b91c1c; }
      &.returned { background: #dcfce7; color: #15803d; }
    }
    .loan-details-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
      gap: 0.5rem 1.5rem;
      font-size: 0.85rem;
      margin-bottom: 0.75rem;
      .detail-label { color: #64748b; margin-right: 0.4rem; }
      .detail-val { color: #1e293b; }
    }
    .loan-timeline-info {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      flex-wrap: wrap;
    }
    .badge-alert {
      background: #fee2e2;
      color: #dc2626;
      font-size: 0.775rem;
      font-weight: 600;
      padding: 0.2rem 0.55rem;
      border-radius: 4px;
    }
    .badge-due-soon {
      background: #eff6ff;
      color: #2563eb;
      font-size: 0.775rem;
      font-weight: 600;
      padding: 0.2rem 0.55rem;
      border-radius: 4px;
    }
    .badge-renewals-info {
      font-size: 0.775rem;
      color: #64748b;
    }
    .loan-actions {
      display: flex;
      flex-direction: column;
      align-items: flex-end;
      gap: 0.35rem;
    }
    .btn-renew {
      background: #2563eb;
      color: #fff;
      border: none;
      padding: 0.55rem 1.25rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 600;
      cursor: pointer;
      white-space: nowrap;
      transition: background 0.2s;
      &:hover:not(:disabled) { background: #1d4ed8; }
      &:disabled { background: #cbd5e1; cursor: not-allowed; }
    }
    .renew-hint { font-size: 0.725rem; }
    .history-content {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 1.25rem;
    }
    .table-wrap { overflow-x: auto; }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
      th, td { padding: 0.75rem 1rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
      th { background: #f8fafc; font-weight: 600; color: #475569; }
    }
  `]
})
export class MemberLoansComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly toast = inject(ToastService);
  private readonly cdr = inject(ChangeDetectorRef);

  activeTab: 'active' | 'history' = 'active';

  // Active Loans state
  loadingActive = true;
  errorActive: string | null = null;
  activeLoans: Loan[] = [];
  renewingLoanId: string | null = null;

  // History state
  loadingHistory = false;
  errorHistory: string | null = null;
  historyPaged: PagedList<Loan> | null = null;
  currentHistoryPage = 1;

  ngOnInit(): void {
    this.loadActiveLoans();
  }

  setTab(tab: 'active' | 'history'): void {
    this.activeTab = tab;
    if (tab === 'history' && !this.historyPaged) {
      this.loadHistory(1);
    }
  }

  loadActiveLoans(): void {
    this.loadingActive = true;
    this.errorActive = null;
    this.memberPortalService.getActiveLoans().subscribe({
      next: (loans) => {
        this.activeLoans = loans || [];
        this.loadingActive = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorActive = err.error?.detail || err.error?.message || 'Failed to fetch active loans.';
        this.loadingActive = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadHistory(page: number): void {
    this.loadingHistory = true;
    this.errorHistory = null;
    this.memberPortalService.getLoanHistory(page, 10).subscribe({
      next: (paged) => {
        this.historyPaged = paged;
        this.currentHistoryPage = page;
        this.loadingHistory = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorHistory = err.error?.detail || err.error?.message || 'Failed to fetch loan history.';
        this.loadingHistory = false;
        this.cdr.markForCheck();
      }
    });
  }

  onHistoryPageChange(page: number): void {
    this.loadHistory(page);
  }

  getDaysRemaining(dueDate: string): number {
    const due = new Date(dueDate).getTime();
    const now = new Date().getTime();
    const diff = Math.ceil((due - now) / (1000 * 60 * 60 * 24));
    return diff > 0 ? diff : 0;
  }

  renewLoan(loan: Loan): void {
    this.renewingLoanId = loan.id;
    this.memberPortalService.renewLoan(loan.id).subscribe({
      next: () => {
        this.toast.success(`"${loan.bookTitle}" has been renewed successfully.`, 'Loan Renewed');
        this.renewingLoanId = null;
        this.cdr.markForCheck();
        this.loadActiveLoans();
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Renewal rejected by circulation rules.';
        this.toast.error(msg, 'Cannot Renew');
        this.renewingLoanId = null;
        this.cdr.markForCheck();
      }
    });
  }
}
