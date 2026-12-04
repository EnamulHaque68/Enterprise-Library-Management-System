import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { FineChargeDto, PaymentDto } from '../../core/models/finance.models';
import { PaymentReceiptDto } from '../../core/models/member-portal.models';
import { PagedList } from '../../core/models/circulation.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-member-finance',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LoadingSpinnerComponent,
    AlertComponent,
    PaginationComponent
  ],
  template: `
    <div class="finance-page">
      <div class="page-header">
        <div>
          <h2>Fines, Outstanding Balances & Payment Receipts</h2>
          <p class="text-muted">Review assessed library fines, check your balance, and view or print official payment receipts.</p>
        </div>
      </div>

      <!-- Financial Balance Card -->
      <div class="balance-summary-card" [class.has-balance]="summary?.totalOutstandingBalance > 0">
        <div class="balance-info">
          <span class="balance-label">Total Outstanding Balance</span>
          <div class="balance-amount">{{ (summary?.totalOutstandingBalance || 0) | currency }}</div>
          <p class="balance-sub" *ngIf="summary?.totalOutstandingBalance === 0">
            🎉 Your library account is fully in good standing! No pending fees.
          </p>
          <p class="balance-sub text-danger" *ngIf="summary?.totalOutstandingBalance > 0">
            ⚠️ You have {{ summary?.totalUnpaidFinesCount || 0 }} outstanding fine item(s).
          </p>
        </div>
        <div class="balance-actions" *ngIf="summary?.totalOutstandingBalance > 0">
          <span class="pay-notice">Pay at any branch circulation desk or via authorized institutional bursar.</span>
        </div>
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-nav">
        <button class="tab-btn" [class.active]="activeTab === 'fines'" (click)="setTab('fines')">
          Outstanding Fines
          <span *ngIf="fines.length > 0" class="tab-count danger">{{ fines.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'payments'" (click)="setTab('payments')">
          Payment History
        </button>
      </div>

      <!-- Tab 1: Outstanding Fines -->
      <div *ngIf="activeTab === 'fines'" class="tab-pane">
        <div *ngIf="loadingFines" class="loading-wrap">
          <app-loading-spinner text="Fetching outstanding fees..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorFines" type="danger" [dismissible]="false">{{ errorFines }}</app-alert>

        <div *ngIf="!loadingFines && fines.length === 0" class="empty-state">
          <span class="empty-icon">✨</span>
          <h3>No Outstanding Fines</h3>
          <p class="text-muted">You have zero unpaid library fines or overdue penalty charges.</p>
        </div>

        <div *ngIf="!loadingFines && fines.length > 0" class="table-wrap">
          <table class="data-table">
            <thead>
              <tr>
                <th>Date Assessed</th>
                <th>Fee Reason / Book</th>
                <th>Total Fee</th>
                <th>Paid Amount</th>
                <th>Remaining Due</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let f of fines">
                <td>{{ f.chargeDateUtc | date:'mediumDate' }}</td>
                <td>
                  <div class="font-semibold">{{ f.reason }}</div>
                  <div *ngIf="f.bookTitle" class="text-xs text-muted">Book: {{ f.bookTitle }}</div>
                  <div *ngIf="f.description" class="text-xs text-muted">{{ f.description }}</div>
                </td>
                <td>{{ f.amount | currency }}</td>
                <td>{{ f.paidAmount | currency }}</td>
                <td class="font-bold text-danger">{{ f.remainingAmount | currency }}</td>
                <td>
                  <span class="status-badge" [class.unpaid]="f.status === 'Unpaid'" [class.partial]="f.status === 'PartiallyPaid'">
                    {{ f.status }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Tab 2: Payment History -->
      <div *ngIf="activeTab === 'payments'" class="tab-pane">
        <div *ngIf="loadingPayments" class="loading-wrap">
          <app-loading-spinner text="Retrieving transaction records..."></app-loading-spinner>
        </div>

        <app-alert *ngIf="errorPayments" type="danger" [dismissible]="false">{{ errorPayments }}</app-alert>

        <div *ngIf="!loadingPayments && paymentsPaged?.items?.length === 0" class="empty-state">
          <span class="empty-icon">🧾</span>
          <h3>No Payment History</h3>
          <p class="text-muted">No fine payment transactions on record.</p>
        </div>

        <div *ngIf="!loadingPayments && paymentsPaged && paymentsPaged.items.length > 0" class="history-content">
          <div class="table-wrap">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Date & Time</th>
                  <th>Receipt Number</th>
                  <th>Amount Paid</th>
                  <th>Payment Method</th>
                  <th>Reference</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let p of paymentsPaged.items">
                  <td>{{ p.paymentDateUtc | date:'medium' }}</td>
                  <td><code>{{ p.receiptNumber }}</code></td>
                  <td class="font-bold text-success">{{ p.amount | currency }}</td>
                  <td>{{ p.paymentMethod }}</td>
                  <td class="text-xs">{{ p.transactionReference || 'N/A' }}</td>
                  <td>
                    <span class="status-badge success">{{ p.status }}</span>
                  </td>
                  <td>
                    <button class="btn-receipt" (click)="viewReceipt(p.id)">
                      View Receipt
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <app-pagination
            *ngIf="paymentsPaged.totalPages > 1"
            [pageNumber]="paymentsPaged.pageNumber"
            [pageSize]="paymentsPaged.pageSize"
            [totalCount]="paymentsPaged.totalCount"
            [totalPages]="paymentsPaged.totalPages"
            (pageChange)="onPaymentPageChange($event)">
          </app-pagination>
        </div>
      </div>

      <!-- Receipt Printable Modal -->
      <div *ngIf="selectedReceipt" class="modal-overlay">
        <div class="modal-dialog receipt-dialog">
          <div class="modal-header">
            <h3>Official Payment Receipt</h3>
            <button class="btn-close" (click)="closeReceipt()">&times;</button>
          </div>

          <div class="modal-body receipt-body" id="printableReceipt">
            <div class="receipt-header">
              <div class="org-name">{{ selectedReceipt.tenantName || 'Enterprise Library System' }}</div>
              <div class="receipt-title">PAYMENT RECEIPT</div>
              <div class="receipt-number">Receipt #: {{ selectedReceipt.receiptNumber }}</div>
              <div class="receipt-date">{{ selectedReceipt.paymentDateUtc | date:'medium' }}</div>
            </div>

            <div class="receipt-meta-grid">
              <div>
                <span class="lbl">Patron Name:</span>
                <span class="val">{{ selectedReceipt.memberName }}</span>
              </div>
              <div>
                <span class="lbl">Membership #:</span>
                <span class="val">{{ selectedReceipt.membershipNumber }}</span>
              </div>
              <div>
                <span class="lbl">Payment Method:</span>
                <span class="val">{{ selectedReceipt.paymentMethod }}</span>
              </div>
              <div>
                <span class="lbl">Cashier / Desk:</span>
                <span class="val">{{ selectedReceipt.receivedBy || 'Circulation Desk' }}</span>
              </div>
            </div>

            <div class="receipt-line-items">
              <table class="receipt-table">
                <thead>
                  <tr>
                    <th>Charge Reason / Item</th>
                    <th class="text-right">Allocated</th>
                    <th class="text-right">Remaining</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let item of selectedReceipt.lineItems">
                    <td>
                      <div>{{ item.reason }}</div>
                      <div *ngIf="item.bookTitle" class="text-xs text-muted">{{ item.bookTitle }}</div>
                    </td>
                    <td class="text-right">{{ item.amountAllocated | currency }}</td>
                    <td class="text-right">{{ item.remainingFineAmount | currency }}</td>
                  </tr>
                </tbody>
              </table>
            </div>

            <div class="receipt-total-row">
              <span>TOTAL AMOUNT RECEIVED</span>
              <span class="total-val">{{ selectedReceipt.amount | currency }}</span>
            </div>

            <div class="receipt-footer">
              <p>Thank you for keeping your library account in good standing.</p>
              <div class="text-xs text-muted">This document serves as your official payment acknowledgment.</div>
            </div>
          </div>

          <div class="modal-footer">
            <button class="btn-secondary" (click)="closeReceipt()">Close</button>
            <button class="btn-primary" (click)="printReceipt()">Print Receipt</button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .finance-page { display: flex; flex-direction: column; gap: 1.5rem; }
    .page-header h2 { margin: 0 0 0.35rem 0; font-size: 1.5rem; color: #0f172a; }
    .balance-summary-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.5rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
      &.has-balance { border-left: 5px solid #ef4444; }
    }
    .balance-label {
      font-size: 0.85rem;
      font-weight: 600;
      color: #64748b;
    }
    .balance-amount {
      font-size: 2.25rem;
      font-weight: 800;
      color: #0f172a;
      line-height: 1.1;
      margin: 0.35rem 0;
    }
    .balance-sub {
      margin: 0;
      font-size: 0.85rem;
    }
    .pay-notice {
      font-size: 0.825rem;
      color: #475569;
      background: #f8fafc;
      padding: 0.5rem 0.85rem;
      border-radius: 6px;
      border: 1px solid #e2e8f0;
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
      font-size: 0.75rem;
      padding: 0.1rem 0.5rem;
      border-radius: 9999px;
      font-weight: 700;
      &.danger { background: #fee2e2; color: #b91c1c; }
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
    .table-wrap {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem;
      overflow-x: auto;
    }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
      th, td { padding: 0.75rem 1rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
      th { background: #f8fafc; font-weight: 600; color: #475569; }
    }
    .status-badge {
      font-size: 0.75rem;
      font-weight: 600;
      padding: 0.15rem 0.5rem;
      border-radius: 9999px;
      background: #f1f5f9;
      color: #475569;
      &.unpaid { background: #fee2e2; color: #b91c1c; }
      &.partial { background: #fef3c7; color: #b45309; }
      &.success { background: #dcfce7; color: #15803d; }
    }
    .btn-receipt {
      background: #eff6ff;
      color: #2563eb;
      border: 1px solid #bfdbfe;
      padding: 0.35rem 0.75rem;
      border-radius: 6px;
      font-size: 0.8rem;
      font-weight: 600;
      cursor: pointer;
      &:hover { background: #dbeafe; }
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
    /* Modal & Printable Receipt */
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
    .receipt-dialog {
      background: #fff;
      border-radius: 10px;
      max-width: 600px;
      width: 100%;
      max-height: 90vh;
      overflow-y: auto;
    }
    .modal-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #e2e8f0;
      display: flex;
      justify-content: space-between;
      align-items: center;
      h3 { margin: 0; font-size: 1.15rem; color: #0f172a; }
    }
    .btn-close { background: none; border: none; font-size: 1.4rem; color: #94a3b8; cursor: pointer; }
    .receipt-body {
      padding: 1.5rem;
      font-family: inherit;
    }
    .receipt-header {
      text-align: center;
      border-bottom: 2px dashed #cbd5e1;
      padding-bottom: 1rem;
      margin-bottom: 1rem;
    }
    .org-name { font-size: 1.15rem; font-weight: 700; color: #1e3a8a; }
    .receipt-title { font-size: 0.85rem; font-weight: 700; letter-spacing: 1px; color: #64748b; margin-top: 0.2rem; }
    .receipt-number { font-family: monospace; font-weight: 700; font-size: 1rem; color: #0f172a; margin-top: 0.4rem; }
    .receipt-date { font-size: 0.775rem; color: #64748b; }
    .receipt-meta-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0.5rem 1rem;
      font-size: 0.85rem;
      margin-bottom: 1.25rem;
      .lbl { color: #64748b; display: block; font-size: 0.75rem; }
      .val { font-weight: 600; color: #1e293b; }
    }
    .receipt-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.85rem;
      th, td { padding: 0.5rem 0.5rem; border-bottom: 1px solid #f1f5f9; }
      th { font-weight: 600; color: #64748b; }
      .text-right { text-align: right; }
    }
    .receipt-total-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem 0.5rem;
      border-top: 2px dashed #cbd5e1;
      border-bottom: 2px dashed #cbd5e1;
      font-weight: 700;
      font-size: 1.1rem;
      margin-top: 1rem;
      .total-val { color: #15803d; font-size: 1.3rem; }
    }
    .receipt-footer {
      text-align: center;
      margin-top: 1.25rem;
      font-size: 0.85rem;
      color: #64748b;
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
    }
    .btn-primary {
      background: #2563eb; color: #fff; border: none; padding: 0.5rem 1.25rem; border-radius: 6px;
      font-size: 0.85rem; font-weight: 600; cursor: pointer;
      &:hover { background: #1d4ed8; }
    }
  `]
})
export class MemberFinanceComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  private readonly cdr = inject(ChangeDetectorRef);

  activeTab: 'fines' | 'payments' = 'fines';

  summary: any = null;

  // Outstanding fines state
  loadingFines = true;
  errorFines: string | null = null;
  fines: FineChargeDto[] = [];

  // Payments history state
  loadingPayments = false;
  errorPayments: string | null = null;
  paymentsPaged: PagedList<PaymentDto> | null = null;
  currentPaymentPage = 1;

  // Receipt modal state
  selectedReceipt: PaymentReceiptDto | null = null;

  ngOnInit(): void {
    this.loadSummary();
    this.loadOutstandingFines();
  }

  setTab(tab: 'fines' | 'payments'): void {
    this.activeTab = tab;
    if (tab === 'payments' && !this.paymentsPaged) {
      this.loadPayments(1);
    }
  }

  loadSummary(): void {
    this.memberPortalService.getFinancialSummary().subscribe({
      next: (res) => {
        this.summary = res;
        this.cdr.markForCheck();
      },
      error: () => {}
    });
  }

  loadOutstandingFines(): void {
    this.loadingFines = true;
    this.errorFines = null;
    this.memberPortalService.getOutstandingFines().subscribe({
      next: (res) => {
        this.fines = res || [];
        this.loadingFines = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorFines = err.error?.detail || err.error?.message || 'Failed to load outstanding fines.';
        this.loadingFines = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadPayments(page: number): void {
    this.loadingPayments = true;
    this.errorPayments = null;
    this.memberPortalService.getPaymentHistory(page, 10).subscribe({
      next: (res) => {
        this.paymentsPaged = res;
        this.currentPaymentPage = page;
        this.loadingPayments = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorPayments = err.error?.detail || err.error?.message || 'Failed to load payment history.';
        this.loadingPayments = false;
        this.cdr.markForCheck();
      }
    });
  }

  onPaymentPageChange(page: number): void {
    this.loadPayments(page);
  }

  viewReceipt(paymentId: string): void {
    this.memberPortalService.getPaymentReceipt(paymentId).subscribe({
      next: (receipt) => {
        this.selectedReceipt = receipt;
        this.cdr.markForCheck();
      },
      error: () => {}
    });
  }

  closeReceipt(): void {
    this.selectedReceipt = null;
  }

  printReceipt(): void {
    window.print();
  }
}
