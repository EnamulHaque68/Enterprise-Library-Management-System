import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ReservationService } from '../../core/services/reservation.service';
import { Reservation } from '../../core/models/reservation.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-ready-for-pickup',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold text-purple-700">Hold Shelf — Ready for Pickup</h1>
        <p class="text-muted">Manage items physically staged on the hold shelf awaiting patron collection.</p>
      </div>
      <div class="flex gap-3">
        <a routerLink="/reservations" class="btn btn-secondary">
          <app-button variant="secondary">All Reservations</app-button>
        </a>
      </div>
    </div>

    <!-- Hold Shelf Table -->
    <app-card title="Staged Items Awaiting Collection">
      <div class="overflow-x-auto">
        <table class="table w-full text-left border-collapse">
          <thead>
            <tr class="border-b bg-purple-50 dark:bg-purple-950/20 text-xs font-semibold uppercase text-purple-800">
              <th class="p-3">Copy Barcode</th>
              <th class="p-3">Book Title</th>
              <th class="p-3">Patron Name & Number</th>
              <th class="p-3">Contact</th>
              <th class="p-3">Pickup Deadline</th>
              <th class="p-3 text-right">Quick Desk Action</th>
            </tr>
          </thead>
          <tbody class="divide-y text-sm">
            <tr *ngIf="isLoading()">
              <td colspan="6" class="text-center p-6 text-gray-500">Checking hold shelf items...</td>
            </tr>
            <tr *ngIf="!isLoading() && readyItems().length === 0">
              <td colspan="6" class="text-center p-6 text-gray-500">
                No items are currently staged on the hold shelf.
              </td>
            </tr>
            <tr *ngFor="let item of readyItems()" class="hover:bg-purple-50/40">
              <td class="p-3 font-mono font-bold text-purple-700">{{ item.allocatedCopyBarcode }}</td>
              <td class="p-3 font-semibold">{{ item.bookTitle }}</td>
              <td class="p-3">
                <div class="font-medium">{{ item.memberName }}</div>
                <div class="text-xs text-gray-400 font-mono">{{ item.membershipNumber }}</div>
              </td>
              <td class="p-3 text-gray-500 text-xs">{{ item.memberEmail }}</td>
              <td class="p-3">
                <div class="font-medium text-red-600">{{ item.pickupDeadlineUtc | date:'mediumDate' }}</div>
              </td>
              <td class="p-3 text-right">
                <button
                  (click)="confirmPickup(item)"
                  class="px-3 py-1.5 text-xs font-semibold rounded bg-purple-600 text-white hover:bg-purple-700 shadow-sm"
                >
                  Check Out to Patron
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </app-card>
  `
})
export class ReadyForPickupComponent implements OnInit {
  private readonly reservationService = inject(ReservationService);
  private readonly toast = inject(ToastService);

  readonly breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Circulation', url: '/circulation' },
    { label: 'Reservations', url: '/reservations' },
    { label: 'Hold Shelf' }
  ];

  readonly readyItems = signal<Reservation[]>([]);
  readonly isLoading = signal(false);

  ngOnInit(): void {
    this.loadReadyItems();
  }

  loadReadyItems(): void {
    this.isLoading.set(true);
    this.reservationService.getReadyForPickup().subscribe({
      next: items => {
        this.isLoading.set(false);
        this.readyItems.set(items);
      },
      error: () => {
        this.isLoading.set(false);
        this.toast.error('Failed to load hold shelf items.');
      }
    });
  }

  confirmPickup(item: Reservation): void {
    this.reservationService.fulfillReservation(item.id, {}).subscribe({
      next: loan => {
        this.toast.success(`Book "${loan.bookTitle}" checked out to ${loan.memberName}. Due: ${new Date(loan.dueDateUtc).toLocaleDateString()}`);
        this.loadReadyItems();
      },
      error: err => {
        const msg = err.error?.detail || err.error?.title || 'Failed to complete checkout';
        this.toast.error(msg);
      }
    });
  }
}
