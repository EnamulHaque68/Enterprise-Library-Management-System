import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FinanceService } from '../../core/services/finance.service';
import {
  FineChargeDto,
  FinanceStatsDto,
  RecordPaymentRequest,
  AssessFineRequest,
  WaiveFineRequest,
  PaymentReceiptDto
} from '../../core/models/finance.models';
import { ToastService } from '../../core/services/toast.service';
import { LmsCurrencyPipe } from '../../shared/pipes/lms-currency.pipe';

@Component({
  selector: 'app-financial-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, LmsCurrencyPipe],
  template: `
    <div class="finance-dashboard-container">
      <!-- Header Section -->
      <header class="page-header">
        <div class="header-titles">
          <h1>Financial Operations & Fines</h1>
          <p class="subtitle">Collect patron payments, assess damaged/overdue charges, and manage authorized fee waivers.</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" routerLink="/finance/payments">
            <span class="btn-icon">📜</span> Payment History
          </button>
          <button type="button" class="btn btn-primary" (click)="openPaymentModal()">
            <span class="btn-icon">💳</span> Record Payment
          </button>
          <button type="button" class="btn btn-accent" (click)="openAssessModal()">
            <span class="btn-icon">➕</span> Assess Charge
          </button>
        </div>
      </header>

      <!-- KPI Metrics Strip -->
      <section class="kpi-grid">
        <div class="kpi-card danger">
          <div class="kpi-icon">💰</div>
          <div class="kpi-content">
            <span class="kpi-label">Outstanding Fines</span>
            <span class="kpi-value">{{ stats()?.totalOutstandingFines | lmsCurrency }}</span>
            <span class="kpi-meta">{{ stats()?.totalUnpaidChargesCount ?? 0 }} unpaid charge(s)</span>
          </div>
        </div>

        <div class="kpi-card success">
          <div class="kpi-icon">💵</div>
          <div class="kpi-content">
            <span class="kpi-label">Collected Today</span>
            <span class="kpi-value">{{ stats()?.totalCollectedToday | lmsCurrency }}</span>
            <span class="kpi-meta">{{ stats()?.totalPaymentsTodayCount ?? 0 }} payment(s)</span>
          </div>
        </div>

        <div class="kpi-card warning">
          <div class="kpi-icon">✂️</div>
          <div class="kpi-content">
            <span class="kpi-label">Waived Today</span>
            <span class="kpi-value">{{ stats()?.totalWaivedToday | lmsCurrency }}</span>
            <span class="kpi-meta">Discretionary fee adjustments</span>
          </div>
        </div>
      </section>

      <!-- Toolbar & Filters -->
      <section class="table-toolbar">
        <div class="search-box">
          <input
            type="text"
            [(ngModel)]="searchTerm"
            (keyup.enter)="loadFines()"
            placeholder="Search by patron name, membership #, or title..."
            class="form-control"
          />
          <button type="button" class="btn btn-search" (click)="loadFines()">Search</button>
        </div>

        <div class="filter-group">
          <select [(ngModel)]="statusFilter" (change)="loadFines()" class="form-control">
            <option value="">All Statuses</option>
            <option value="Unpaid">Unpaid</option>
            <option value="PartiallyPaid">Partially Paid</option>
            <option value="Paid">Paid</option>
            <option value="Waived">Waived</option>
          </select>

          <select [(ngModel)]="reasonFilter" (change)="loadFines()" class="form-control">
            <option value="">All Reasons</option>
            <option value="Overdue">Overdue</option>
            <option value="Damage">Damage</option>
            <option value="LostBook">Lost Book</option>
            <option value="CardReplacement">Card Replacement</option>
            <option value="Other">Other</option>
          </select>
        </div>
      </section>

      <!-- Fines & Charges Table -->
      <section class="table-container">
        @if (isLoading()) {
          <div class="loading-state">
            <div class="spinner"></div>
            <p>Loading financial records...</p>
          </div>
        } @else if (fines().length === 0) {
          <div class="empty-state">
            <span class="empty-icon">📂</span>
            <h3>No fines or charges found</h3>
            <p>There are no recorded fine charges matching your current filter criteria.</p>
          </div>
        } @else {
          <table class="data-table">
            <thead>
              <tr>
                <th>Patron</th>
                <th>Reason / Item</th>
                <th>Charge Date</th>
                <th>Amount</th>
                <th>Paid</th>
                <th>Waived</th>
                <th>Outstanding</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              @for (fine of fines(); track fine.id) {
                <tr>
                  <td>
                    <div class="patron-cell">
                      <strong>{{ fine.memberName }}</strong>
                      <span class="sub-text">{{ fine.membershipNumber }}</span>
                    </div>
                  </td>
                  <td>
                    <div class="reason-cell">
                      <span class="reason-badge" [class]="fine.reason.toLowerCase()">{{ fine.reason }}</span>
                      @if (fine.bookTitle) {
                        <span class="sub-text" title="{{ fine.bookTitle }}">{{ fine.bookTitle }}</span>
                      }
                    </div>
                  </td>
                  <td>{{ fine.chargeDateUtc | date:'shortDate' }}</td>
                  <td>{{ fine.amount | currency:'USD':'symbol':'1.2-2' }}</td>
                  <td>{{ fine.paidAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                  <td>{{ fine.waivedAmount | currency:'USD':'symbol':'1.2-2' }}</td>
                  <td>
                    <strong [class.has-balance]="fine.remainingAmount > 0">
                      {{ fine.remainingAmount | currency:'USD':'symbol':'1.2-2' }}
                    </strong>
                  </td>
                  <td>
                    <span class="status-pill" [class]="fine.status.toLowerCase()">{{ fine.status }}</span>
                  </td>
                  <td class="action-cell">
                    @if (fine.remainingAmount > 0) {
                      <button type="button" class="btn btn-sm btn-outline-success" (click)="openQuickPay(fine)" title="Pay fine">
                        Pay
                      </button>
                      <button type="button" class="btn btn-sm btn-outline-warning" (click)="openWaiveModal(fine)" title="Waive fine">
                        Waive
                      </button>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>

          <!-- Pagination -->
          <div class="pagination-bar">
            <span>Showing {{ fines().length }} of {{ totalCount() }} charges</span>
            <div class="pagination-buttons">
              <button [disabled]="pageNumber() <= 1" (click)="prevPage()" class="btn btn-sm">Previous</button>
              <span class="page-indicator">Page {{ pageNumber() }}</span>
              <button [disabled]="pageNumber() * pageSize >= totalCount()" (click)="nextPage()" class="btn btn-sm">Next</button>
            </div>
          </div>
        }
      </section>

      <!-- Record Payment Modal -->
      @if (showPaymentModal()) {
        <div class="modal-overlay">
          <div class="modal-card">
            <div class="modal-header">
              <h3>Record Payment</h3>
              <button class="close-btn" (click)="closeModals()">✕</button>
            </div>
            <div class="modal-body">
              <div class="form-group">
                <label>Patron Membership # or Barcode</label>
                <input
                  type="text"
                  [(ngModel)]="paymentForm.memberBarcodeOrNumber"
                  class="form-control"
                  placeholder="e.g. MEM-001 or scan card..."
                />
              </div>

              <div class="form-group">
                <label>Amount to Collect ($)</label>
                <input
                  type="number"
                  step="0.01"
                  min="0.01"
                  [(ngModel)]="paymentForm.amount"
                  class="form-control"
                  placeholder="0.00"
                />
              </div>

              <div class="form-group">
                <label>Payment Method</label>
                <select [(ngModel)]="paymentForm.paymentMethod" class="form-control">
                  <option value="Cash">Cash</option>
                  <option value="Card">Card</option>
                  <option value="BankTransfer">Bank Transfer</option>
                  <option value="Online">Online / Digital</option>
                </select>
              </div>

              <div class="form-group">
                <label>Transaction / Auth Reference (Optional)</label>
                <input
                  type="text"
                  [(ngModel)]="paymentForm.transactionReference"
                  class="form-control"
                  placeholder="POS auth slip or check number..."
                />
              </div>

              <div class="form-group">
                <label>Staff Notes</label>
                <textarea [(ngModel)]="paymentForm.notes" class="form-control" rows="2" placeholder="Payment notes..."></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button class="btn btn-secondary" (click)="closeModals()">Cancel</button>
              <button class="btn btn-primary" (click)="submitPayment()" [disabled]="isSubmitting()">
                Confirm & Print Receipt
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Assess Charge Modal -->
      @if (showAssessModal()) {
        <div class="modal-overlay">
          <div class="modal-card">
            <div class="modal-header">
              <h3>Assess Charge</h3>
              <button class="close-btn" (click)="closeModals()">✕</button>
            </div>
            <div class="modal-body">
              <div class="form-group">
                <label>Patron Membership # or Barcode</label>
                <input
                  type="text"
                  [(ngModel)]="assessForm.memberBarcodeOrNumber"
                  class="form-control"
                  placeholder="MEM-001 or scan..."
                />
              </div>

              <div class="form-group">
                <label>Charge Reason</label>
                <select [(ngModel)]="assessForm.reason" class="form-control">
                  <option value="Overdue">Overdue Fine</option>
                  <option value="Damage">Damaged Book / Material</option>
                  <option value="LostBook">Lost Book Replacement</option>
                  <option value="CardReplacement">Library Card Replacement</option>
                  <option value="Other">Other Service Fee</option>
                </select>
              </div>

              <div class="form-group">
                <label>Amount ($)</label>
                <input
                  type="number"
                  step="0.01"
                  min="0.01"
                  [(ngModel)]="assessForm.amount"
                  class="form-control"
                  placeholder="0.00"
                />
              </div>

              <div class="form-group">
                <label>Description / Justification</label>
                <input
                  type="text"
                  [(ngModel)]="assessForm.description"
                  class="form-control"
                  placeholder="e.g. Spine torn, water damage..."
                />
              </div>
            </div>
            <div class="modal-footer">
              <button class="btn btn-secondary" (click)="closeModals()">Cancel</button>
              <button class="btn btn-accent" (click)="submitAssess()" [disabled]="isSubmitting()">
                Assess Charge
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Waive Fine Modal -->
      @if (showWaiveModal()) {
        <div class="modal-overlay">
          <div class="modal-card">
            <div class="modal-header">
              <h3>Waive Fine / Charge</h3>
              <button class="close-btn" (click)="closeModals()">✕</button>
            </div>
            <div class="modal-body">
              <div class="alert-box info">
                Waiving fine for <strong>{{ selectedFine()?.memberName }}</strong>.
                Remaining balance on this charge: <strong>{{ selectedFine()?.remainingAmount | currency:'USD' }}</strong>.
              </div>

              <div class="form-group">
                <label>Amount to Waive ($) <small>(Leave blank to waive full balance)</small></label>
                <input
                  type="number"
                  step="0.01"
                  min="0.01"
                  [max]="selectedFine()?.remainingAmount ?? 0"
                  [(ngModel)]="waiveForm.amount"
                  class="form-control"
                  placeholder="{{ selectedFine()?.remainingAmount | number:'1.2-2' }}"
                />
              </div>

              <div class="form-group">
                <label>Mandatory Justification Reason</label>
                <textarea
                  [(ngModel)]="waiveForm.reason"
                  class="form-control"
                  rows="3"
                  placeholder="State reason for fee adjustment or administrative waiver..."
                ></textarea>
              </div>
            </div>
            <div class="modal-footer">
              <button class="btn btn-secondary" (click)="closeModals()">Cancel</button>
              <button class="btn btn-warning" (click)="submitWaive()" [disabled]="isSubmitting()">
                Authorize Waiver
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Printable Receipt Modal -->
      @if (showReceiptModal()) {
        <div class="modal-overlay">
          <div class="modal-card receipt-card">
            <div class="modal-header">
              <h3>Payment Receipt</h3>
              <button class="close-btn" (click)="closeModals()">✕</button>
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
                    <th>Paid Now</th>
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
              <button class="btn btn-primary" (click)="printReceipt()">🖨️ Print Receipt</button>
              <button class="btn btn-secondary" (click)="closeModals()">Close</button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .finance-dashboard-container {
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

    .page-header h1 {
      margin: 0;
      font-size: 1.75rem;
      color: #1e293b;
    }

    .subtitle {
      margin: 0.25rem 0 0 0;
      color: #64748b;
      font-size: 0.95rem;
    }

    .header-actions {
      display: flex;
      gap: 0.75rem;
    }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1.25rem;
    }

    .kpi-card {
      background: #ffffff;
      padding: 1.25rem;
      border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.08);
      display: flex;
      align-items: center;
      gap: 1rem;
      border-left: 4px solid #cbd5e1;
    }

    .kpi-card.danger { border-left-color: #ef4444; }
    .kpi-card.success { border-left-color: #10b981; }
    .kpi-card.warning { border-left-color: #f59e0b; }

    .kpi-icon {
      font-size: 2rem;
    }

    .kpi-content {
      display: flex;
      flex-direction: column;
    }

    .kpi-label {
      font-size: 0.85rem;
      color: #64748b;
      font-weight: 500;
    }

    .kpi-value {
      font-size: 1.5rem;
      font-weight: 700;
      color: #0f172a;
    }

    .kpi-meta {
      font-size: 0.8rem;
      color: #94a3b8;
    }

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

    .search-box {
      display: flex;
      gap: 0.5rem;
      flex: 1;
      max-width: 480px;
    }

    .filter-group {
      display: flex;
      gap: 0.75rem;
    }

    .form-control {
      padding: 0.5rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.9rem;
    }

    .btn {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      font-weight: 600;
      cursor: pointer;
      border: 1px solid transparent;
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
    }

    .btn-primary { background: #2563eb; color: #fff; }
    .btn-secondary { background: #f1f5f9; color: #334155; border-color: #cbd5e1; }
    .btn-accent { background: #0284c7; color: #fff; }
    .btn-warning { background: #f59e0b; color: #fff; }
    .btn-search { background: #3b82f6; color: #fff; }

    .btn-sm { padding: 0.25rem 0.5rem; font-size: 0.8rem; }
    .btn-outline-success { background: transparent; border-color: #10b981; color: #059669; }
    .btn-outline-warning { background: transparent; border-color: #f59e0b; color: #d97706; }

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

    .data-table th {
      background: #f8fafc;
      color: #475569;
      font-weight: 600;
    }

    .patron-cell, .reason-cell {
      display: flex;
      flex-direction: column;
    }

    .sub-text {
      font-size: 0.8rem;
      color: #64748b;
    }

    .reason-badge {
      display: inline-block;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-size: 0.75rem;
      font-weight: 600;
      width: fit-content;
    }

    .reason-badge.overdue { background: #fee2e2; color: #dc2626; }
    .reason-badge.damage { background: #fef3c7; color: #d97706; }
    .reason-badge.lostbook { background: #f3e8ff; color: #7e22ce; }
    .reason-badge.cardreplacement { background: #e0f2fe; color: #0284c7; }

    .has-balance { color: #dc2626; }

    .status-pill {
      display: inline-block;
      padding: 0.2rem 0.5rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
    }

    .status-pill.unpaid { background: #fee2e2; color: #dc2626; }
    .status-pill.partiallypaid { background: #fef3c7; color: #d97706; }
    .status-pill.paid { background: #dcfce7; color: #15803d; }
    .status-pill.waived { background: #f1f5f9; color: #64748b; }

    .action-cell {
      display: flex;
      gap: 0.4rem;
    }

    .pagination-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1rem;
      font-size: 0.85rem;
      color: #64748b;
    }

    .pagination-buttons {
      display: flex;
      align-items: center;
      gap: 0.5rem;
    }

    .loading-state, .empty-state {
      padding: 3rem;
      text-align: center;
      color: #64748b;
    }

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
      max-width: 500px;
      box-shadow: 0 10px 25px rgba(0,0,0,0.2);
    }

    .receipt-card { max-width: 560px; }

    .modal-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #f1f5f9;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .modal-header h3 { margin: 0; font-size: 1.15rem; color: #1e293b; }
    .close-btn { background: none; border: none; font-size: 1.25rem; cursor: pointer; color: #94a3b8; }

    .modal-body {
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .form-group {
      display: flex;
      flex-direction: column;
      gap: 0.35rem;
    }

    .form-group label {
      font-size: 0.85rem;
      font-weight: 600;
      color: #475569;
    }

    .alert-box {
      padding: 0.75rem;
      border-radius: 6px;
      font-size: 0.85rem;
    }
    .alert-box.info { background: #e0f2fe; color: #0369a1; }

    .modal-footer {
      padding: 1rem 1.25rem;
      border-top: 1px solid #f1f5f9;
      display: flex;
      justify-content: flex-end;
      gap: 0.5rem;
    }

    /* Printable Receipt Styles */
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
    .receipt-header p { margin: 0.15rem 0; font-size: 0.85rem; }
    .receipt-number { font-weight: bold; margin-top: 0.25rem; font-size: 0.95rem; }

    .receipt-meta-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0.35rem;
      font-size: 0.8rem;
      margin-bottom: 0.75rem;
    }

    .receipt-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.8rem;
      margin: 0.5rem 0;
    }

    .receipt-table th, .receipt-table td {
      padding: 0.35rem 0;
      text-align: left;
    }

    .receipt-totals {
      border-top: 1px dashed #94a3b8;
      padding-top: 0.5rem;
      margin-top: 0.5rem;
    }

    .total-row {
      display: flex;
      justify-content: space-between;
      font-weight: bold;
    }

    .total-amount { font-size: 1.1rem; }
    .total-row.balance { font-size: 0.85rem; color: #64748b; font-weight: normal; margin-top: 0.25rem; }
  `]
})
export class FinancialDashboardComponent implements OnInit {
  private readonly financeService = inject(FinanceService);
  private readonly toastService = inject(ToastService);

  readonly stats = signal<FinanceStatsDto | null>(null);
  readonly fines = signal<FineChargeDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly isLoading = signal<boolean>(false);
  readonly isSubmitting = signal<boolean>(false);

  readonly pageNumber = signal<number>(1);
  readonly pageSize = 10;
  searchTerm = '';
  statusFilter = '';
  reasonFilter = '';

  // Modals state
  readonly showPaymentModal = signal<boolean>(false);
  readonly showAssessModal = signal<boolean>(false);
  readonly showWaiveModal = signal<boolean>(false);
  readonly showReceiptModal = signal<boolean>(false);

  readonly selectedFine = signal<FineChargeDto | null>(null);
  readonly activeReceipt = signal<PaymentReceiptDto | null>(null);

  paymentForm: RecordPaymentRequest = {
    amount: 0,
    paymentMethod: 'Cash',
    memberBarcodeOrNumber: ''
  };

  assessForm: AssessFineRequest = {
    amount: 0,
    reason: 'Damage',
    memberBarcodeOrNumber: '',
    description: ''
  };

  waiveForm: WaiveFineRequest = {
    reason: '',
    adjustmentType: 'Waiver'
  };

  ngOnInit(): void {
    this.loadStats();
    this.loadFines();
  }

  loadStats(): void {
    this.financeService.getStats().subscribe({
      next: data => this.stats.set(data),
      error: () => this.toastService.error('Failed to load financial statistics')
    });
  }

  loadFines(): void {
    this.isLoading.set(true);
    this.financeService.getPagedFines({
      searchTerm: this.searchTerm || undefined,
      status: this.statusFilter || undefined,
      reason: this.reasonFilter || undefined,
      pageNumber: this.pageNumber(),
      pageSize: this.pageSize
    }).subscribe({
      next: res => {
        this.fines.set(res.items);
        this.totalCount.set(res.totalCount);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.toastService.error('Failed to fetch fine charges');
      }
    });
  }

  prevPage(): void {
    if (this.pageNumber() > 1) {
      this.pageNumber.update(p => p - 1);
      this.loadFines();
    }
  }

  nextPage(): void {
    if (this.pageNumber() * this.pageSize < this.totalCount()) {
      this.pageNumber.update(p => p + 1);
      this.loadFines();
    }
  }

  openPaymentModal(): void {
    this.paymentForm = { amount: 0, paymentMethod: 'Cash', memberBarcodeOrNumber: '' };
    this.showPaymentModal.set(true);
  }

  openQuickPay(fine: FineChargeDto): void {
    this.paymentForm = {
      amount: fine.remainingAmount,
      paymentMethod: 'Cash',
      memberBarcodeOrNumber: fine.membershipNumber,
      specificFineChargeId: fine.id
    };
    this.showPaymentModal.set(true);
  }

  openAssessModal(): void {
    this.assessForm = { amount: 0, reason: 'Damage', memberBarcodeOrNumber: '', description: '' };
    this.showAssessModal.set(true);
  }

  openWaiveModal(fine: FineChargeDto): void {
    this.selectedFine.set(fine);
    this.waiveForm = { amount: fine.remainingAmount, reason: '', adjustmentType: 'Waiver' };
    this.showWaiveModal.set(true);
  }

  closeModals(): void {
    this.showPaymentModal.set(false);
    this.showAssessModal.set(false);
    this.showWaiveModal.set(false);
    this.showReceiptModal.set(false);
  }

  submitPayment(): void {
    if (!this.paymentForm.memberBarcodeOrNumber) {
      this.toastService.error('Member identifier is required.');
      return;
    }
    if (this.paymentForm.amount <= 0) {
      this.toastService.error('Payment amount must be greater than zero.');
      return;
    }

    this.isSubmitting.set(true);
    this.financeService.recordPayment(this.paymentForm).subscribe({
      next: payment => {
        this.isSubmitting.set(false);
        this.showPaymentModal.set(false);
        this.toastService.success(`Payment of ${payment.amount} recorded successfully. Receipt #: ${payment.receiptNumber}`);
        this.loadStats();
        this.loadFines();

        // Fetch official receipt
        this.financeService.getReceiptByPaymentId(payment.id).subscribe({
          next: receipt => {
            this.activeReceipt.set(receipt);
            this.showReceiptModal.set(true);
          }
        });
      },
      error: err => {
        this.isSubmitting.set(false);
        const detail = err?.error?.detail || 'Failed to record payment.';
        this.toastService.error(detail);
      }
    });
  }

  submitAssess(): void {
    if (!this.assessForm.memberBarcodeOrNumber) {
      this.toastService.error('Member identifier is required.');
      return;
    }
    if (this.assessForm.amount <= 0) {
      this.toastService.error('Charge amount must be greater than zero.');
      return;
    }

    this.isSubmitting.set(true);
    this.financeService.assessFine(this.assessForm).subscribe({
      next: fine => {
        this.isSubmitting.set(false);
        this.showAssessModal.set(false);
        this.toastService.success(`Assessed ${fine.reason} charge of ${fine.amount} for ${fine.memberName}`);
        this.loadStats();
        this.loadFines();
      },
      error: err => {
        this.isSubmitting.set(false);
        const detail = err?.error?.detail || 'Failed to assess charge.';
        this.toastService.error(detail);
      }
    });
  }

  submitWaive(): void {
    const fine = this.selectedFine();
    if (!fine) return;

    if (!this.waiveForm.reason || this.waiveForm.reason.trim().length < 3) {
      this.toastService.error('A justification reason is mandatory for waivers.');
      return;
    }

    this.isSubmitting.set(true);
    this.financeService.waiveFine(fine.id, this.waiveForm).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.showWaiveModal.set(false);
        this.toastService.success('Fine waiver recorded successfully.');
        this.loadStats();
        this.loadFines();
      },
      error: err => {
        this.isSubmitting.set(false);
        const detail = err?.error?.detail || 'Failed to waive fine.';
        this.toastService.error(detail);
      }
    });
  }

  printReceipt(): void {
    window.print();
  }
}
