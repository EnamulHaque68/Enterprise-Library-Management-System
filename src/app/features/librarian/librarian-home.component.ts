import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CardComponent } from '../../shared/components/card/card.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { DashboardService } from '../../core/services/dashboard.service';
import { LibrarianDashboardDto } from '../../core/models/dashboard.models';

@Component({
  selector: 'app-librarian-home',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, CardComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center flex-wrap gap-4">
      <div>
        <h2>Circulation Desk & Operations</h2>
        <p class="text-muted">Branch: <strong>{{ data?.branchName || 'Main Campus Library' }}</strong></p>
      </div>

      <div class="actions-group flex gap-2">
        <a routerLink="/circulation" class="btn btn-primary text-sm py-2 px-4 rounded font-semibold">
          Open Circulation Terminal
        </a>
      </div>
    </div>

    @if (loading) {
      <div class="text-center text-muted py-8">Loading librarian desk metrics...</div>
    } @else if (error) {
      <div class="error-box p-4 mb-4 text-danger">{{ error }}</div>
    } @else if (data) {
      <!-- Desk Daily Metrics -->
      <div class="dashboard-grid mb-5">
        <app-card title="Today's Checkouts" subtitle="Books issued today">
          <div class="metric-value text-primary">{{ data.issuesToday }}</div>
          <p class="metric-trend text-muted mt-2">Loans recorded at this desk</p>
        </app-card>

        <app-card title="Today's Checkins" subtitle="Books returned today">
          <div class="metric-value text-success">{{ data.returnsToday }}</div>
          <p class="metric-trend text-muted mt-2">{{ data.renewalsToday }} Renewals approved</p>
        </app-card>

        <app-card title="Hold Shelf Queue" subtitle="Materials staged for pickup">
          <div class="metric-value text-warning">{{ data.readyHoldsCount }}</div>
          <p class="metric-trend text-muted mt-2">{{ data.pendingHoldsCount }} Requests awaiting availability</p>
        </app-card>

        <app-card title="Branch Inventory" subtitle="Available on shelf">
          <div class="metric-value text-success">{{ data.availableBranchCopies }}</div>
          <p class="metric-trend text-muted mt-2">Out of {{ data.totalBranchCopies }} total branch items</p>
        </app-card>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-2 gap-5 mb-5">
        <!-- Hold Shelf Queue Ready Items -->
        <app-card title="Ready on Hold Shelf" subtitle="Patrons notified - awaiting pickup">
          <div class="table-responsive">
            <table class="table w-full text-sm">
              <thead>
                <tr>
                  <th>Patron</th>
                  <th>Book Title</th>
                  <th>Hold Deadline</th>
                </tr>
              </thead>
              <tbody>
                @for (hold of data.readyHoldShelfItems; track hold.reservationId) {
                  <tr>
                    <td>
                      <strong>{{ hold.memberName }}</strong>
                      <div class="text-xs text-muted">{{ hold.memberNumber }}</div>
                    </td>
                    <td>{{ hold.bookTitle }}</td>
                    <td class="text-warning font-semibold">{{ hold.holdShelfExpiryDateUtc | date:'shortDate' }}</td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="3" class="text-center text-muted py-3">Hold shelf is currently empty.</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </app-card>

        <!-- Overdue Alerts -->
        <app-card title="Urgent Overdue Items" subtitle="Loans exceeding loan policy duration">
          <div class="table-responsive">
            <table class="table w-full text-sm">
              <thead>
                <tr>
                  <th>Patron</th>
                  <th>Book Title</th>
                  <th>Due Date</th>
                  <th>Overdue</th>
                </tr>
              </thead>
              <tbody>
                @for (alert of data.topOverdueAlerts; track alert.loanId) {
                  <tr>
                    <td>
                      <strong>{{ alert.memberName }}</strong>
                      <div class="text-xs text-muted">{{ alert.memberNumber }}</div>
                    </td>
                    <td>{{ alert.bookTitle }}</td>
                    <td class="text-danger">{{ alert.dueDateUtc | date:'shortDate' }}</td>
                    <td class="text-danger font-semibold">{{ alert.daysOverdue }}d</td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="4" class="text-center text-muted py-3">No overdue items at this desk.</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </app-card>
      </div>

      <!-- Upcoming Branch Events -->
      <app-card title="Upcoming Branch Events (Next 7 Days)" subtitle="Workshops, author readings, and book clubs">
        <div class="table-responsive">
          <table class="table w-full text-sm">
            <thead>
              <tr>
                <th>Event Title</th>
                <th>Date & Time</th>
                <th>Venue</th>
                <th>Registrations</th>
              </tr>
            </thead>
            <tbody>
              @for (ev of data.upcomingEvents; track ev.eventId) {
                <tr>
                  <td><strong>{{ ev.title }}</strong></td>
                  <td>{{ ev.startDateTimeUtc | date:'medium' }}</td>
                  <td>{{ ev.venue }}</td>
                  <td>{{ ev.registeredCount }} / {{ ev.maxCapacity }}</td>
                </tr>
              } @empty {
                <tr>
                  <td colspan="4" class="text-center text-muted py-3">No events scheduled in the next 7 days.</td>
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
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: var(--space-4);
    }
    .metric-value { font-size: 2.25rem; font-weight: 700; line-height: 1.1; }
    .btn-primary { background: var(--color-primary, #0284c7); color: white; border: none; text-decoration: none; display: inline-block; }
    .table th, .table td { padding: 0.6rem 0.75rem; border-bottom: 1px solid var(--color-border, #e2e8f0); text-align: left; }
  `]
})
export class LibrarianHomeComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);
  private readonly cdr = inject(ChangeDetectorRef);

  data: LibrarianDashboardDto | null = null;
  loading = true;
  error: string | null = null;

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Librarian Desk', active: true }
  ];

  ngOnInit(): void {
    this.dashboardService.getLibrarianDashboard().subscribe({
      next: (res) => {
        this.data = res;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.message || 'Failed to load librarian dashboard.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }
}
