import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CirculationService } from '../../core/services/circulation.service';
import { Loan, LoanFilterRequest, PagedList } from '../../core/models/circulation.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-active-loans',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold">Active & Historical Loans</h1>
        <p class="text-muted">Track loan lifecycles, due dates, renewal counts, and check-in status.</p>
      </div>
      <div class="flex gap-3">
        <a routerLink="/circulation" class="btn btn-primary">
          <app-button variant="primary">Circulation Desk</app-button>
        </a>
      </div>
    </div>

    <!-- Filter Bar -->
    <app-card title="Search & Filter Loans" class="mb-6">
      <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
        <div>
          <label class="block text-sm font-medium mb-1">Search Term</label>
          <input
            type="text"
            [(ngModel)]="filter.searchTerm"
            (keyup.enter)="loadLoans()"
            placeholder="Barcode, Title, Patron, MEM-..."
            class="form-control w-full"
          />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Status</label>
          <select [(ngModel)]="filter.status" (change)="loadLoans()" class="form-control w-full">
            <option value="">All Statuses</option>
            <option value="Active">Active</option>
            <option value="Overdue">Overdue</option>
            <option value="Returned">Returned</option>
          </select>
        </div>
        <div class="flex items-end gap-2 md:col-span-2">
          <app-button variant="primary" (clicked)="loadLoans()">Search</app-button>
          <app-button variant="secondary" (clicked)="resetFilters()">Reset</app-button>
        </div>
      </div>
    </app-card>

    <!-- Loans Data Table -->
    <app-card title="Loan Records">
      <div class="overflow-x-auto">
        <table class="table w-full text-left border-collapse">
          <thead>
            <tr class="border-b bg-gray-50 dark:bg-gray-800 text-xs font-semibold uppercase text-gray-500">
              <th class="p-3">Barcode</th>
              <th class="p-3">Book Title</th>
              <th class="p-3">Patron</th>
              <th class="p-3">Issue Date</th>
              <th class="p-3">Due Date</th>
              <th class="p-3">Renewals</th>
              <th class="p-3">Status</th>
              <th class="p-3 text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y text-sm">
            <tr *ngIf="isLoading()">
              <td colspan="8" class="text-center p-6 text-gray-500">Loading loan records...</td>
            </tr>
            <tr *ngIf="!isLoading() && loans().length === 0">
              <td colspan="8" class="text-center p-6 text-gray-500">No circulation loans found matching criteria.</td>
            </tr>
            <tr *ngFor="let loan of loans()" class="hover:bg-gray-50 dark:hover:bg-gray-800/50">
              <td class="p-3 font-mono font-medium">{{ loan.copyBarcode }}</td>
              <td class="p-3">
                <div class="font-semibold">{{ loan.bookTitle }}</div>
                <div class="text-xs text-gray-400">Branch: {{ loan.branchName }}</div>
              </td>
              <td class="p-3">
                <div>{{ loan.memberName }}</div>
                <div class="text-xs text-gray-400 font-mono">{{ loan.membershipNumber }}</div>
              </td>
              <td class="p-3">{{ loan.issueDateUtc | date:'shortDate' }}</td>
              <td class="p-3" [class.text-red-600]="loan.isOverdue">
                <div class="font-medium">{{ loan.dueDateUtc | date:'shortDate' }}</div>
                <span *ngIf="loan.isOverdue" class="text-xs font-bold text-red-500">Overdue ({{ loan.overdueDays }}d)</span>
              </td>
              <td class="p-3">{{ loan.renewalCount }} / {{ loan.maxRenewalsAllowed }}</td>
              <td class="p-3">
                <span
                  class="px-2 py-1 text-xs rounded-full font-medium"
                  [ngClass]="{
                    'bg-green-100 text-green-800': loan.status === 'Active' && !loan.isOverdue,
                    'bg-red-100 text-red-800': loan.status === 'Overdue' || loan.isOverdue,
                    'bg-gray-100 text-gray-800': loan.status === 'Returned'
                  }"
                >
                  {{ loan.isOverdue ? 'Overdue' : loan.status }}
                </span>
              </td>
              <td class="p-3 text-right space-x-2">
                <button
                  *ngIf="loan.status === 'Active' || loan.status === 'Overdue'"
                  (click)="quickRenew(loan)"
                  class="px-2.5 py-1 text-xs font-semibold rounded bg-blue-50 text-blue-700 hover:bg-blue-100 border border-blue-200"
                >
                  Renew
                </button>
                <button
                  *ngIf="loan.status === 'Active' || loan.status === 'Overdue'"
                  (click)="quickReturn(loan)"
                  class="px-2.5 py-1 text-xs font-semibold rounded bg-green-50 text-green-700 hover:bg-green-100 border border-green-200"
                >
                  Check In
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Pagination -->
      <div *ngIf="totalPages() > 1" class="flex justify-between items-center mt-4 pt-4 border-t">
        <span class="text-sm text-gray-500">
          Showing page {{ filter.pageNumber }} of {{ totalPages() }} ({{ totalCount() }} items)
        </span>
        <div class="flex gap-2">
          <app-button
            variant="secondary"
            [disabled]="filter.pageNumber === 1"
            (clicked)="changePage(filter.pageNumber! - 1)"
          >
            Previous
          </app-button>
          <app-button
            variant="secondary"
            [disabled]="filter.pageNumber === totalPages()"
            (clicked)="changePage(filter.pageNumber! + 1)"
          >
            Next
          </app-button>
        </div>
      </div>
    </app-card>
  `
})
export class ActiveLoansComponent implements OnInit {
  private readonly circulationService = inject(CirculationService);
  private readonly toast = inject(ToastService);

  readonly breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Circulation', url: '/circulation' },
    { label: 'Active Loans' }
  ];

  readonly loans = signal<Loan[]>([]);
  readonly isLoading = signal(false);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);

  filter: LoanFilterRequest = {
    searchTerm: '',
    status: '',
    pageNumber: 1,
    pageSize: 10
  };

  ngOnInit(): void {
    this.loadLoans();
  }

  loadLoans(): void {
    this.isLoading.set(true);
    this.circulationService.getLoans(this.filter).subscribe({
      next: paged => {
        this.isLoading.set(false);
        this.loans.set(paged.items);
        this.totalCount.set(paged.totalCount);
        this.totalPages.set(paged.totalPages);
      },
      error: () => {
        this.isLoading.set(false);
        this.toast.error('Failed to load loans.');
      }
    });
  }

  resetFilters(): void {
    this.filter = {
      searchTerm: '',
      status: '',
      pageNumber: 1,
      pageSize: 10
    };
    this.loadLoans();
  }

  changePage(newPage: number): void {
    this.filter.pageNumber = newPage;
    this.loadLoans();
  }

  quickRenew(loan: Loan): void {
    this.circulationService.renewLoan({ loanId: loan.id }).subscribe({
      next: updated => {
        this.toast.success(`Loan extended for "${updated.bookTitle}"`);
        this.loadLoans();
      },
      error: err => {
        const msg = err.error?.detail || err.error?.title || 'Could not renew loan';
        this.toast.error(msg);
      }
    });
  }

  quickReturn(loan: Loan): void {
    this.circulationService.returnBook({
      loanId: loan.id,
      conditionOnReturn: 'Good',
      damageNoted: false,
      damageFee: 0
    }).subscribe({
      next: updated => {
        this.toast.success(`Book "${updated.bookTitle}" returned successfully`);
        this.loadLoans();
      },
      error: err => {
        const msg = err.error?.detail || err.error?.title || 'Could not check in book';
        this.toast.error(msg);
      }
    });
  }
}
