import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MemberService } from '../../core/services/member.service';
import { Member, MemberFilterRequest, PagedList } from '../../core/models/member.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-members-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>
    
    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold">Patron & Member Directory</h1>
        <p class="text-muted">Register, search, and manage patron profiles, memberships, and cards.</p>
      </div>
      <div class="flex gap-3">
        <a routerLink="types" class="btn btn-secondary">
          <app-button variant="secondary">Membership Types</app-button>
        </a>
        <a routerLink="register" class="btn btn-primary">
          <app-button variant="primary">+ Register Member</app-button>
        </a>
      </div>
    </div>

    <!-- Filter Bar -->
    <app-card title="Search & Filter Members" class="mb-6">
      <div class="filters-grid grid grid-cols-1 md:grid-cols-4 gap-4">
        <div>
          <label class="block text-sm font-medium mb-1">Search Keyword</label>
          <input
            type="text"
            [(ngModel)]="filter.searchTerm"
            (keyup.enter)="loadMembers()"
            placeholder="Name, ID (MEM-...), Email, Barcode..."
            class="form-control w-full"
          />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Status</label>
          <select [(ngModel)]="filter.status" (change)="loadMembers()" class="form-control w-full">
            <option value="">All Statuses</option>
            <option value="Active">Active</option>
            <option value="Inactive">Inactive</option>
            <option value="Suspended">Suspended</option>
            <option value="Expired">Expired</option>
            <option value="Blacklisted">Blacklisted</option>
          </select>
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Category</label>
          <select [(ngModel)]="filter.memberCategory" (change)="loadMembers()" class="form-control w-full">
            <option value="">All Categories</option>
            <option value="Student">Student</option>
            <option value="Faculty">Faculty & Staff</option>
            <option value="Public">Public Patron</option>
            <option value="Corporate">Corporate</option>
          </select>
        </div>
        <div class="flex items-end gap-2">
          <app-button variant="primary" (clicked)="loadMembers()">Search</app-button>
          <app-button variant="secondary" (clicked)="resetFilters()">Reset</app-button>
        </div>
      </div>
    </app-card>

    <!-- Members Table -->
    <app-card title="Member Directory">
      <div *ngIf="loading()" class="py-8 text-center text-muted">
        Loading patron records...
      </div>

      <div *ngIf="!loading() && members().length === 0" class="py-8 text-center text-muted">
        No patron records matched the search criteria.
      </div>

      <div class="table-responsive" *ngIf="!loading() && members().length > 0">
        <table class="data-table w-full">
          <thead>
            <tr>
              <th>Member No.</th>
              <th>Full Name</th>
              <th>Category</th>
              <th>Membership Type</th>
              <th>Status</th>
              <th>Expiry Date</th>
              <th>Active Loans</th>
              <th>Fines</th>
              <th class="text-right">Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let m of members()">
              <td class="font-mono font-bold">
                <a [routerLink]="[m.id]" class="text-primary hover:underline">{{ m.membershipNumber }}</a>
              </td>
              <td>
                <div class="font-medium">{{ m.fullName }}</div>
                <div class="text-xs text-muted">{{ m.email }}</div>
              </td>
              <td><span class="badge badge-category">{{ m.memberCategory }}</span></td>
              <td>{{ m.membershipTypeName }}</td>
              <td>
                <span class="badge" [ngClass]="'badge-' + m.status.toLowerCase()">
                  {{ m.status }}
                </span>
              </td>
              <td [class.text-danger]="isExpired(m.membershipExpiryDate)">
                {{ m.membershipExpiryDate | date:'mediumDate' }}
              </td>
              <td class="text-center">{{ m.totalActiveLoans }}</td>
              <td [class.text-danger]="m.outstandingFineBalance > 0">
                \${{ m.outstandingFineBalance | number:'1.2-2' }}
              </td>
              <td class="text-right flex gap-2 justify-end">
                <a [routerLink]="[m.id]" class="btn-sm text-primary">View</a>
                <a [routerLink]="[m.id, 'edit']" class="btn-sm text-secondary">Edit</a>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Pagination -->
      <div class="pagination-bar flex justify-between items-center mt-4 pt-4 border-t" *ngIf="pagedList()">
        <span class="text-sm text-muted">
          Showing page {{ pagedList()!.pageNumber }} of {{ pagedList()!.totalPages }} ({{ pagedList()!.totalCount }} total patrons)
        </span>
        <div class="flex gap-2">
          <app-button
            variant="secondary"
            [disabled]="!pagedList()!.hasPreviousPage"
            (clicked)="changePage(pagedList()!.pageNumber - 1)">
            Previous
          </app-button>
          <app-button
            variant="secondary"
            [disabled]="!pagedList()!.hasNextPage"
            (clicked)="changePage(pagedList()!.pageNumber + 1)">
            Next
          </app-button>
        </div>
      </div>
    </app-card>
  `,
  styles: [`
    .page-header { margin-bottom: var(--space-6); }
    .form-control {
      padding: 0.5rem 0.75rem;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-surface);
      color: var(--color-text);
    }
    .data-table {
      border-collapse: collapse;
      width: 100%;
    }
    .data-table th, .data-table td {
      padding: 0.75rem 1rem;
      border-bottom: 1px solid var(--color-border);
      text-align: left;
    }
    .badge {
      display: inline-block;
      padding: 0.25rem 0.5rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
    }
    .badge-active { background-color: #d1fae5; color: #065f46; }
    .badge-inactive { background-color: #f3f4f6; color: #374151; }
    .badge-suspended { background-color: #fef3c7; color: #92400e; }
    .badge-expired { background-color: #fee2e2; color: #991b1b; }
    .badge-blacklisted { background-color: #1f2937; color: #f9fafb; }
    .badge-category { background-color: #e0e7ff; color: #3730a3; }
    .text-danger { color: #dc2626; }
    .text-muted { color: var(--color-text-muted); }
  `]
})
export class MembersListComponent implements OnInit {
  private readonly memberService = inject(MemberService);
  private readonly toast = inject(ToastService);

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Members', active: true }
  ];

  filter: MemberFilterRequest = {
    searchTerm: '',
    status: '',
    memberCategory: '',
    pageNumber: 1,
    pageSize: 10
  };

  members = signal<Member[]>([]);
  pagedList = signal<PagedList<Member> | null>(null);
  loading = signal<boolean>(false);

  ngOnInit(): void {
    this.loadMembers();
  }

  loadMembers(): void {
    this.loading.set(true);
    this.memberService.getMembers(this.filter).subscribe({
      next: (res) => {
        this.members.set(res.items);
        this.pagedList.set(res);
        this.loading.set(false);
      },
      error: (err) => {
        this.toast.error('Failed to load member records.');
        this.loading.set(false);
      }
    });
  }

  resetFilters(): void {
    this.filter = {
      searchTerm: '',
      status: '',
      memberCategory: '',
      pageNumber: 1,
      pageSize: 10
    };
    this.loadMembers();
  }

  changePage(page: number): void {
    this.filter.pageNumber = page;
    this.loadMembers();
  }

  isExpired(dateStr: string): boolean {
    return new Date(dateStr) < new Date();
  }
}
