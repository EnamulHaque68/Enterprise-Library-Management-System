import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ReservationService } from '../../core/services/reservation.service';
import { MemberService } from '../../core/services/member.service';
import { CatalogService } from '../../core/services/catalog.service';
import {
  Reservation,
  ReservationStats,
  CreateReservationRequest,
  AllocateReservationRequest,
  CancelReservationRequest,
  FulfillReservationRequest,
  ReservationFilterRequest
} from '../../core/models/reservation.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-reservations-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold">Reservation & Queue Management</h1>
        <p class="text-muted">Manage title reservations, queue ordering, physical copy allocations, and hold shelf pickups.</p>
      </div>
      <div class="flex gap-3">
        <app-button variant="secondary" (clicked)="showCreateModal.set(true)">
          + Place Reservation
        </app-button>
        <a routerLink="ready-for-pickup" class="btn btn-primary">
          <app-button variant="primary">Hold Shelf (Ready for Pickup)</app-button>
        </a>
        <app-button variant="danger" [disabled]="isSweeping()" (clicked)="runExpirySweep()">
          {{ isSweeping() ? 'Sweeping...' : 'Sweep Expired Holds' }}
        </app-button>
      </div>
    </div>

    <!-- KPI Metric Cards -->
    <div class="grid grid-cols-2 md:grid-cols-5 gap-4 mb-6">
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Waiting in Queue</span>
        <div class="text-2xl font-bold text-blue-600 mt-1">{{ stats()?.totalQueued ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Ready on Shelf</span>
        <div class="text-2xl font-bold text-purple-600 mt-1">{{ stats()?.totalReadyForPickup ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Fulfilled Today</span>
        <div class="text-2xl font-bold text-green-600 mt-1">{{ stats()?.totalFulfilledToday ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Cancelled</span>
        <div class="text-2xl font-bold text-gray-600 mt-1">{{ stats()?.totalCancelled ?? 0 }}</div>
      </div>
      <div class="bg-white dark:bg-gray-800 p-4 rounded-lg shadow-sm border border-gray-100 dark:border-gray-700">
        <span class="text-xs font-semibold text-gray-500 uppercase tracking-wider">Expired Holds</span>
        <div class="text-2xl font-bold text-red-600 mt-1">{{ stats()?.totalExpired ?? 0 }}</div>
      </div>
    </div>

    <!-- Filter Bar -->
    <app-card title="Search & Filter Queue" class="mb-6">
      <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
        <div>
          <label class="block text-sm font-medium mb-1">Search Keyword</label>
          <input
            type="text"
            [(ngModel)]="filter.searchTerm"
            (keyup.enter)="loadReservations()"
            placeholder="Title, Patron Name, MEM-..."
            class="form-control w-full"
          />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Status</label>
          <select [(ngModel)]="filter.status" (change)="loadReservations()" class="form-control w-full">
            <option value="">All Statuses</option>
            <option value="Queued">Queued (Waiting)</option>
            <option value="ReadyForPickup">Ready for Pickup</option>
            <option value="Fulfilled">Fulfilled</option>
            <option value="Cancelled">Cancelled</option>
            <option value="Expired">Expired</option>
          </select>
        </div>
        <div class="flex items-center gap-2 pt-6">
          <input
            type="checkbox"
            id="activeOnly"
            [(ngModel)]="filter.activeOnly"
            (change)="loadReservations()"
            class="rounded border-gray-300"
          />
          <label for="activeOnly" class="text-sm font-medium">Active Only (Queued / Ready)</label>
        </div>
        <div class="flex items-end gap-2">
          <app-button variant="primary" (clicked)="loadReservations()">Search</app-button>
          <app-button variant="secondary" (clicked)="resetFilters()">Reset</app-button>
        </div>
      </div>
    </app-card>

    <!-- Reservations Table -->
    <app-card title="Reservation Queue Records">
      <div class="overflow-x-auto">
        <table class="table w-full text-left border-collapse">
          <thead>
            <tr class="border-b bg-gray-50 dark:bg-gray-800 text-xs font-semibold uppercase text-gray-500">
              <th class="p-3">Position</th>
              <th class="p-3">Book Title</th>
              <th class="p-3">Patron Name & Number</th>
              <th class="p-3">Reserved Date</th>
              <th class="p-3">Status</th>
              <th class="p-3">Allocated Copy / Shelf</th>
              <th class="p-3 text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y text-sm">
            <tr *ngIf="isLoading()">
              <td colspan="7" class="text-center p-6 text-gray-500">Loading reservations...</td>
            </tr>
            <tr *ngIf="!isLoading() && reservations().length === 0">
              <td colspan="7" class="text-center p-6 text-gray-500">No reservation records found.</td>
            </tr>
            <tr *ngFor="let res of reservations()" class="hover:bg-gray-50 dark:hover:bg-gray-800/50">
              <td class="p-3">
                <span class="inline-flex items-center justify-center w-7 h-7 rounded-full font-bold text-xs"
                      [ngClass]="res.status === 'Queued' ? 'bg-blue-100 text-blue-800' : 'bg-gray-100 text-gray-600'">
                  #{{ res.queuePosition }}
                </span>
              </td>
              <td class="p-3">
                <div class="font-semibold">{{ res.bookTitle }}</div>
                <div class="text-xs text-gray-400">Branch: {{ res.branchName }}</div>
              </td>
              <td class="p-3">
                <div>{{ res.memberName }}</div>
                <div class="text-xs text-gray-400 font-mono">{{ res.membershipNumber }}</div>
              </td>
              <td class="p-3">{{ res.reservedDateUtc | date:'shortDate' }}</td>
              <td class="p-3">
                <span
                  class="px-2.5 py-1 text-xs rounded-full font-medium"
                  [ngClass]="{
                    'bg-blue-100 text-blue-800': res.status === 'Queued',
                    'bg-purple-100 text-purple-800': res.status === 'ReadyForPickup' || res.status === 'Allocated',
                    'bg-green-100 text-green-800': res.status === 'Fulfilled',
                    'bg-gray-100 text-gray-800': res.status === 'Cancelled',
                    'bg-red-100 text-red-800': res.status === 'Expired'
                  }"
                >
                  {{ res.status }}
                </span>
              </td>
              <td class="p-3">
                <div *ngIf="res.allocatedCopyBarcode" class="font-mono text-xs font-semibold text-purple-700">
                  Barcode: {{ res.allocatedCopyBarcode }}
                </div>
                <div *ngIf="res.pickupDeadlineUtc" class="text-xs text-red-500">
                  Pickup by: {{ res.pickupDeadlineUtc | date:'shortDate' }}
                </div>
                <span *ngIf="!res.allocatedCopyBarcode" class="text-xs text-gray-400">Awaiting available copy</span>
              </td>
              <td class="p-3 text-right space-x-2">
                <button
                  *ngIf="res.status === 'Queued'"
                  (click)="openAllocateModal(res)"
                  class="px-2.5 py-1 text-xs font-semibold rounded bg-purple-50 text-purple-700 hover:bg-purple-100 border border-purple-200"
                >
                  Allocate Copy
                </button>
                <button
                  *ngIf="res.status === 'ReadyForPickup' || res.status === 'Allocated'"
                  (click)="fulfillPickup(res)"
                  class="px-2.5 py-1 text-xs font-semibold rounded bg-green-50 text-green-700 hover:bg-green-100 border border-green-200"
                >
                  Confirm Pickup
                </button>
                <button
                  *ngIf="res.status === 'Queued' || res.status === 'ReadyForPickup'"
                  (click)="openCancelModal(res)"
                  class="px-2.5 py-1 text-xs font-semibold rounded bg-red-50 text-red-700 hover:bg-red-100 border border-red-200"
                >
                  Cancel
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

    <!-- MODAL 1: CREATE RESERVATION -->
    <div *ngIf="showCreateModal()" class="fixed inset-0 z-50 bg-black/50 flex items-center justify-center p-4">
      <div class="bg-white dark:bg-gray-800 rounded-lg max-w-lg w-full p-6 shadow-xl space-y-4">
        <h3 class="text-lg font-bold">Place Title Reservation</h3>
        <p class="text-xs text-gray-500">Reserve a book title for an active patron and assign their queue position.</p>

        <div>
          <label class="block text-sm font-medium mb-1">Book Title ID / Search</label>
          <input
            type="text"
            [(ngModel)]="createForm.bookId"
            placeholder="Book GUID..."
            class="form-control w-full"
          />
        </div>

        <div>
          <label class="block text-sm font-medium mb-1">Patron Barcode or Membership Number</label>
          <input
            type="text"
            [(ngModel)]="createForm.memberBarcodeOrNumber"
            placeholder="MEM-... or CARD-..."
            class="form-control w-full"
          />
        </div>

        <div>
          <label class="block text-sm font-medium mb-1">Notes (Optional)</label>
          <input
            type="text"
            [(ngModel)]="createForm.notes"
            placeholder="Special reservation instructions..."
            class="form-control w-full"
          />
        </div>

        <div class="flex justify-end gap-2 pt-4 border-t">
          <app-button variant="secondary" (clicked)="showCreateModal.set(false)">Cancel</app-button>
          <app-button variant="primary" [disabled]="isSubmitting() || !createForm.bookId || !createForm.memberBarcodeOrNumber" (clicked)="submitCreate()">
            {{ isSubmitting() ? 'Submitting...' : 'Confirm Reservation' }}
          </app-button>
        </div>
      </div>
    </div>

    <!-- MODAL 2: ALLOCATE PHYSICAL COPY -->
    <div *ngIf="showAllocateModal()" class="fixed inset-0 z-50 bg-black/50 flex items-center justify-center p-4">
      <div class="bg-white dark:bg-gray-800 rounded-lg max-w-md w-full p-6 shadow-xl space-y-4">
        <h3 class="text-lg font-bold">Allocate Physical Copy</h3>
        <p class="text-xs text-gray-500">Assign an available copy to reservation #{{ activeRes()?.id }} ({{ activeRes()?.bookTitle }}).</p>

        <div>
          <label class="block text-sm font-medium mb-1">Physical Copy Barcode (Leave empty to auto-pick)</label>
          <input
            type="text"
            [(ngModel)]="allocateForm.copyBarcode"
            placeholder="Scan available copy barcode..."
            class="form-control w-full"
          />
        </div>

        <div>
          <label class="block text-sm font-medium mb-1">Hold Shelf Duration (Days)</label>
          <input
            type="number"
            min="1"
            max="14"
            [(ngModel)]="allocateForm.holdDurationDays"
            class="form-control w-full"
          />
        </div>

        <div class="flex justify-end gap-2 pt-4 border-t">
          <app-button variant="secondary" (clicked)="showAllocateModal.set(false)">Cancel</app-button>
          <app-button variant="primary" [disabled]="isSubmitting()" (clicked)="submitAllocate()">
            {{ isSubmitting() ? 'Allocating...' : 'Allocate & Move to Shelf' }}
          </app-button>
        </div>
      </div>
    </div>

    <!-- MODAL 3: CANCEL RESERVATION -->
    <div *ngIf="showCancelModal()" class="fixed inset-0 z-50 bg-black/50 flex items-center justify-center p-4">
      <div class="bg-white dark:bg-gray-800 rounded-lg max-w-md w-full p-6 shadow-xl space-y-4">
        <h3 class="text-lg font-bold text-red-600">Cancel Reservation</h3>
        <p class="text-xs text-gray-500">Provide an audit reason for cancelling reservation for {{ activeRes()?.memberName }}.</p>

        <div>
          <label class="block text-sm font-medium mb-1">Cancellation Reason</label>
          <textarea
            [(ngModel)]="cancelReason"
            rows="3"
            placeholder="Patron request, item not needed, etc."
            class="form-control w-full"
          ></textarea>
        </div>

        <div class="flex justify-end gap-2 pt-4 border-t">
          <app-button variant="secondary" (clicked)="showCancelModal.set(false)">Close</app-button>
          <app-button variant="danger" [disabled]="isSubmitting()" (clicked)="submitCancel()">
            {{ isSubmitting() ? 'Cancelling...' : 'Confirm Cancellation' }}
          </app-button>
        </div>
      </div>
    </div>
  `
})
export class ReservationsDashboardComponent implements OnInit {
  private readonly reservationService = inject(ReservationService);
  private readonly toast = inject(ToastService);

  readonly breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Circulation', url: '/circulation' },
    { label: 'Reservations & Queue' }
  ];

  readonly reservations = signal<Reservation[]>([]);
  readonly stats = signal<ReservationStats | null>(null);
  readonly isLoading = signal(false);
  readonly isSubmitting = signal(false);
  readonly isSweeping = signal(false);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);

  readonly showCreateModal = signal(false);
  readonly showAllocateModal = signal(false);
  readonly showCancelModal = signal(false);
  readonly activeRes = signal<Reservation | null>(null);

  filter: ReservationFilterRequest = {
    searchTerm: '',
    status: '',
    activeOnly: false,
    pageNumber: 1,
    pageSize: 10
  };

  createForm: CreateReservationRequest = {
    bookId: '',
    memberBarcodeOrNumber: '',
    notes: ''
  };

  allocateForm: AllocateReservationRequest = {
    copyBarcode: '',
    holdDurationDays: 3
  };

  cancelReason = 'Cancelled by patron request';

  ngOnInit(): void {
    this.loadStats();
    this.loadReservations();
  }

  loadStats(): void {
    this.reservationService.getStats().subscribe({
      next: data => this.stats.set(data),
      error: () => {}
    });
  }

  loadReservations(): void {
    this.isLoading.set(true);
    this.reservationService.getReservations(this.filter).subscribe({
      next: paged => {
        this.isLoading.set(false);
        this.reservations.set(paged.items);
        this.totalCount.set(paged.totalCount);
        this.totalPages.set(paged.totalPages);
      },
      error: () => {
        this.isLoading.set(false);
        this.toast.error('Failed to load reservations.');
      }
    });
  }

  resetFilters(): void {
    this.filter = {
      searchTerm: '',
      status: '',
      activeOnly: false,
      pageNumber: 1,
      pageSize: 10
    };
    this.loadReservations();
  }

  changePage(newPage: number): void {
    this.filter.pageNumber = newPage;
    this.loadReservations();
  }

  submitCreate(): void {
    if (!this.createForm.bookId || !this.createForm.memberBarcodeOrNumber) return;
    this.isSubmitting.set(true);

    this.reservationService.createReservation(this.createForm).subscribe({
      next: res => {
        this.isSubmitting.set(false);
        this.showCreateModal.set(false);
        this.toast.success(`Reservation placed at queue position #${res.queuePosition} for "${res.bookTitle}".`);
        this.createForm = { bookId: '', memberBarcodeOrNumber: '', notes: '' };
        this.loadStats();
        this.loadReservations();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Could not place reservation';
        this.toast.error(msg);
      }
    });
  }

  openAllocateModal(res: Reservation): void {
    this.activeRes.set(res);
    this.allocateForm = { copyBarcode: '', holdDurationDays: 3 };
    this.showAllocateModal.set(true);
  }

  submitAllocate(): void {
    const res = this.activeRes();
    if (!res) return;
    this.isSubmitting.set(true);

    this.reservationService.allocateCopy(res.id, this.allocateForm).subscribe({
      next: updated => {
        this.isSubmitting.set(false);
        this.showAllocateModal.set(false);
        this.toast.success(`Copy allocated to "${updated.bookTitle}". Ready on hold shelf.`);
        this.loadStats();
        this.loadReservations();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Could not allocate copy';
        this.toast.error(msg);
      }
    });
  }

  openCancelModal(res: Reservation): void {
    this.activeRes.set(res);
    this.cancelReason = 'Cancelled by patron request';
    this.showCancelModal.set(true);
  }

  submitCancel(): void {
    const res = this.activeRes();
    if (!res) return;
    this.isSubmitting.set(true);

    this.reservationService.cancelReservation(res.id, { reason: this.cancelReason }).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.showCancelModal.set(false);
        this.toast.success('Reservation successfully cancelled and queue adjusted.');
        this.loadStats();
        this.loadReservations();
      },
      error: err => {
        this.isSubmitting.set(false);
        const msg = err.error?.detail || err.error?.title || 'Could not cancel reservation';
        this.toast.error(msg);
      }
    });
  }

  fulfillPickup(res: Reservation): void {
    this.reservationService.fulfillReservation(res.id, {}).subscribe({
      next: loan => {
        this.toast.success(`Reservation fulfilled. Item checked out to ${loan.memberName} (Due: ${new Date(loan.dueDateUtc).toLocaleDateString()}).`);
        this.loadStats();
        this.loadReservations();
      },
      error: err => {
        const msg = err.error?.detail || err.error?.title || 'Could not fulfill reservation';
        this.toast.error(msg);
      }
    });
  }

  runExpirySweep(): void {
    this.isSweeping.set(true);
    this.reservationService.processExpired().subscribe({
      next: count => {
        this.isSweeping.set(false);
        this.toast.success(`Hold shelf sweep completed. ${count} expired holds cleared.`);
        this.loadStats();
        this.loadReservations();
      },
      error: () => {
        this.isSweeping.set(false);
        this.toast.error('Failed to run hold expiry sweep.');
      }
    });
  }
}
