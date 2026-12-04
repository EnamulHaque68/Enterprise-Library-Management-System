import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MemberService } from '../../core/services/member.service';
import { MemberDetail, MemberEligibility, LibraryCard, MembershipRenewal, MemberStatusHistory } from '../../core/models/member.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div *ngIf="loading()" class="py-12 text-center text-muted">
      Loading patron profile...
    </div>

    <div *ngIf="!loading() && member()" class="member-detail-container space-y-6">
      <!-- Member Header Banner -->
      <div class="page-header flex flex-wrap justify-between items-center pb-4 border-b">
        <div>
          <div class="flex items-center gap-3">
            <h1 class="text-3xl font-bold">{{ member()!.fullName }}</h1>
            <span class="badge" [ngClass]="'badge-' + member()!.status.toLowerCase()">
              {{ member()!.status }}
            </span>
            <span class="badge badge-category">{{ member()!.memberCategory }}</span>
          </div>
          <p class="text-muted text-sm mt-1">
            Member ID: <span class="font-mono font-bold">{{ member()!.membershipNumber }}</span> &bull;
            Type: {{ member()!.membershipTypeName }} &bull;
            Primary Barcode: <span class="font-mono font-bold">{{ member()!.primaryCardBarcode || 'None' }}</span>
          </p>
        </div>
        <div class="flex gap-2">
          <button (click)="openRenewModal()" class="btn btn-primary">
            <app-button variant="primary">Renew Membership</app-button>
          </button>
          <button (click)="openStatusModal()" class="btn btn-secondary">
            <app-button variant="secondary">Change Status</app-button>
          </button>
          <a [routerLink]="['/members', member()!.id, 'edit']">
            <app-button variant="secondary">Edit Profile</app-button>
          </a>
        </div>
      </div>

      <!-- Eligibility Banner -->
      <app-card title="Circulation Eligibility Standing">
        <div *ngIf="eligibility()" class="flex flex-wrap items-center justify-between gap-4">
          <div class="flex items-center gap-3">
            <div class="status-indicator" [ngClass]="eligibility()!.isEligible ? 'bg-success' : 'bg-danger'"></div>
            <div>
              <div class="font-bold text-lg">
                {{ eligibility()!.isEligible ? 'Eligible for Book Checkouts' : 'Ineligible for New Loans' }}
              </div>
              <div class="text-sm text-muted">
                Active Loans: {{ eligibility()!.currentActiveLoans }}/{{ eligibility()!.maxAllowedLoans }} &bull;
                Overdue Loans: {{ eligibility()!.overdueLoansCount }} &bull;
                Outstanding Balance: \${{ eligibility()!.outstandingFineBalance | number:'1.2-2' }} (Max \${{ eligibility()!.maxFineThreshold | number:'1.2-2' }})
              </div>
            </div>
          </div>
          <div *ngIf="!eligibility()!.isEligible" class="text-danger text-sm">
            <ul class="list-disc pl-5">
              <li *ngFor="let r of eligibility()!.ineligibilityReasons">{{ r }}</li>
            </ul>
          </div>
        </div>
      </app-card>

      <!-- Tabs Navigation -->
      <div class="tabs flex gap-2 border-b">
        <button
          class="tab-btn px-4 py-2 font-medium"
          [class.active]="activeTab() === 'overview'"
          (click)="activeTab.set('overview')">
          Overview & Contact
        </button>
        <button
          class="tab-btn px-4 py-2 font-medium"
          [class.active]="activeTab() === 'cards'"
          (click)="activeTab.set('cards')">
          Library Cards ({{ member()!.libraryCards.length }})
        </button>
        <button
          class="tab-btn px-4 py-2 font-medium"
          [class.active]="activeTab() === 'renewals'"
          (click)="activeTab.set('renewals')">
          Renewals History ({{ member()!.renewals.length }})
        </button>
        <button
          class="tab-btn px-4 py-2 font-medium"
          [class.active]="activeTab() === 'history'"
          (click)="activeTab.set('history')">
          Status Audit Trail ({{ member()!.statusHistories.length }})
        </button>
      </div>

      <!-- Tab: Overview -->
      <div *ngIf="activeTab() === 'overview'" class="grid grid-cols-1 md:grid-cols-2 gap-6">
        <app-card title="Patron Information">
          <dl class="space-y-3">
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Email</dt>
              <dd class="font-medium">{{ member()!.email }}</dd>
            </div>
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Phone Number</dt>
              <dd class="font-medium">{{ member()!.phoneNumber || 'N/A' }}</dd>
            </div>
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Address</dt>
              <dd class="font-medium">{{ member()!.address || 'N/A' }}</dd>
            </div>
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Date of Birth</dt>
              <dd class="font-medium">{{ member()!.dateOfBirth ? (member()!.dateOfBirth | date:'longDate') : 'N/A' }}</dd>
            </div>
            <div class="flex justify-between">
              <dt class="text-muted">Home Branch</dt>
              <dd class="font-medium">{{ member()!.branchName || 'Unassigned' }}</dd>
            </div>
          </dl>
        </app-card>

        <app-card title="Membership & Portal Access">
          <dl class="space-y-3">
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Membership Started</dt>
              <dd class="font-medium">{{ member()!.membershipStartDate | date:'mediumDate' }}</dd>
            </div>
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Membership Expiry</dt>
              <dd class="font-medium" [class.text-danger]="isExpired(member()!.membershipExpiryDate)">
                {{ member()!.membershipExpiryDate | date:'mediumDate' }}
              </dd>
            </div>
            <div class="flex justify-between border-b pb-2">
              <dt class="text-muted">Portal Account</dt>
              <dd class="font-medium">
                <span *ngIf="member()!.hasPortalAccess" class="text-success font-bold">
                  Linked ({{ member()!.userUsername }})
                </span>
                <span *ngIf="!member()!.hasPortalAccess" class="text-muted">
                  Not Linked
                </span>
              </dd>
            </div>
            <div class="flex justify-between">
              <dt class="text-muted">Registered On</dt>
              <dd class="font-medium">{{ member()!.createdAtUtc | date:'medium' }}</dd>
            </div>
          </dl>
        </app-card>
      </div>

      <!-- Tab: Cards -->
      <div *ngIf="activeTab() === 'cards'">
        <app-card title="Issued Library Cards">
          <div class="flex justify-between items-center mb-4">
            <p class="text-muted text-sm">Cards used by patron for desk barcode scanning and self-service kiosks.</p>
            <app-button variant="primary" (clicked)="openIssueCardModal()">+ Issue New Card</app-button>
          </div>

          <table class="data-table w-full">
            <thead>
              <tr>
                <th>Barcode</th>
                <th>Card Number</th>
                <th>Status</th>
                <th>Primary</th>
                <th>Issue Date</th>
                <th>Expiry Date</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let c of member()!.libraryCards">
                <td class="font-mono font-bold">{{ c.barcode }}</td>
                <td class="font-mono">{{ c.cardNumber }}</td>
                <td>
                  <span class="badge" [ngClass]="'badge-' + c.status.toLowerCase()">
                    {{ c.status }}
                  </span>
                </td>
                <td>
                  <span *ngIf="c.isPrimary" class="text-success font-bold">Primary</span>
                  <span *ngIf="!c.isPrimary" class="text-muted">Secondary</span>
                </td>
                <td>{{ c.issueDate | date:'mediumDate' }}</td>
                <td>{{ c.expiryDate | date:'mediumDate' }}</td>
                <td>
                  <button
                    *ngIf="c.status === 'Active'"
                    (click)="updateCardStatus(c.id, 'Lost')"
                    class="btn-sm text-danger mr-2">
                    Mark Lost
                  </button>
                  <button
                    *ngIf="c.status === 'Active'"
                    (click)="updateCardStatus(c.id, 'Deactivated')"
                    class="btn-sm text-muted">
                    Deactivate
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </app-card>
      </div>

      <!-- Tab: Renewals -->
      <div *ngIf="activeTab() === 'renewals'">
        <app-card title="Membership Renewals History">
          <div *ngIf="member()!.renewals.length === 0" class="py-6 text-center text-muted">
            No historical renewals recorded for this patron.
          </div>
          <table *ngIf="member()!.renewals.length > 0" class="data-table w-full">
            <thead>
              <tr>
                <th>Renewal Date</th>
                <th>Membership Type</th>
                <th>Previous Expiry</th>
                <th>New Expiry</th>
                <th>Fee Paid</th>
                <th>Reference</th>
                <th>Processed By</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let r of member()!.renewals">
                <td>{{ r.renewalDate | date:'medium' }}</td>
                <td>{{ r.membershipTypeName }}</td>
                <td>{{ r.previousExpiryDate | date:'mediumDate' }}</td>
                <td class="font-bold text-success">{{ r.newExpiryDate | date:'mediumDate' }}</td>
                <td>\${{ r.feePaid | number:'1.2-2' }}</td>
                <td>{{ r.paymentReference || 'N/A' }}</td>
                <td>{{ r.processedBy || 'System' }}</td>
              </tr>
            </tbody>
          </table>
        </app-card>
      </div>

      <!-- Tab: Status History -->
      <div *ngIf="activeTab() === 'history'">
        <app-card title="Patron Lifecycle & Status Audit Trail">
          <table class="data-table w-full">
            <thead>
              <tr>
                <th>Date & Time</th>
                <th>From Status</th>
                <th>To Status</th>
                <th>Reason</th>
                <th>Changed By</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let sh of member()!.statusHistories">
                <td>{{ sh.changedAtUtc | date:'medium' }}</td>
                <td><span class="badge badge-inactive">{{ sh.previousStatus }}</span></td>
                <td><span class="badge badge-active">{{ sh.newStatus }}</span></td>
                <td>{{ sh.reason }}</td>
                <td>{{ sh.changedBy || 'System' }}</td>
              </tr>
            </tbody>
          </table>
        </app-card>
      </div>
    </div>

    <!-- Modals -->
    <!-- Renew Modal -->
    <div *ngIf="showRenewModal()" class="modal-overlay">
      <div class="modal-content">
        <h2 class="text-xl font-bold mb-4">Renew Patron Membership</h2>
        <div class="space-y-4">
          <div>
            <label class="block text-sm font-medium mb-1">Extension (Months)</label>
            <input type="number" [(ngModel)]="renewExtension" class="form-control w-full" />
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Fee Paid (\$) </label>
            <input type="number" [(ngModel)]="renewFee" class="form-control w-full" />
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Payment Reference</label>
            <input type="text" [(ngModel)]="renewReference" class="form-control w-full" placeholder="e.g. REC-102934" />
          </div>
        </div>
        <div class="flex gap-2 justify-end mt-6">
          <app-button variant="secondary" (clicked)="showRenewModal.set(false)">Cancel</app-button>
          <app-button variant="primary" (clicked)="submitRenewal()">Confirm Renewal</app-button>
        </div>
      </div>
    </div>

    <!-- Status Change Modal -->
    <div *ngIf="showStatusModal()" class="modal-overlay">
      <div class="modal-content">
        <h2 class="text-xl font-bold mb-4">Change Patron Status</h2>
        <div class="space-y-4">
          <div>
            <label class="block text-sm font-medium mb-1">New Status</label>
            <select [(ngModel)]="selectedNewStatus" class="form-control w-full">
              <option value="Active">Active</option>
              <option value="Inactive">Inactive</option>
              <option value="Suspended">Suspended</option>
              <option value="Expired">Expired</option>
              <option value="Blacklisted">Blacklisted</option>
            </select>
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Reason *</label>
            <textarea [(ngModel)]="statusReason" rows="3" class="form-control w-full" placeholder="Mandatory explanation for audit trail..."></textarea>
          </div>
        </div>
        <div class="flex gap-2 justify-end mt-6">
          <app-button variant="secondary" (clicked)="showStatusModal.set(false)">Cancel</app-button>
          <app-button variant="primary" [disabled]="!statusReason.trim()" (clicked)="submitStatusChange()">Update Status</app-button>
        </div>
      </div>
    </div>

    <!-- Issue Card Modal -->
    <div *ngIf="showIssueCardModal()" class="modal-overlay">
      <div class="modal-content">
        <h2 class="text-xl font-bold mb-4">Issue New Library Card</h2>
        <div class="space-y-4">
          <div>
            <label class="block text-sm font-medium mb-1">Custom Barcode (Optional)</label>
            <input type="text" [(ngModel)]="newCardBarcode" class="form-control w-full" placeholder="Leave empty for auto CARD-YYYYXXXXXX" />
          </div>
          <div class="flex items-center gap-2">
            <input type="checkbox" [(ngModel)]="newCardIsPrimary" id="isPrimaryCheck" />
            <label for="isPrimaryCheck" class="text-sm">Set as primary active card</label>
          </div>
        </div>
        <div class="flex gap-2 justify-end mt-6">
          <app-button variant="secondary" (clicked)="showIssueCardModal.set(false)">Cancel</app-button>
          <app-button variant="primary" (clicked)="submitIssueCard()">Issue Card</app-button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .page-header { margin-bottom: var(--space-6); }
    .status-indicator { width: 14px; height: 14px; border-radius: 50%; }
    .bg-success { background-color: #10b981; }
    .bg-danger { background-color: #ef4444; }
    .tab-btn {
      background: none;
      border: none;
      border-bottom: 2px solid transparent;
      cursor: pointer;
      color: var(--color-text-muted);
    }
    .tab-btn.active {
      color: var(--color-primary);
      border-bottom-color: var(--color-primary);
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
    .text-success { color: #10b981; }
    .text-muted { color: var(--color-text-muted); }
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
      max-width: 480px;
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
export class MemberDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly memberService = inject(MemberService);
  private readonly toast = inject(ToastService);

  member = signal<MemberDetail | null>(null);
  eligibility = signal<MemberEligibility | null>(null);
  loading = signal<boolean>(true);
  activeTab = signal<string>('overview');

  showRenewModal = signal<boolean>(false);
  renewExtension = 12;
  renewFee = 0;
  renewReference = '';

  showStatusModal = signal<boolean>(false);
  selectedNewStatus = 'Active';
  statusReason = '';

  showIssueCardModal = signal<boolean>(false);
  newCardBarcode = '';
  newCardIsPrimary = true;

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Members', url: '/members' },
    { label: 'Profile', active: true }
  ];

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadMember(id);
    }
  }

  loadMember(id: string): void {
    this.loading.set(true);
    this.memberService.getMemberById(id).subscribe({
      next: (m) => {
        this.member.set(m);
        this.breadcrumbs[2] = { label: m.membershipNumber, active: true };
        this.loading.set(false);
        this.loadEligibility(id);
      },
      error: () => {
        this.toast.error('Failed to load member profile.');
        this.router.navigate(['/members']);
      }
    });
  }

  loadEligibility(id: string): void {
    this.memberService.validateEligibility(id).subscribe({
      next: (e) => this.eligibility.set(e)
    });
  }

  openRenewModal(): void {
    this.showRenewModal.set(true);
  }

  submitRenewal(): void {
    if (!this.member()) return;
    this.memberService.renewMembership(this.member()!.id, {
      extensionMonths: this.renewExtension,
      feePaid: this.renewFee,
      paymentReference: this.renewReference
    }).subscribe({
      next: () => {
        this.toast.success('Membership renewed successfully.');
        this.showRenewModal.set(false);
        this.loadMember(this.member()!.id);
      },
      error: (err) => this.toast.error(err.error?.detail || 'Renewal failed.')
    });
  }

  openStatusModal(): void {
    this.selectedNewStatus = this.member()!.status;
    this.statusReason = '';
    this.showStatusModal.set(true);
  }

  submitStatusChange(): void {
    if (!this.member() || !this.statusReason.trim()) return;
    this.memberService.changeStatus(this.member()!.id, {
      newStatus: this.selectedNewStatus,
      reason: this.statusReason
    }).subscribe({
      next: () => {
        this.toast.success('Patron status updated.');
        this.showStatusModal.set(false);
        this.loadMember(this.member()!.id);
      },
      error: (err) => this.toast.error(err.error?.detail || 'Status change failed.')
    });
  }

  openIssueCardModal(): void {
    this.newCardBarcode = '';
    this.newCardIsPrimary = true;
    this.showIssueCardModal.set(true);
  }

  submitIssueCard(): void {
    if (!this.member()) return;
    this.memberService.issueCard({
      memberId: this.member()!.id,
      barcode: this.newCardBarcode || undefined,
      isPrimary: this.newCardIsPrimary
    }).subscribe({
      next: (card) => {
        this.toast.success(`Library card '${card.barcode}' issued.`);
        this.showIssueCardModal.set(false);
        this.loadMember(this.member()!.id);
      },
      error: (err) => this.toast.error(err.error?.detail || 'Card issuance failed.')
    });
  }

  updateCardStatus(cardId: string, status: string): void {
    this.memberService.updateCardStatus(cardId, { status }).subscribe({
      next: () => {
        this.toast.success(`Card marked as ${status}.`);
        this.loadMember(this.member()!.id);
      },
      error: (err) => this.toast.error(err.error?.detail || 'Card update failed.')
    });
  }

  isExpired(dateStr: string): boolean {
    return new Date(dateStr) < new Date();
  }
}
