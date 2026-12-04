import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FinanceService } from '../../core/services/finance.service';
import { PaymentDto, PaymentReceiptDto } from '../../core/models/finance.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-payment-history',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="payment-history-container">
      <header class="page-header">
        <div class="header-titles">
          <h1>Payment History & Receipts</h1>
          <p class="subtitle">Complete audit record of library payments, receipts, and allocation tracking.</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" routerLink="/finance">
            ← Back to Dashboard
          </button>
        </div>
      </header>

      <!-- Toolbar -->
      <section class="table-toolbar">
        <div class="search-box">
          <input
            type="text"
            [(ngModel)]="searchTerm"
            (keyup.enter)="loadPayments()"
            placeholder="Search by receipt number, patron name, or member #..."
            class="form-control"
          />
          <button type="button" class="btn btn-search" (click)="loadPayments()">Search</button>
        </div>

        <div class="filter-group">
          <select [(ngModel)]="methodFilter" (change)="loadPayments()" class="form-control">
            <option value="">All Payment Methods</option>
            <option value="Cash">Cash</option>
            <option value="Card">Card</option>
            <option value="BankTransfer">Bank Transfer</option>
            <option value="Online">Online / Digital</option>
          </select>
        </div>
      </section>

      <!-- Table -->
      <section class="table-container">
        @if (isLoading()) {
          <div class="loading-state">
            <div class="spinner"></div>
            <p>Loading payments...</p>
          </div>
        } @else if (payments().length === 0) {
          <div class="empty-state">
            <span class="empty-icon">🧾</span>
            <h3>No payments found</h3>
            <p>No payment records match your current filter parameters.</p>
          </div>
        } @else {
          <table class="data-table">
            <thead>
              <tr>
                <th>Receipt #</th>
                <th>Patron</th>
                <th>Amount</th>
                <th>Method</th>
                <th>Date</th>
                <th>Cashier</th>
                <th>Reference</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              @for (pay of payments(); track pay.id) {
                <tr>
                  <td><strong>{{ pay.receiptNumber }}</strong></td>
                  <td>
                    <div>{{ pay.memberName }}</div>
                    <small class="sub-text">{{ pay.membershipNumber }}</small>
                  </td>
                  <td><strong>{{ pay.amount | currency:'USD' }}</strong></td>
                  <td><span class="method-badge">{{ pay.paymentMethod }}</span></td>
                  <td>{{ pay.paymentDateUtc | date:'short' }}</td>
                  <td>{{ pay.receivedBy ?? 'Staff' }}</td>
                  <td>{{ pay.transactionReference ?? '—' }}</td>
                  <td>
                    <button type="button" class="btn btn-sm btn-outline" (click)="viewReceipt(pay.id)">
                      View Receipt
                    </button>
                  </td>
                </tr>
              }
            </tbody>
          </table>

          <div class="pagination-bar">
            <span>Showing {{ payments().length }} of {{ totalCount() }} payments</span>
            <div class="pagination-buttons">
              <button [disabled]="pageNumber() <= 1" (click)="prevPage()" class="btn btn-sm">Previous</button>
              <span class="page-indicator">Page {{ pageNumber() }}</span>
              <button [disabled]="pageNumber() * pageSize >= totalCount()" (click)="nextPage()" class="btn btn-sm">Next</button>
            </div>
          </div>
        }
      </section>

      <!-- Receipt Modal -->
      @if (showReceiptModal()) {
        <div class="modal-overlay">
          <div class="modal-card receipt-card">
            <div class="modal-header">
              <h3>Receipt Details</h3>
              <button class="close-btn" (click)="showReceiptModal.set(false)">✕</button>
            </div>
            <div class="modal-body receipt-print-area">
              <div class="receipt-header">
                <h2>{{ activeReceipt()?.tenantName }}</h2>
                <p>Official Library Fee Receipt</p>
                <div class="receipt-number">RECEIPT #: {{ activeReceipt()?.receiptNumber }}</div>
                <div class="receipt-date">{{ activeReceipt()?.paymentDateUtc | date:'medium' }}</div>
              </div>

              <div class="receipt-meta-grid">
                <div><strong>Patron:</strong> {{ activeReceipt()?.memberName }}</div>
                <div><strong>Member #:</strong> {{ activeReceipt()?.membershipNumber }}</div>
                <div><strong>Method:</strong> {{ activeReceipt()?.paymentMethod }}</div>
                <div><strong>Cashier:</strong> {{ activeReceipt()?.receivedBy }}</div>
              </div>

              <table class="receipt-table">
                <thead>
                  <tr>
                    <th>Item / Description</th>
                    <th>Charge</th>
                    <th>Paid</th>
                  </tr>
                </thead>
                <tbody>
                  @for (line of activeReceipt()?.lines; track line.fineChargeId) {
                    <tr>
                      <td>{{ line.reason }} @if (line.bookTitle) { - {{ line.bookTitle }} }</td>
                      <td>{{ line.chargeTotalAmount | currency:'USD' }}</td>
                      <td>{{ line.amountAllocated | currency:'USD' }}</td>
                    </tr>
                  }
                </tbody>
              </table>

              <div class="receipt-totals">
                <div class="total-row">
                  <span>Total Amount Paid:</span>
                  <span class="total-amount">{{ activeReceipt()?.amount | currency:'USD' }}</span>
                </div>
                <div class="total-row balance">
                  <span>Remaining Patron Balance:</span>
                  <span>{{ activeReceipt()?.memberRemainingBalance | currency:'USD' }}</span>
                </div>
              </div>
            </div>
            <div class="modal-footer">
              <button class="btn btn-primary" (click)="printReceipt()">🖨️ Print</button>
              <button class="btn btn-secondary" (click)="showReceiptModal.set(false)">Close</button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .payment-history-container {
      padding: 1.5rem;
      display: flex;
      flex-direction: column;
      gap: 1.5rem;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
    }

    .page-header h1 { margin: 0; font-size: 1.75rem; color: #1e293b; }
    .subtitle { margin: 0.25rem 0 0 0; color: #64748b; font-size: 0.95rem; }

    .table-toolbar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      flex-wrap: wrap;
      gap: 1rem;
      background: #ffffff;
      padding: 1rem;
      border-radius: 8px;
    }

    .search-box { display: flex; gap: 0.5rem; flex: 1; max-width: 480px; }
    .form-control { padding: 0.5rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.9rem; }

    .btn {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      font-weight: 600;
      cursor: pointer;
      border: 1px solid transparent;
      display: inline-flex;
      align-items: center;
    }

    .btn-secondary { background: #f1f5f9; color: #334155; border-color: #cbd5e1; }
    .btn-search { background: #3b82f6; color: #fff; }
    .btn-primary { background: #2563eb; color: #fff; }
    .btn-sm { padding: 0.25rem 0.5rem; font-size: 0.8rem; }
    .btn-outline { background: transparent; border-color: #3b82f6; color: #2563eb; }

    .table-container {
      background: #ffffff;
      border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.08);
      overflow-x: auto;
    }

    .data-table {
      width: 100%;
      border-collapse: collapse;
      text-align: left;
      font-size: 0.9rem;
    }

    .data-table th, .data-table td {
      padding: 0.75rem 1rem;
      border-bottom: 1px solid #f1f5f9;
    }

    .data-table th { background: #f8fafc; color: #475569; font-weight: 600; }
    .sub-text { color: #64748b; font-size: 0.8rem; }

    .method-badge {
      display: inline-block;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-size: 0.75rem;
      background: #f1f5f9;
      color: #334155;
      font-weight: 600;
    }

    .pagination-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1rem;
      font-size: 0.85rem;
      color: #64748b;
    }

    .pagination-buttons { display: flex; align-items: center; gap: 0.5rem; }

    .loading-state, .empty-state { padding: 3rem; text-align: center; color: #64748b; }
    .spinner {
      border: 3px solid #f3f3f3;
      border-top: 3px solid #3b82f6;
      border-radius: 50%;
      width: 28px;
      height: 28px;
      animation: spin 1s linear infinite;
      margin: 0 auto 1rem auto;
    }

    @keyframes spin { 0% { transform: rotate(0deg); } 100% { transform: rotate(360deg); } }

    /* Modals */
    .modal-overlay {
      position: fixed;
      top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,0.5);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1000;
    }

    .modal-card {
      background: #ffffff;
      border-radius: 8px;
      width: 100%;
      max-width: 560px;
      box-shadow: 0 10px 25px rgba(0,0,0,0.2);
    }

    .modal-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #f1f5f9;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .close-btn { background: none; border: none; font-size: 1.25rem; cursor: pointer; color: #94a3b8; }
    .modal-body { padding: 1.25rem; }

    .receipt-print-area {
      background: #fafafa;
      border: 1px dashed #cbd5e1;
      border-radius: 6px;
      padding: 1.25rem;
      font-family: 'Courier New', Courier, monospace;
    }

    .receipt-header {
      text-align: center;
      border-bottom: 1px dashed #94a3b8;
      padding-bottom: 0.75rem;
      margin-bottom: 0.75rem;
    }

    .receipt-header h2 { margin: 0; font-size: 1.2rem; }
    .receipt-number { font-weight: bold; margin-top: 0.25rem; }

    .receipt-meta-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0.35rem;
      font-size: 0.8rem;
      margin-bottom: 0.75rem;
    }

    .receipt-table { width: 100%; border-collapse: collapse; font-size: 0.8rem; }
    .receipt-table th, .receipt-table td { padding: 0.35rem 0; text-align: left; }

    .receipt-totals {
      border-top: 1px dashed #94a3b8;
      padding-top: 0.5rem;
      margin-top: 0.5rem;
    }

    .total-row { display: flex; justify-content: space-between; font-weight: bold; }
    .total-amount { font-size: 1.1rem; }
    .total-row.balance { font-size: 0.85rem; color: #64748b; font-weight: normal; margin-top: 0.25rem; }

    .modal-footer {
      padding: 1rem 1.25rem;
      border-top: 1px solid #f1f5f9;
      display: flex;
      justify-content: flex-end;
      gap: 0.5rem;
    }
  `]
})
export class PaymentHistoryComponent implements OnInit {
  private readonly financeService = inject(FinanceService);
  private readonly toastService = inject(ToastService);

  readonly payments = signal<PaymentDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly isLoading = signal<boolean>(false);
  readonly pageNumber = signal<number>(1);
  readonly pageSize = 10;

  searchTerm = '';
  methodFilter = '';

  readonly showReceiptModal = signal<boolean>(false);
  readonly activeReceipt = signal<PaymentReceiptDto | null>(null);

  ngOnInit(): void {
    this.loadPayments();
  }

  loadPayments(): void {
    this.isLoading.set(true);
    this.financeService.getPagedPayments({
      searchTerm: this.searchTerm || undefined,
      paymentMethod: this.methodFilter || undefined,
      pageNumber: this.pageNumber(),
      pageSize: this.pageSize
    }).subscribe({
      next: res => {
        this.payments.set(res.items);
        this.totalCount.set(res.totalCount);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.toastService.error('Failed to load payment history');
      }
    });
  }

  prevPage(): void {
    if (this.pageNumber() > 1) {
      this.pageNumber.update(p => p - 1);
      this.loadPayments();
    }
  }

  nextPage(): void {
    if (this.pageNumber() * this.pageSize < this.totalCount()) {
      this.pageNumber.update(p => p + 1);
      this.loadPayments();
    }
  }

  viewReceipt(paymentId: string): void {
    this.financeService.getReceiptByPaymentId(paymentId).subscribe({
      next: receipt => {
        this.activeReceipt.set(receipt);
        this.showReceiptModal.set(true);
      },
      error: () => this.toastService.error('Failed to retrieve receipt details')
    });
  }

  printReceipt(): void {
    window.print();
  }
}
