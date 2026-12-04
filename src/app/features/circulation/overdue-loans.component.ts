import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CirculationService } from '../../core/services/circulation.service';
import { Loan, LoanFilterRequest } from '../../core/models/circulation.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-overdue-loans',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold text-red-700">Overdue Tracking Desk</h1>
        <p class="text-muted">Monitor delayed physical returns, review patron arrears, and run overdue batch checks.</p>
      </div>
      <div class="flex gap-3">
        <app-button
          variant="danger"
          [disabled]="isProcessing()"
          (clicked)="runBatchSweep()"
        >
          {{ isProcessing() ? 'Running Sweep...' : '⚡ Run Overdue Detection Sweep' }}
        </app-button>
        <a routerLink="/circulation" class="btn btn-secondary">
          <app-button variant="secondary">Circulation Desk</app-button>
        </a>
      </div>
    </div>

    <!-- Overdue Table -->
    <app-card title="Overdue Loan Items">
      <div class="overflow-x-auto">
        <table class="table w-full text-left border-collapse">
          <thead>
            <tr class="border-b bg-red-50 dark:bg-red-950/20 text-xs font-semibold uppercase text-red-700">
              <th class="p-3">Barcode</th>
              <th class="p-3">Book Title</th>
              <th class="p-3">Patron Name & Number</th>
              <th class="p-3">Email</th>
              <th class="p-3">Due Date</th>
              <th class="p-3">Days Past Due</th>
              <th class="p-3 text-right">Quick Return</th>
            </tr>
          </thead>
          <tbody class="divide-y text-sm">
            <tr *ngIf="isLoading()">
              <td colspan="7" class="text-center p-6 text-gray-500">Checking for overdue loans...</td>
            </tr>
            <tr *ngIf="!isLoading() && overdueLoans().length === 0">
              <td colspan="7" class="text-center p-6 text-green-600 font-semibold">
                ✓ Excellent! No items are currently marked overdue.
              </td>
            </tr>
            <tr *ngFor="let loan of overdueLoans()" class="hover:bg-red-50/40">
              <td class="p-3 font-mono font-medium">{{ loan.copyBarcode }}</td>
              <td class="p-3 font-semibold">{{ loan.bookTitle }}</td>
              <td class="p-3">
                <div>{{ loan.memberName }}</div>
                <div class="text-xs text-gray-400 font-mono">{{ loan.membershipNumber }}</div>
              </td>
              <td class="p-3 text-gray-500">{{ loan.memberEmail }}</td>
              <td class="p-3 font-medium text-red-600">{{ loan.dueDateUtc | date:'shortDate' }}</td>
              <td class="p-3">
                <span class="px-2 py-0.5 rounded-full text-xs font-bold bg-red-100 text-red-800">
                  +{{ loan.overdueDays }} days
                </span>
              </td>
              <td class="p-3 text-right">
                <button
                  (click)="returnOverdueItem(loan)"
                  class="px-3 py-1 text-xs font-semibold rounded bg-red-600 text-white hover:bg-red-700"
                >
                  Check In
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </app-card>
  `
})
export class OverdueLoansComponent implements OnInit {
  private readonly circulationService = inject(CirculationService);
  private readonly toast = inject(ToastService);

  readonly breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Circulation', url: '/circulation' },
    { label: 'Overdue Tracker' }
  ];

  readonly overdueLoans = signal<Loan[]>([]);
  readonly isLoading = signal(false);
  readonly isProcessing = signal(false);

  ngOnInit(): void {
    this.loadOverdue();
  }

  loadOverdue(): void {
    this.isLoading.set(true);
    this.circulationService.getOverdueLoans({ pageSize: 50 }).subscribe({
      next: paged => {
        this.isLoading.set(false);
        this.overdueLoans.set(paged.items);
      },
      error: () => {
        this.isLoading.set(false);
        this.toast.error('Failed to load overdue items.');
      }
    });
  }

  runBatchSweep(): void {
    this.isProcessing.set(true);
    this.circulationService.processOverdue().subscribe({
      next: count => {
        this.isProcessing.set(false);
        this.toast.success(`Overdue sweep completed. Updated ${count} loan records.`);
        this.loadOverdue();
      },
      error: () => {
        this.isProcessing.set(false);
        this.toast.error('Failed to run overdue batch detection.');
      }
    });
  }

  returnOverdueItem(loan: Loan): void {
    this.circulationService.returnBook({
      loanId: loan.id,
      conditionOnReturn: 'Good',
      damageNoted: false,
      damageFee: 0
    }).subscribe({
      next: updated => {
        this.toast.success(`Overdue item "${updated.bookTitle}" returned successfully.`);
        this.loadOverdue();
      },
      error: err => {
        const msg = err.error?.detail || err.error?.title || 'Failed to check in item';
        this.toast.error(msg);
      }
    });
  }
}
