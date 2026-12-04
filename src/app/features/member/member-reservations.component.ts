import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { ToastService } from '../../core/services/toast.service';
import { Reservation } from '../../core/models/reservation.models';
import { PagedList } from '../../core/models/circulation.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-member-reservations',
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
    <div class="reservations-page">
      <div class="page-header">
        <div>
          <h2>My Holds & Reservations</h2>
          <p class="text-muted">Manage your book reservations, track waitlist queue positions, and view pickup notices.</p>
        </div>
        <a routerLink="/opac" class="btn-primary-link">+ Reserve a Book in Catalog</a>
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-nav">
        <button class="tab-btn" [class.active]="activeTab === 'active'" (click)="setTab('active')">
          Active Holds
          <span *ngIf="activeReservations.length > 0" class="tab-count">{{ activeReservations.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'history'" (click)="setTab('history')">
          Hold History
        </button>
      </div>

      <!-- Tab 1: Active Holds -->
      <div *ngIf="activeTab === 'active'" class="tab-pane">
        <div *ngIf="loadingActive" class="loading-wrap">
          <app-loading-spinner text="Checking current hold status..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorActive" type="danger" [dismissible]="false">{{ errorActive }}</app-alert>

        <div *ngIf="!loadingActive && activeReservations.length === 0" class="empty-state">
          <span class="empty-icon">📌</span>
          <h3>No Active Reservations</h3>
          <p class="text-muted">You do not have any pending holds or queued items at this time.</p>
          <a routerLink="/opac" class="btn-browse">Search Catalog & Place Hold</a>
        </div>

        <div *ngIf="!loadingActive && activeReservations.length > 0" class="holds-list">
          <div *ngFor="let res of activeReservations" class="hold-card" [class.ready]="res.status === 'ReadyForPickup'">
            <div class="hold-main">
              <div class="hold-header">
                <h3 class="book-title">{{ res.bookTitle }}</h3>
                <span class="status-badge"
                  [class.ready]="res.status === 'ReadyForPickup'"
                  [class.allocated]="res.status === 'Allocated'"
                  [class.queued]="res.status === 'Queued'">
                  {{ formatStatus(res.status) }}
                </span>
              </div>

              <div class="hold-details-grid">
                <div>
                  <span class="detail-label">Pickup Branch:</span>
                  <span class="detail-val font-semibold">{{ res.branchName }}</span>
                </div>
                <div>
                  <span class="detail-label">Reserved Date:</span>
                  <span class="detail-val">{{ res.reservedDateUtc | date:'mediumDate' }}</span>
                </div>
                <div>
                  <span class="detail-label">Queue Position:</span>
                  <span class="detail-val queue-number">#{{ res.queuePosition }}</span>
                </div>
                <div *ngIf="res.pickupDeadlineUtc">
                  <span class="detail-label">Collect By:</span>
                  <span class="detail-val text-danger font-semibold">{{ res.pickupDeadlineUtc | date:'mediumDate' }}</span>
                </div>
              </div>

              <!-- Pickup Ready Highlight Banner -->
              <div *ngIf="res.status === 'ReadyForPickup'" class="ready-banner">
                <span class="bell-icon">🔔</span>
                <div>
                  <strong>Ready for Collection!</strong>
                  <div>A copy has been set aside at <strong>{{ res.branchName }}</strong>. Please bring your library card.</div>
                </div>
              </div>
            </div>

            <div class="hold-actions">
              <button
                class="btn-cancel"
                [disabled]="cancellingId === res.id || res.status === 'ReadyForPickup'"
                (click)="openCancelModal(res)">
                Cancel Hold
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Tab 2: Hold History -->
      <div *ngIf="activeTab === 'history'" class="tab-pane">
        <div *ngIf="loadingHistory" class="loading-wrap">
          <app-loading-spinner text="Loading hold history..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorHistory" type="danger" [dismissible]="false">{{ errorHistory }}</app-alert>

        <div *ngIf="!loadingHistory && historyPaged?.items?.length === 0" class="empty-state">
          <span class="empty-icon">📂</span>
          <h3>No Past Reservations</h3>
          <p class="text-muted">You have no historical reservation records.</p>
        </div>

        <div *ngIf="!loadingHistory && historyPaged && historyPaged.items.length > 0" class="history-content">
          <div class="table-wrap">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Book Title</th>
                  <th>Pickup Branch</th>
                  <th>Reserved Date</th>
                  <th>Status</th>
                  <th>Fulfilled / Closed</th>
                  <th>Notes / Reason</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let h of historyPaged.items">
                  <td><strong>{{ h.bookTitle }}</strong></td>
                  <td>{{ h.branchName }}</td>
                  <td>{{ h.reservedDateUtc | date:'shortDate' }}</td>
                  <td>
                    <span class="status-badge"
                      [class.fulfilled]="h.status === 'Fulfilled'"
                      [class.cancelled]="h.status === 'Cancelled'"
                      [class.expired]="h.status === 'Expired'">
                      {{ h.status }}
                    </span>
                  </td>
                  <td>
                    <span *ngIf="h.fulfilledAtUtc">{{ h.fulfilledAtUtc | date:'shortDate' }}</span>
                    <span *ngIf="h.cancelledAtUtc">{{ h.cancelledAtUtc | date:'shortDate' }}</span>
                    <span *ngIf="!h.fulfilledAtUtc && !h.cancelledAtUtc">&mdash;</span>
                  </td>
                  <td class="text-xs text-muted">{{ h.cancellationReason || h.notes || '&mdash;' }}</td>
                </tr>
              </tbody>
            </table>
          </div>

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

      <!-- Modal: Confirm Cancellation -->
      <div *ngIf="selectedCancelRes" class="modal-overlay">
        <div class="modal-dialog">
          <div class="modal-header">
            <h3>Cancel Book Reservation</h3>
            <button class="btn-close" (click)="closeCancelModal()">&times;</button>
          </div>
          <div class="modal-body">
            <p>Are you sure you want to cancel your reservation for <strong>"{{ selectedCancelRes.bookTitle }}"</strong>?</p>
            <p class="text-muted text-xs">Your place in queue (#{{ selectedCancelRes.queuePosition }}) will be forfeited.</p>

            <div class="form-group mt-3">
              <label for="cancelReason">Reason for cancellation (optional):</label>
              <input
                id="cancelReason"
                type="text"
                [(ngModel)]="cancelReason"
                placeholder="e.g., No longer required, purchased copy, etc."
                class="form-control"
              />
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn-secondary" (click)="closeCancelModal()">Keep Reservation</button>
            <button class="btn-danger" [disabled]="cancellingId !== null" (click)="confirmCancel()">
              {{ cancellingId !== null ? 'Cancelling...' : 'Confirm Cancellation' }}
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .reservations-page { display: flex; flex-direction: column; gap: 1.5rem; }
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
    .holds-list { display: flex; flex-direction: column; gap: 1rem; }
    .hold-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem 1.5rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 1.5rem;
      box-shadow: 0 1px 2px rgba(0,0,0,0.02);
      &.ready { border-left: 5px solid #10b981; }
    }
    @media (max-width: 768px) {
      .hold-card { flex-direction: column; align-items: flex-start; }
      .hold-actions { width: 100%; }
      .btn-cancel { width: 100%; }
    }
    .hold-main { flex: 1 1 auto; }
    .hold-header {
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
      &.ready { background: #dcfce7; color: #15803d; }
      &.allocated { background: #e0e7ff; color: #4338ca; }
      &.queued { background: #fef3c7; color: #d97706; }
      &.fulfilled { background: #dcfce7; color: #15803d; }
      &.cancelled { background: #f1f5f9; color: #64748b; }
      &.expired { background: #fee2e2; color: #b91c1c; }
    }
    .hold-details-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
      gap: 0.5rem 1.5rem;
      font-size: 0.85rem;
      margin-bottom: 0.75rem;
      .detail-label { color: #64748b; margin-right: 0.4rem; }
      .detail-val { color: #1e293b; }
    }
    .queue-number {
      font-weight: 700;
      color: #d97706;
    }
    .ready-banner {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      background: #f0fdf4;
      border: 1px solid #bbf7d0;
      padding: 0.65rem 0.85rem;
      border-radius: 6px;
      color: #166534;
      font-size: 0.85rem;
      margin-top: 0.5rem;
      .bell-icon { font-size: 1.25rem; }
    }
    .hold-actions { display: flex; align-items: center; }
    .btn-cancel {
      background: transparent;
      border: 1px solid #cbd5e1;
      color: #b91c1c;
      padding: 0.45rem 1rem;
      border-radius: 6px;
      font-size: 0.825rem;
      font-weight: 600;
      cursor: pointer;
      white-space: nowrap;
      transition: all 0.2s;
      &:hover:not(:disabled) { background: #fef2f2; border-color: #fca5a5; }
      &:disabled { opacity: 0.5; cursor: not-allowed; }
    }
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
    /* Modal Styles */
    .modal-overlay {
      position: fixed;
      top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,0.4);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 999;
      padding: 1rem;
    }
    .modal-dialog {
      background: #fff;
      border-radius: 10px;
      max-width: 500px;
      width: 100%;
      box-shadow: 0 10px 25px rgba(0,0,0,0.15);
      overflow: hidden;
    }
    .modal-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #e2e8f0;
      display: flex;
      justify-content: space-between;
      align-items: center;
      h3 { margin: 0; font-size: 1.15rem; color: #0f172a; }
    }
    .btn-close {
      background: none; border: none; font-size: 1.4rem; color: #94a3b8; cursor: pointer;
      &:hover { color: #0f172a; }
    }
    .modal-body { padding: 1.25rem; font-size: 0.9rem; color: #334155; }
    .form-control {
      width: 100%; padding: 0.55rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px;
      font-size: 0.875rem; margin-top: 0.35rem; outline: none;
      &:focus { border-color: #2563eb; }
    }
    .modal-footer {
      padding: 0.85rem 1.25rem;
      border-top: 1px solid #e2e8f0;
      display: flex;
      justify-content: flex-end;
      gap: 0.75rem;
    }
    .btn-secondary {
      background: #f1f5f9; border: 1px solid #cbd5e1; padding: 0.5rem 1rem; border-radius: 6px;
      font-size: 0.85rem; font-weight: 600; color: #475569; cursor: pointer;
      &:hover { background: #e2e8f0; }
    }
    .btn-danger {
      background: #dc2626; border: none; padding: 0.5rem 1.15rem; border-radius: 6px;
      font-size: 0.85rem; font-weight: 600; color: #fff; cursor: pointer;
      &:hover:not(:disabled) { background: #b91c1c; }
      &:disabled { opacity: 0.6; cursor: not-allowed; }
    }
  `]
})
export class MemberReservationsComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly toast = inject(ToastService);
  private readonly cdr = inject(ChangeDetectorRef);

  activeTab: 'active' | 'history' = 'active';

  // Active holds state
  loadingActive = true;
  errorActive: string | null = null;
  activeReservations: Reservation[] = [];

  // History state
  loadingHistory = false;
  errorHistory: string | null = null;
  historyPaged: PagedList<Reservation> | null = null;
  currentHistoryPage = 1;

  // Cancellation modal state
  selectedCancelRes: Reservation | null = null;
  cancelReason = '';
  cancellingId: string | null = null;

  ngOnInit(): void {
    this.loadActiveReservations();
  }

  setTab(tab: 'active' | 'history'): void {
    this.activeTab = tab;
    if (tab === 'history' && !this.historyPaged) {
      this.loadHistory(1);
    }
  }

  loadActiveReservations(): void {
    this.loadingActive = true;
    this.errorActive = null;
    this.memberPortalService.getActiveReservations().subscribe({
      next: (reservations) => {
        this.activeReservations = reservations || [];
        this.loadingActive = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorActive = err.error?.detail || err.error?.message || 'Failed to fetch active holds.';
        this.loadingActive = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadHistory(page: number): void {
    this.loadingHistory = true;
    this.errorHistory = null;
    this.memberPortalService.getReservationHistory(page, 10).subscribe({
      next: (paged) => {
        this.historyPaged = paged;
        this.currentHistoryPage = page;
        this.loadingHistory = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorHistory = err.error?.detail || err.error?.message || 'Failed to load hold history.';
        this.loadingHistory = false;
        this.cdr.markForCheck();
      }
    });
  }

  onHistoryPageChange(page: number): void {
    this.loadHistory(page);
  }

  formatStatus(status: string): string {
    switch (status) {
      case 'ReadyForPickup': return 'Ready for Pickup';
      case 'Allocated': return 'Copy Allocated';
      case 'Queued': return 'In Queue';
      default: return status;
    }
  }

  openCancelModal(res: Reservation): void {
    this.selectedCancelRes = res;
    this.cancelReason = '';
  }

  closeCancelModal(): void {
    this.selectedCancelRes = null;
    this.cancelReason = '';
  }

  confirmCancel(): void {
    if (!this.selectedCancelRes) return;

    this.cancellingId = this.selectedCancelRes.id;
    this.memberPortalService.cancelReservation(this.selectedCancelRes.id, this.cancelReason).subscribe({
      next: () => {
        this.toast.success(`Reservation for "${this.selectedCancelRes?.bookTitle}" has been cancelled.`, 'Hold Cancelled');
        this.cancellingId = null;
        this.closeCancelModal();
        this.cdr.markForCheck();
        this.loadActiveReservations();
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Could not cancel reservation.';
        this.toast.error(msg, 'Cancellation Error');
        this.cancellingId = null;
        this.cdr.markForCheck();
      }
    });
  }
}
