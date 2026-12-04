import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CardComponent } from '../../shared/components/card/card.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { LmsCurrencyPipe } from '../../shared/pipes/lms-currency.pipe';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { DashboardService } from '../../core/services/dashboard.service';
import { InstitutionAdminDashboardDto } from '../../core/models/dashboard.models';

@Component({
  selector: 'app-institution-admin-home',
  standalone: true,
  imports: [CommonModule, FormsModule, CardComponent, BreadcrumbComponent, LmsCurrencyPipe],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center flex-wrap gap-4">
      <div>
        <h2>Institution Overview: {{ data?.tenantName || 'Library Institution' }}</h2>
        <p class="text-muted">High-level operational metrics, catalog volumes, daily circulation, and branch performance.</p>
      </div>

      <div class="filter-box flex items-center gap-2">
        <label for="branchSelect" class="text-sm font-semibold text-muted">Filter by Branch:</label>
        <select id="branchSelect" class="form-select text-sm py-1 px-3 border rounded"
                [(ngModel)]="selectedBranchId" (change)="loadDashboard()">
          <option value="">All Branches</option>
          @for (branch of data?.branchSummaries; track branch.branchId) {
            <option [value]="branch.branchId">{{ branch.branchName }} ({{ branch.branchCode }})</option>
          }
        </select>
      </div>
    </div>

    @if (loading) {
      <div class="text-center text-muted py-8">Loading operational dashboard metrics...</div>
    } @else if (error) {
      <div class="error-box p-4 mb-4 text-danger">{{ error }}</div>
    } @else if (data) {
      <!-- Row 1: High Priority Daily Desk Counters -->
      <div class="dashboard-grid mb-5">
        <app-card title="Today's Circulation" subtitle="Real-time desk activity">
          <div class="metric-value text-primary">{{ data.issuesToday }} <span class="text-sm font-normal text-muted">Issues</span></div>
          <div class="metric-trend text-muted mt-2">
            <span class="text-success font-semibold">{{ data.returnsToday }} Returns</span> &bull;
            <span>{{ data.renewalsToday }} Renewals</span>
          </div>
        </app-card>

        <app-card title="Active Loans & Overdues" subtitle="Materials currently off shelf">
          <div class="metric-value" [class.text-danger]="data.totalOverdueLoans > 0">
            {{ data.totalActiveLoans }}
          </div>
          <div class="metric-trend mt-2" [class.text-danger]="data.totalOverdueLoans > 0" [class.text-muted]="data.totalOverdueLoans === 0">
            <strong>{{ data.totalOverdueLoans }} Overdue ({{ data.overdueRatePercentage }}%)</strong>
          </div>
        </app-card>

        <app-card title="Hold Requests" subtitle="Patron reservations in queue">
          <div class="metric-value text-warning">{{ data.totalHoldsReadyForPickup }} <span class="text-sm font-normal text-muted">Ready on Shelf</span></div>
          <div class="metric-trend text-muted mt-2">
            {{ data.totalPendingReservations }} Queued awaiting copy
          </div>
        </app-card>

        <app-card title="Outstanding Fines" subtitle="Pending fee balance">
          <div class="metric-value text-danger">{{ data.totalOutstandingFines | lmsCurrency }}</div>
          <div class="metric-trend text-muted mt-2">
            Collected: {{ data.totalCollectedFines | lmsCurrency }} &bull; Waived: {{ data.totalWaivedFines | lmsCurrency }}
          </div>
        </app-card>
      </div>

      <!-- Row 2: Catalog, Members & Digital Overview -->
      <div class="dashboard-grid mb-5">
        <app-card title="Catalog & Physical Inventory" subtitle="Books and physical item copies">
          <div class="metric-value">{{ data.totalPhysicalCopies }} <span class="text-sm font-normal text-muted">Total Copies</span></div>
          <div class="metric-trend text-muted mt-2">
            <span class="text-success font-semibold">{{ data.totalAvailableCopies }} Available</span> &bull;
            <span>{{ data.totalBorrowedCopies }} Issued</span> &bull;
            <span class="text-danger">{{ data.totalLostOrDamagedCopies }} Lost/Damaged</span>
          </div>
        </app-card>

        <app-card title="Patron Community" subtitle="Registered memberships">
          <div class="metric-value">{{ data.totalMembers }}</div>
          <div class="metric-trend text-muted mt-2">
            <span class="text-success font-semibold">{{ data.activeMembers }} Active</span> &bull;
            <span class="text-secondary">{{ data.expiredMembers }} Expired</span>
          </div>
        </app-card>

        <app-card title="Digital Library Assets" subtitle="E-books and digital media">
          <div class="metric-value">{{ data.totalDigitalResources }} <span class="text-sm font-normal text-muted">E-Resources</span></div>
          <div class="metric-trend text-muted mt-2">
            {{ data.totalDigitalAccessEvents }} Total online reads & downloads
          </div>
        </app-card>
      </div>

      <!-- Row 3: Branch Operational Performance Breakdown -->
      <app-card title="Branch Operational Summary" subtitle="Performance across physical library locations">
        <div class="table-responsive">
          <table class="table w-full">
            <thead>
              <tr>
                <th>Branch Name</th>
                <th>Code</th>
                <th>Total Copies</th>
                <th>Available</th>
                <th>Active Loans</th>
                <th>Overdue</th>
                <th>Ready Holds</th>
                <th>Staff Count</th>
              </tr>
            </thead>
            <tbody>
              @for (branch of data.branchSummaries; track branch.branchId) {
                <tr>
                  <td><strong>{{ branch.branchName }}</strong></td>
                  <td><code>{{ branch.branchCode }}</code></td>
                  <td>{{ branch.totalCopies }}</td>
                  <td class="text-success font-semibold">{{ branch.availableCopies }}</td>
                  <td>{{ branch.activeLoans }}</td>
                  <td [class.text-danger]="branch.overdueLoans > 0">{{ branch.overdueLoans }}</td>
                  <td class="text-warning font-semibold">{{ branch.readyHolds }}</td>
                  <td>{{ branch.registeredStaffCount }}</td>
                </tr>
              } @empty {
                <tr>
                  <td colspan="8" class="text-center text-muted py-4">No branch locations registered.</td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      </app-card>
    }
  `,
  styles: [`
    .page-header { margin-bottom: var(--space-5); }
    .dashboard-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
      gap: var(--space-4);
    }
    .metric-value { font-size: 2.25rem; font-weight: 700; line-height: 1.1; }
    .table th, .table td { padding: 0.75rem 1rem; border-bottom: 1px solid var(--color-border, #e2e8f0); text-align: left; }
  `]
})
export class InstitutionAdminHomeComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);
  private readonly cdr = inject(ChangeDetectorRef);

  data: InstitutionAdminDashboardDto | null = null;
  selectedBranchId: string = '';
  loading = true;
  error: string | null = null;

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Institution Admin', active: true }
  ];

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.dashboardService.getInstitutionAdminDashboard(this.selectedBranchId || undefined).subscribe({
      next: (res) => {
        this.data = res;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.message || 'Failed to load institution dashboard.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }
}
