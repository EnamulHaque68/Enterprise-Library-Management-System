import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MemberService } from '../../core/services/member.service';
import { MembershipType, CreateMembershipTypeRequest } from '../../core/models/member.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-membership-types',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header flex justify-between items-center mb-6">
      <div>
        <h1 class="text-2xl font-bold">Membership Types & Borrowing Policies</h1>
        <p class="text-muted">Configure borrowing durations, simultaneous loan caps, and fine rates per membership tier.</p>
      </div>
      <app-button variant="primary" (clicked)="openCreateModal()">+ Create Membership Type</app-button>
    </div>

    <app-card title="Configured Membership Privileges">
      <div *ngIf="loading()" class="py-8 text-center text-muted">
        Loading membership types...
      </div>

      <div class="table-responsive" *ngIf="!loading()">
        <table class="data-table w-full">
          <thead>
            <tr>
              <th>Code</th>
              <th>Name</th>
              <th>Duration</th>
              <th>Max Loans</th>
              <th>Loan Period</th>
              <th>Grace Period</th>
              <th>Daily Fine</th>
              <th>Fine Cap</th>
              <th>Active Members</th>
              <th>Status</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let t of types()">
              <td class="font-mono font-bold">{{ t.code }}</td>
              <td class="font-medium">{{ t.name }}</td>
              <td>{{ t.durationMonths }} mos</td>
              <td class="text-center font-bold">{{ t.maxSimultaneousLoans }}</td>
              <td>{{ t.loanPeriodDays }} days</td>
              <td>{{ t.gracePeriodDays }} days</td>
              <td>\${{ t.dailyFineAmount | number:'1.2-2' }}/day</td>
              <td>\${{ t.maxFineThreshold | number:'1.2-2' }}</td>
              <td class="text-center font-bold text-primary">{{ t.activeMemberCount }}</td>
              <td>
                <span class="badge" [ngClass]="t.isActive ? 'badge-active' : 'badge-inactive'">
                  {{ t.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td>
                <button (click)="toggleStatus(t.id)" class="btn-sm text-secondary">
                  {{ t.isActive ? 'Deactivate' : 'Activate' }}
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </app-card>

    <!-- Create Modal -->
    <div *ngIf="showModal()" class="modal-overlay">
      <div class="modal-content">
        <h2 class="text-xl font-bold mb-4">Create Membership Type</h2>
        <div class="space-y-4">
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium mb-1">Name *</label>
              <input type="text" [(ngModel)]="newType.name" class="form-control w-full" placeholder="e.g. Graduate Researcher" />
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Code *</label>
              <input type="text" [(ngModel)]="newType.code" class="form-control w-full" placeholder="e.g. GRAD_RES" />
            </div>
          </div>
          <div class="grid grid-cols-3 gap-4">
            <div>
              <label class="block text-sm font-medium mb-1">Duration (Mos)</label>
              <input type="number" [(ngModel)]="newType.durationMonths" class="form-control w-full" />
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Max Loans</label>
              <input type="number" [(ngModel)]="newType.maxSimultaneousLoans" class="form-control w-full" />
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Loan Days</label>
              <input type="number" [(ngModel)]="newType.loanPeriodDays" class="form-control w-full" />
            </div>
          </div>
          <div class="grid grid-cols-3 gap-4">
            <div>
              <label class="block text-sm font-medium mb-1">Grace Days</label>
              <input type="number" [(ngModel)]="newType.gracePeriodDays" class="form-control w-full" />
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Daily Fine (\$) </label>
              <input type="number" [(ngModel)]="newType.dailyFineAmount" class="form-control w-full" />
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Fine Cap (\$) </label>
              <input type="number" [(ngModel)]="newType.maxFineThreshold" class="form-control w-full" />
            </div>
          </div>
        </div>
        <div class="flex gap-2 justify-end mt-6">
          <app-button variant="secondary" (clicked)="showModal.set(false)">Cancel</app-button>
          <app-button variant="primary" [disabled]="!newType.name || !newType.code" (clicked)="submitCreate()">Create Type</app-button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .page-header { margin-bottom: var(--space-6); }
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
    .modal-overlay {
      position: fixed;
      top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(0,0,0,0.5);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 50;
    }
    .modal-content {
      background: var(--color-surface);
      padding: 1.5rem;
      border-radius: var(--radius-lg);
      width: 100%;
      max-width: 540px;
    }
    .form-control {
      padding: 0.5rem 0.75rem;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-surface);
      color: var(--color-text);
    }
  `]
})
export class MembershipTypesComponent implements OnInit {
  private readonly memberService = inject(MemberService);
  private readonly toast = inject(ToastService);

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Members', url: '/members' },
    { label: 'Membership Types', active: true }
  ];

  types = signal<MembershipType[]>([]);
  loading = signal<boolean>(true);
  showModal = signal<boolean>(false);

  newType: CreateMembershipTypeRequest = {
    name: '',
    code: '',
    durationMonths: 12,
    membershipFee: 0,
    maxSimultaneousLoans: 5,
    loanPeriodDays: 14,
    gracePeriodDays: 2,
    maxRenewalCount: 2,
    dailyFineAmount: 0.50,
    maxFineThreshold: 20.00,
    requiresApproval: false,
    isActive: true
  };

  ngOnInit(): void {
    this.loadTypes();
  }

  loadTypes(): void {
    this.loading.set(true);
    this.memberService.getMembershipTypes(true).subscribe({
      next: (types) => {
        this.types.set(types);
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('Failed to load membership types.');
        this.loading.set(false);
      }
    });
  }

  openCreateModal(): void {
    this.newType = {
      name: '',
      code: '',
      durationMonths: 12,
      membershipFee: 0,
      maxSimultaneousLoans: 5,
      loanPeriodDays: 14,
      gracePeriodDays: 2,
      maxRenewalCount: 2,
      dailyFineAmount: 0.50,
      maxFineThreshold: 20.00,
      requiresApproval: false,
      isActive: true
    };
    this.showModal.set(true);
  }

  submitCreate(): void {
    this.memberService.createMembershipType(this.newType).subscribe({
      next: () => {
        this.toast.success('Membership type created.');
        this.showModal.set(false);
        this.loadTypes();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to create membership type.')
    });
  }

  toggleStatus(id: string): void {
    this.memberService.toggleMembershipTypeStatus(id).subscribe({
      next: () => {
        this.toast.success('Status toggled.');
        this.loadTypes();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to toggle status.')
    });
  }
}
