import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { MemberMembershipInfoDto } from '../../core/models/member-portal.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';

@Component({
  selector: 'app-member-membership',
  standalone: true,
  imports: [CommonModule, RouterModule, LoadingSpinnerComponent, AlertComponent],
  template: `
    <div class="membership-page">
      <div class="page-header">
        <div>
          <h2>Membership Status & Privileges</h2>
          <p class="text-muted">Review your circulation borrowing allowances, limits, renewals, and official status history.</p>
        </div>
      </div>

      <div *ngIf="loading" class="loading-wrap">
        <app-loading-spinner text="Loading membership details..."></app-loading-spinner>
      </div>

      <app-alert *ngIf="error" type="danger" [dismissible]="false" class="mb-4">{{ error }}</app-alert>

      <div *ngIf="!loading && info as m" class="membership-content">
        <!-- Overview Card -->
        <div class="overview-grid">
          <div class="tier-card">
            <div class="tier-header">
              <div>
                <span class="tier-code-badge">{{ m.membershipTypeCode }}</span>
                <h3 class="tier-name">{{ m.membershipTypeName }}</h3>
              </div>
              <span class="status-pill" [class.active]="m.status === 'Active'" [class.expired]="m.isExpired">
                {{ m.status }}
              </span>
            </div>

            <div class="validity-row">
              <div class="date-item">
                <span class="lbl">Started On</span>
                <span class="val">{{ m.startDate | date:'mediumDate' }}</span>
              </div>
              <div class="date-item">
                <span class="lbl">Expires On</span>
                <span class="val">{{ m.expiryDate | date:'mediumDate' }}</span>
              </div>
              <div class="date-item">
                <span class="lbl">Days Remaining</span>
                <span class="val font-bold" [class.text-danger]="m.isExpired" [class.text-warning]="m.daysRemaining <= 14 && !m.isExpired">
                  {{ m.isExpired ? 'Expired' : m.daysRemaining + ' days' }}
                </span>
              </div>
            </div>

            <div class="notice-box" *ngIf="m.canRenewOnline">
              <span>💡 Your tier is eligible for membership renewal online through the circulation portal.</span>
            </div>
          </div>

          <!-- Borrowing Rules Card -->
          <div class="rules-card">
            <h4 class="card-heading">Borrowing Rules & Entitlements</h4>
            <div class="rules-grid">
              <div class="rule-box">
                <span class="rule-val">{{ m.maxAllowedLoans }}</span>
                <span class="rule-lbl">Max Simultaneous Books</span>
              </div>
              <div class="rule-box">
                <span class="rule-val">{{ m.loanPeriodDays }} days</span>
                <span class="rule-lbl">Standard Loan Period</span>
              </div>
              <div class="rule-box">
                <span class="rule-val">{{ m.maxRenewalsAllowed }}</span>
                <span class="rule-lbl">Max Renewals Per Loan</span>
              </div>
              <div class="rule-box">
                <span class="rule-val">{{ m.gracePeriodDays }} days</span>
                <span class="rule-lbl">Grace Period (No Fine)</span>
              </div>
              <div class="rule-box">
                <span class="rule-val">{{ m.dailyFineAmount | currency }}/day</span>
                <span class="rule-lbl">Standard Overdue Rate</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Renewal History Section -->
        <div class="table-section">
          <h3 class="section-title">Membership Renewal History</h3>
          <p class="section-desc">Record of past subscription terms and membership extensions.</p>

          <div *ngIf="m.renewalHistory.length === 0" class="empty-box">
            No previous membership renewals recorded. Initial term is active.
          </div>

          <div *ngIf="m.renewalHistory.length > 0" class="table-responsive">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Renewal Date</th>
                  <th>Membership Tier</th>
                  <th>Previous Expiry</th>
                  <th>New Expiry</th>
                  <th>Fee Paid</th>
                  <th>Processed By</th>
                  <th>Payment Ref</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let r of m.renewalHistory">
                  <td>{{ r.renewalDate | date:'mediumDate' }}</td>
                  <td><strong>{{ r.membershipTypeName }}</strong></td>
                  <td>{{ r.previousExpiryDate | date:'shortDate' }}</td>
                  <td class="font-semibold text-primary">{{ r.newExpiryDate | date:'shortDate' }}</td>
                  <td>{{ r.feePaid | currency }}</td>
                  <td>{{ r.processedBy || 'System' }}</td>
                  <td><code>{{ r.paymentReference || 'N/A' }}</code></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- Status Change History Section -->
        <div class="table-section">
          <h3 class="section-title">Status Change Audit Log</h3>
          <p class="section-desc">Lifecycle changes to membership access status (e.g., Active, Suspended, Expired).</p>

          <div *ngIf="m.statusHistory.length === 0" class="empty-box">
            No status changes on record.
          </div>

          <div *ngIf="m.statusHistory.length > 0" class="table-responsive">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Timestamp</th>
                  <th>Previous Status</th>
                  <th>New Status</th>
                  <th>Reason</th>
                  <th>Changed By</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let s of m.statusHistory">
                  <td>{{ s.changedAtUtc | date:'medium' }}</td>
                  <td><span class="badge-status">{{ s.previousStatus }}</span></td>
                  <td><span class="badge-status active">{{ s.newStatus }}</span></td>
                  <td>{{ s.reason || 'Routine lifecycle status update' }}</td>
                  <td>{{ s.changedBy || 'System' }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .membership-page { display: flex; flex-direction: column; gap: 1.5rem; }
    .page-header h2 { margin: 0 0 0.35rem 0; font-size: 1.5rem; color: #0f172a; }
    .loading-wrap { display: flex; justify-content: center; padding: 3rem 0; }
    .membership-content { display: flex; flex-direction: column; gap: 2rem; }
    .overview-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1.5rem;
    }
    @media (max-width: 900px) {
      .overview-grid { grid-template-columns: 1fr; }
    }
    .tier-card, .rules-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.5rem;
      display: flex;
      flex-direction: column;
      gap: 1.25rem;
    }
    .tier-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
    }
    .tier-code-badge {
      display: inline-block;
      font-size: 0.725rem;
      font-weight: 700;
      background: #eff6ff;
      color: #2563eb;
      padding: 0.15rem 0.5rem;
      border-radius: 4px;
      margin-bottom: 0.35rem;
    }
    .tier-name {
      margin: 0;
      font-size: 1.4rem;
      font-weight: 700;
      color: #0f172a;
    }
    .status-pill {
      font-size: 0.8rem;
      font-weight: 600;
      padding: 0.25rem 0.75rem;
      border-radius: 9999px;
      background: #f1f5f9;
      color: #475569;
      &.active { background: #dcfce7; color: #15803d; border: 1px solid #86efac; }
      &.expired { background: #fee2e2; color: #b91c1c; border: 1px solid #fca5a5; }
    }
    .validity-row {
      display: flex;
      justify-content: space-between;
      padding: 1rem 0;
      border-top: 1px solid #f1f5f9;
      border-bottom: 1px solid #f1f5f9;
    }
    .date-item {
      display: flex;
      flex-direction: column;
      gap: 0.2rem;
      .lbl { font-size: 0.75rem; color: #64748b; }
      .val { font-size: 0.95rem; font-weight: 600; color: #1e293b; }
    }
    .notice-box {
      font-size: 0.825rem;
      color: #1e40af;
      background: #eff6ff;
      padding: 0.65rem 0.85rem;
      border-radius: 6px;
      border: 1px solid #dbeafe;
    }
    .card-heading {
      margin: 0;
      font-size: 1.1rem;
      font-weight: 700;
      color: #1e293b;
    }
    .rules-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(130px, 1fr));
      gap: 1rem;
    }
    .rule-box {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 0.85rem;
      text-align: center;
      display: flex;
      flex-direction: column;
      gap: 0.35rem;
    }
    .rule-val {
      font-size: 1.25rem;
      font-weight: 700;
      color: #2563eb;
    }
    .rule-lbl {
      font-size: 0.75rem;
      color: #64748b;
      line-height: 1.2;
    }
    .table-section {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.5rem;
    }
    .section-title {
      margin: 0 0 0.25rem 0;
      font-size: 1.15rem;
      font-weight: 700;
      color: #1e293b;
    }
    .section-desc {
      margin: 0 0 1.25rem 0;
      font-size: 0.85rem;
      color: #64748b;
    }
    .empty-box {
      padding: 2rem;
      text-align: center;
      color: #94a3b8;
      font-size: 0.9rem;
      background: #f8fafc;
      border-radius: 6px;
    }
    .table-responsive { overflow-x: auto; }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
      th, td { padding: 0.75rem 1rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
      th { background: #f8fafc; font-weight: 600; color: #475569; }
    }
    .badge-status {
      font-size: 0.75rem;
      padding: 0.15rem 0.5rem;
      border-radius: 9999px;
      background: #f1f5f9;
      color: #475569;
      &.active { background: #dcfce7; color: #15803d; }
    }
  `]
})
export class MemberMembershipComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly cdr = inject(ChangeDetectorRef);

  loading = true;
  error: string | null = null;
  info: MemberMembershipInfoDto | null = null;

  ngOnInit(): void {
    this.loadInfo();
  }

  loadInfo(): void {
    this.loading = true;
    this.error = null;
    this.memberPortalService.getMembershipInfo().subscribe({
      next: (data) => {
        this.info = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.error?.message || 'Failed to load membership details.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }
}
