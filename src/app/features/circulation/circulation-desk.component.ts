import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CirculationService } from '../../core/services/circulation.service';
import { MemberService } from '../../core/services/member.service';
import {
  CirculationStats,
  IssueBookRequest,
  ReturnBookRequest,
  RenewLoanRequest,
  Loan
} from '../../core/models/circulation.models';
import { MemberEligibility } from '../../core/models/member.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-circulation-desk',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold">Circulation Desk</h1>
        <p class="text-muted">High-speed physical circulation: check out, check in, and extend patron loans.</p>
      </div>
      <div class="flex gap-3">
        <a routerLink="loans" class="btn btn-secondary">
          <app-button variant="secondary">View Active Loans</app-button>
        </a>
        <a routerLink="overdue" class="btn btn-outline-danger">
          <app-button variant="danger">Overdue Tracker</app-button>
        </a>
      </div>
    </div>

    <!-- Quick Stats Metric Bar -->
    <div class="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Active Loans</span>
        <div class="text-2xl font-bold text-blue-600 mt-1">{{ stats()?.totalActiveLoans ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Overdue Items</span>
        <div class="text-2xl font-bold text-red-600 mt-1">{{ stats()?.totalOverdueLoans ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Issued Today</span>
        <div class="text-2xl font-bold text-green-600 mt-1">{{ stats()?.totalIssuedToday ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Returned Today</span>
        <div class="text-2xl font-bold text-purple-600 mt-1">{{ stats()?.totalReturnedToday ?? 0 }}</div>
      </div>
    </div>

    <!-- Main Circulation Tabs -->
    <app-card title="Circulation Terminal" class="mb-6">
      <div class="terminal-tabs flex border-b border-gray-200 dark:border-gray-700 mb-6">
        <button
          type="button"
          (click)="activeTab.set('issue')"
          [class.border-blue-600]="activeTab() === 'issue'"
          [class.text-blue-600]="activeTab() === 'issue'"
          class="py-3 px-6 font-medium text-sm border-b-2 border-transparent hover:text-blue-500 transition-colors"
        >
          Check Out (Issue)
        </button>
        <button
          type="button"
          (click)="activeTab.set('return')"
          [class.border-blue-600]="activeTab() === 'return'"
          [class.text-blue-600]="activeTab() === 'return'"
          class="py-3 px-6 font-medium text-sm border-b-2 border-transparent hover:text-blue-500 transition-colors"
        >
          Check In (Return)
        </button>
        <button
          type="button"
          (click)="activeTab.set('renew')"
          [class.border-blue-600]="activeTab() === 'renew'"
          [class.text-blue-600]="activeTab() === 'renew'"
          class="py-3 px-6 font-medium text-sm border-b-2 border-transparent hover:text-blue-500 transition-colors"
        >
          Renew Loan
        </button>
      </div>

      <!-- TAB 1: ISSUE WORKFLOW -->
      <div *ngIf="activeTab() === 'issue'" class="workflow-container space-y-6">
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <!-- Patron Scan -->
          <div class="border rounded-lg p-4 bg-gray-50 dark:bg-gray-900/50">
            <h3 class="font-semibold text-base mb-3 flex items-center gap-2">
              <span class="w-6 h-6 rounded-full bg-blue-100 text-blue-700 flex items-center justify-center text-xs font-bold">1</span>
              Patron Identification
            </h3>
            <div class="space-y-3">
              <div>
                <label class="block text-sm font-medium mb-1">Patron Barcode / Membership Number</label>
                <div class="flex gap-2">
                  <input
                    type="text"
                    [(ngModel)]="issueForm.memberBarcodeOrNumber"
                    (keyup.enter)="verifyPatron()"
                    placeholder="Scan card or enter MEM-..."
                    class="form-control flex-1"
                  />
                  <app-button variant="secondary" (clicked)="verifyPatron()">Lookup</app-button>
                </div>
              </div>

              <!-- Eligibility Card -->
              <div *ngIf="eligibility()" class="mt-4 p-3 rounded-lg border text-sm"
                   [ngClass]="eligibility()?.isEligible ? 'bg-green-50 border-green-200 text-green-900' : 'bg-red-50 border-red-200 text-red-900'">
                <div class="font-bold text-base mb-1">{{ eligibility()?.fullName }} ({{ eligibility()?.membershipNumber }})</div>
                <div>Status: <span class="font-semibold">{{ eligibility()?.status }}</span></div>
                <div>Borrowing Limit: {{ eligibility()?.currentActiveLoans }} / {{ eligibility()?.maxAllowedLoans }} active</div>
                <div>Fines: {{ eligibility()?.outstandingFineBalance | currency }}</div>
                <div *ngIf="eligibility()?.ineligibilityReasons?.length" class="mt-2 text-red-700 font-medium">
                  Reasons:
                  <ul class="list-disc ml-5">
                    <li *ngFor="let r of eligibility()?.ineligibilityReasons">{{ r }}</li>
                  </ul>
                </div>
              </div>
            </div>
          </div>

          <!-- Book Item Scan -->
          <div class="border rounded-lg p-4 bg-gray-50 dark:bg-gray-900/50">
            <h3 class="font-semibold text-base mb-3 flex items-center gap-2">
              <span class="w-6 h-6 rounded-full bg-blue-100 text-blue-700 flex items-center justify-center text-xs font-bold">2</span>
              Physical Item Scan
            </h3>
            <div class="space-y-3">
              <div>
                <label class="block text-sm font-medium mb-1">Copy Barcode / Accession Number</label>
                <input
                  type="text"
                  [(ngModel)]="issueForm.copyBarcode"
                  placeholder="Scan copy barcode..."
                  class="form-control w-full"
                />
              </div>

              <div>
                <label class="block text-sm font-medium mb-1">Due Date Override (Optional)</label>
                <input
                  type="date"
                  [(ngModel)]="issueForm.dueDateOverride"
                  class="form-control w-full"
                />
              </div>

              <div>
                <label class="block text-sm font-medium mb-1">Issue Notes (Optional)</label>
                <input
                  type="text"
                  [(ngModel)]="issueForm.notes"
                  placeholder="Special handling instructions..."
                  class="form-control w-full"
                />
              </div>
            </div>
          </div>
        </div>

        <div class="flex justify-end pt-4 border-t">
          <app-button
            variant="primary"
            [disabled]="isSubmitting() || !issueForm.memberBarcodeOrNumber || !issueForm.copyBarcode"
            (clicked)="submitIssue()"
          >
            {{ isSubmitting() ? 'Processing...' : 'Complete Check Out' }}
          </app-button>
        </div>
      </div>

      <!-- TAB 2: RETURN WORKFLOW -->
      <div *ngIf="activeTab() === 'return'" class="workflow-container space-y-6">
        <div class="max-w-2xl mx-auto space-y-4">
          <div>
            <label class="block text-sm font-medium mb-1">Scan Returned Book Barcode</label>
            <input
              type="text"
              [(ngModel)]="returnForm.copyBarcode"
              (keyup.enter)="submitReturn()"
              placeholder="Scan item barcode to check in..."
              class="form-control w-full text-lg p-3"
            />
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium mb-1">Condition on Return</label>
              <select [(ngModel)]="returnForm.conditionOnReturn" class="form-control w-full">
                <option value="Good">Good / Standard</option>
                <option value="Fair">Fair / Normal Wear</option>
                <option value="Damaged">Damaged (Requires Repair)</option>
                <option value="Lost">Lost by Patron</option>
              </select>
            </div>

            <div>
              <label class="block text-sm font-medium mb-1">Damage Assessment Fee ($)</label>
              <input
                type="number"
                step="0.50"
                min="0"
                [(ngModel)]="returnForm.damageFee"
                placeholder="0.00"
                class="form-control w-full"
              />
            </div>
          </div>

          <div>
            <label class="block text-sm font-medium mb-1">Inspection Notes</label>
            <textarea
              [(ngModel)]="returnForm.notes"
              rows="2"
              placeholder="Notes on return condition or damages..."
              class="form-control w-full"
            ></textarea>
          </div>

          <div class="pt-4 flex justify-end">
            <app-button
              variant="primary"
              [disabled]="isSubmitting() || !returnForm.copyBarcode"
              (clicked)="submitReturn()"
            >
              {{ isSubmitting() ? 'Processing Check In...' : 'Confirm Return & Check In' }}
            </app-button>
          </div>
        </div>
      </div>

      <!-- TAB 3: RENEWAL WORKFLOW -->
      <div *ngIf="activeTab() === 'renew'" class="workflow-container space-y-6">
        <div class="max-w-xl mx-auto space-y-4">
          <div>
            <label class="block text-sm font-medium mb-1">Book Copy Barcode</label>
            <input
              type="text"
              [(ngModel)]="renewForm.copyBarcode"
              placeholder="Scan barcode of book to renew..."
              class="form-control w-full"
            />
          </div>

          <div>
            <label class="block text-sm font-medium mb-1">Extension Due Date (Optional Override)</label>
            <input
              type="date"
              [(ngModel)]="renewForm.newDueDateOverride"
              class="form-control w-full"
            />
          </div>

          <div>
            <label class="block text-sm font-medium mb-1">Renewal Notes</label>
            <input
              type="text"
              [(ngModel)]="renewForm.notes"
              placeholder="Reason for renewal..."
              class="form-control w-full"
            />
          </div>

          <div class="pt-4 flex justify-end">
            <app-button
              variant="primary"
              [disabled]="isSubmitting() || !renewForm.copyBarcode"
              (clicked)="submitRenew()"
            >
              {{ isSubmitting() ? 'Processing...' : 'Extend Loan (Renew)' }}
            </app-button>
          </div>
        </div>
      </div>
    </app-card>

    <!-- Last Action Feedback Card -->
    <div *ngIf="lastActionLoan()" class="bg-blue-50 dark:bg-blue-950/40 border border-blue-200 dark:border-blue-800 rounded-lg p-5">
      <div class="flex items-start justify-between">
        <div>
          <span class="inline-block px-2.5 py-0.5 rounded-full text-xs font-semibold uppercase bg-blue-100 text-blue-800 mb-2">
            Recent Circulation Action: {{ lastActionType() }}
          </span>
          <h4 class="text-lg font-bold text-blue-900 dark:text-blue-100">{{ lastActionLoan()?.bookTitle }}</h4>
          <p class="text-sm text-blue-800 dark:text-blue-200 mt-1">
            Barcode: <span class="font-mono">{{ lastActionLoan()?.copyBarcode }}</span> | 
            Patron: <span class="font-semibold">{{ lastActionLoan()?.memberName }}</span> ({{ lastActionLoan()?.membershipNumber }})
          </p>
          <p class="text-xs text-blue-700 dark:text-blue-300 mt-1">
            Due Date: <span class="font-semibold">{{ lastActionLoan()?.dueDateUtc | date:'mediumDate' }}</span> | 
            Status: <span class="font-semibold">{{ lastActionLoan()?.status }}</span> | 
            Renewals: {{ lastActionLoan()?.renewalCount }}
          </p>
        </div>
        <button
          type="button"
          (click)="lastActionLoan.set(null)"
          class="text-blue-500 hover:text-blue-700 font-bold"
        >
          ✕
        </button>
      </div>
    </div>
  `
})
export class CirculationDeskComponent implements OnInit {
  private readonly circulationService = inject(CirculationService);
  private readonly memberService = inject(MemberService);
  private readonly toast = inject(ToastService);

  readonly breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Circulation', url: '/circulation' },
    { label: 'Circulation Desk' }
  ];

  readonly activeTab = signal<'issue' | 'return' | 'renew'>('issue');
  readonly stats = signal<CirculationStats | null>(null);
  readonly isSubmitting = signal(false);
  readonly eligibility = signal<MemberEligibility | null>(null);

  readonly lastActionLoan = signal<Loan | null>(null);
  readonly lastActionType = signal<string>('');

  issueForm: IssueBookRequest = {
    memberBarcodeOrNumber: '',
    copyBarcode: '',
    notes: ''
  };

  returnForm: ReturnBookRequest = {
    copyBarcode: '',
    conditionOnReturn: 'Good',
    damageNoted: false,
    damageFee: 0,
    notes: ''
  };

  renewForm: RenewLoanRequest = {
    copyBarcode: '',
    notes: ''
  };

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.circulationService.getStats().subscribe({
      next: data => this.stats.set(data),
      error: () => {}
    });
  }

  verifyPatron(): void {
    if (!this.issueForm.memberBarcodeOrNumber) return;
    const search = this.issueForm.memberBarcodeOrNumber.trim();
    this.memberService.getMemberByNumber(search).subscribe({
      next: member => {
        this.memberService.validateEligibility(member.id).subscribe({
          next: el => this.eligibility.set(el),
          error: () => this.toast.error('Could not verify patron eligibility.')
        });
      },
      error: () => {
        // Try looking up by barcode
        this.memberService.getMemberByBarcode(search).subscribe({
          next: member => {
            this.memberService.validateEligibility(member.id).subscribe({
              next: el => this.eligibility.set(el),
              error: () => this.toast.error('Could not verify patron eligibility.')
            });
          },
          error: () => {
            this.toast.error('Patron not found with barcode or number: ' + search);
            this.eligibility.set(null);
          }
        });
      }
    });
  }

  submitIssue(): void {
    if (!this.issueForm.memberBarcodeOrNumber || !this.issueForm.copyBarcode) return;
    this.isSubmitting.set(true);

    this.circulationService.issueBook(this.issueForm).subscribe({
      next: loan => {
        this.isSubmitting.set(false);
        this.lastActionLoan.set(loan);
        this.lastActionType.set('Check Out (Issue)');
        this.toast.success(`Book "${loan.bookTitle}" checked out to ${loan.memberName}`);
        this.issueForm.copyBarcode = '';
        this.issueForm.notes = '';
        this.loadStats();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Failed to issue book';
        this.toast.error(msg);
      }
    });
  }

  submitReturn(): void {
    if (!this.returnForm.copyBarcode) return;
    this.isSubmitting.set(true);

    this.circulationService.returnBook(this.returnForm).subscribe({
      next: loan => {
        this.isSubmitting.set(false);
        this.lastActionLoan.set(loan);
        this.lastActionType.set('Check In (Return)');
        this.toast.success(`Book "${loan.bookTitle}" returned successfully`);
        this.returnForm.copyBarcode = '';
        this.returnForm.notes = '';
        this.returnForm.damageFee = 0;
        this.returnForm.conditionOnReturn = 'Good';
        this.loadStats();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Failed to process return';
        this.toast.error(msg);
      }
    });
  }

  submitRenew(): void {
    if (!this.renewForm.copyBarcode) return;
    this.isSubmitting.set(true);

    this.circulationService.renewLoan(this.renewForm).subscribe({
      next: loan => {
        this.isSubmitting.set(false);
        this.lastActionLoan.set(loan);
        this.lastActionType.set('Loan Extension (Renewal)');
        this.toast.success(`Loan extended for "${loan.bookTitle}". New due date: ${new Date(loan.dueDateUtc).toLocaleDateString()}`);
        this.renewForm.copyBarcode = '';
        this.renewForm.notes = '';
        this.loadStats();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Failed to renew loan';
        this.toast.error(msg);
      }
    });
  }
}
