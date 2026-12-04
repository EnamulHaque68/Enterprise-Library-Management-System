import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MemberService } from '../../core/services/member.service';
import { MembershipType } from '../../core/models/member.models';
import { CardComponent } from '../../shared/components/card/card.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { BreadcrumbComponent } from '../../shared/components/breadcrumb/breadcrumb.component';
import { BreadcrumbItem } from '../../shared/models/breadcrumb-item.model';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-form',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, CardComponent, ButtonComponent, BreadcrumbComponent],
  template: `
    <app-breadcrumb [items]="breadcrumbs"></app-breadcrumb>

    <div class="page-header mb-6">
      <h1 class="text-2xl font-bold">{{ isEditMode() ? 'Edit Patron Profile' : 'Register New Patron' }}</h1>
      <p class="text-muted">{{ isEditMode() ? 'Update contact, category, and preferences.' : 'Enter personal details and assign membership privileges.' }}</p>
    </div>

    <app-card [title]="isEditMode() ? 'Edit Member Information' : 'Patron Registration Form'">
      <form [formGroup]="form" (ngSubmit)="onSubmit()" class="member-form space-y-6">
        
        <!-- Name Information -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm font-medium mb-1">First Name *</label>
            <input type="text" formControlName="firstName" class="form-control w-full" placeholder="e.g. John" />
            <div *ngIf="form.get('firstName')?.invalid && form.get('firstName')?.touched" class="text-danger text-xs mt-1">
              First name is required.
            </div>
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Last Name *</label>
            <input type="text" formControlName="lastName" class="form-control w-full" placeholder="e.g. Doe" />
            <div *ngIf="form.get('lastName')?.invalid && form.get('lastName')?.touched" class="text-danger text-xs mt-1">
              Last name is required.
            </div>
          </div>
        </div>

        <!-- Contact Information -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm font-medium mb-1">Email Address *</label>
            <input type="email" formControlName="email" class="form-control w-full" placeholder="john.doe@example.com" />
            <div *ngIf="form.get('email')?.invalid && form.get('email')?.touched" class="text-danger text-xs mt-1">
              A valid email address is required.
            </div>
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Phone Number</label>
            <input type="tel" formControlName="phoneNumber" class="form-control w-full" placeholder="+1 (555) 000-0000" />
          </div>
        </div>

        <!-- Membership Type & Category -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm font-medium mb-1">Membership Type *</label>
            <select formControlName="membershipTypeId" class="form-control w-full">
              <option value="">Select Membership Type</option>
              <option *ngFor="let t of membershipTypes()" [value]="t.id">
                {{ t.name }} ({{ t.durationMonths }} mos, max {{ t.maxSimultaneousLoans }} loans)
              </option>
            </select>
            <div *ngIf="form.get('membershipTypeId')?.invalid && form.get('membershipTypeId')?.touched" class="text-danger text-xs mt-1">
              Membership type is required.
            </div>
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Patron Category *</label>
            <select formControlName="memberCategory" class="form-control w-full">
              <option value="Student">Student</option>
              <option value="Faculty">Faculty & Staff</option>
              <option value="Public">Public Patron</option>
              <option value="Corporate">Corporate</option>
              <option value="Other">Other</option>
            </select>
          </div>
        </div>

        <!-- Date of Birth & Address -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm font-medium mb-1">Date of Birth</label>
            <input type="date" formControlName="dateOfBirth" class="form-control w-full" />
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Physical Address</label>
            <input type="text" formControlName="address" class="form-control w-full" placeholder="123 Academic Way, City" />
          </div>
        </div>

        <!-- Initial Card Barcode (Create Mode Only) -->
        <div *ngIf="!isEditMode()" class="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm font-medium mb-1">Initial Card Barcode (Optional)</label>
            <input type="text" formControlName="initialCardBarcode" class="form-control w-full" placeholder="Leave empty for auto-generation" />
            <span class="text-xs text-muted">A primary active library card will be issued automatically.</span>
          </div>
          <div>
            <label class="block text-sm font-medium mb-1">Custom Member Number (Optional)</label>
            <input type="text" formControlName="membershipNumber" class="form-control w-full" placeholder="Leave empty for auto MEM-2026-XXXXX" />
          </div>
        </div>

        <!-- Notes -->
        <div>
          <label class="block text-sm font-medium mb-1">Administrative Notes</label>
          <textarea formControlName="notes" rows="3" class="form-control w-full" placeholder="Any special accommodations or student ID notes..."></textarea>
        </div>

        <!-- Form Actions -->
        <div class="flex gap-3 justify-end pt-4 border-t">
          <a routerLink="/members" class="btn btn-secondary">
            <app-button variant="secondary" type="button">Cancel</app-button>
          </a>
          <app-button variant="primary" type="submit" [disabled]="form.invalid || submitting()">
            {{ submitting() ? 'Saving...' : (isEditMode() ? 'Update Profile' : 'Complete Registration') }}
          </app-button>
        </div>
      </form>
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
    .text-danger { color: #dc2626; }
    .text-muted { color: var(--color-text-muted); }
  `]
})
export class MemberFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly memberService = inject(MemberService);
  private readonly toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  memberId = signal<string | null>(null);
  submitting = signal<boolean>(false);
  membershipTypes = signal<MembershipType[]>([]);

  breadcrumbs: BreadcrumbItem[] = [
    { label: 'Home', url: '/' },
    { label: 'Members', url: '/members' },
    { label: 'Register', active: true }
  ];

  form: FormGroup = this.fb.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    phoneNumber: [''],
    membershipTypeId: ['', Validators.required],
    memberCategory: ['Student', Validators.required],
    dateOfBirth: [''],
    address: [''],
    membershipNumber: [''],
    initialCardBarcode: [''],
    notes: ['']
  });

  ngOnInit(): void {
    this.loadMembershipTypes();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.memberId.set(id);
      this.breadcrumbs[2] = { label: 'Edit Member', active: true };
      this.loadMember(id);
    }
  }

  loadMembershipTypes(): void {
    this.memberService.getMembershipTypes().subscribe({
      next: (types) => this.membershipTypes.set(types),
      error: () => this.toast.error('Failed to load membership types.')
    });
  }

  loadMember(id: string): void {
    this.memberService.getMemberById(id).subscribe({
      next: (m) => {
        this.form.patchValue({
          firstName: m.firstName,
          lastName: m.lastName,
          email: m.email,
          phoneNumber: m.phoneNumber,
          membershipTypeId: m.membershipTypeId,
          memberCategory: m.memberCategory,
          dateOfBirth: m.dateOfBirth ? m.dateOfBirth.substring(0, 10) : '',
          address: m.address,
          notes: m.notes
        });
      },
      error: () => {
        this.toast.error('Failed to load member profile.');
        this.router.navigate(['/members']);
      }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) return;

    this.submitting.set(true);
    const val = this.form.value;

    if (this.isEditMode() && this.memberId()) {
      this.memberService.updateMember(this.memberId()!, {
        firstName: val.firstName,
        lastName: val.lastName,
        email: val.email,
        phoneNumber: val.phoneNumber,
        address: val.address,
        dateOfBirth: val.dateOfBirth || null,
        memberCategory: val.memberCategory,
        membershipTypeId: val.membershipTypeId,
        notes: val.notes
      }).subscribe({
        next: () => {
          this.toast.success('Member profile updated successfully.');
          this.router.navigate(['/members', this.memberId()]);
        },
        error: (err) => {
          this.toast.error(err.error?.detail || 'Failed to update member.');
          this.submitting.set(false);
        }
      });
    } else {
      this.memberService.createMember({
        firstName: val.firstName,
        lastName: val.lastName,
        email: val.email,
        phoneNumber: val.phoneNumber,
        address: val.address,
        dateOfBirth: val.dateOfBirth || null,
        memberCategory: val.memberCategory,
        membershipTypeId: val.membershipTypeId,
        membershipNumber: val.membershipNumber || undefined,
        initialCardBarcode: val.initialCardBarcode || undefined,
        notes: val.notes
      }).subscribe({
        next: (created) => {
          this.toast.success(`Member '${created.membershipNumber}' registered successfully.`);
          this.router.navigate(['/members', created.id]);
        },
        error: (err) => {
          this.toast.error(err.error?.detail || 'Failed to register member.');
          this.submitting.set(false);
        }
      });
    }
  }
}
