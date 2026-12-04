import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MemberPortalService } from '../../core/services/member-portal.service';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-security',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule
  ],
  template: `
    <div class="security-page">
      <div class="page-header">
        <div>
          <h2>Account Security & Password Management</h2>
          <p class="text-muted">Manage your patron account credentials, update your login password, and review security settings.</p>
        </div>
      </div>

      <div class="security-layout">
        <!-- Password Change Card -->
        <div class="security-card">
          <div class="card-head">
            <h3>Change Account Password</h3>
            <p class="card-sub">Choose a strong password with at least 8 characters including uppercase, lowercase, numbers, and symbols.</p>
          </div>

          <form [formGroup]="passwordForm" (ngSubmit)="onChangePassword()">
            <div class="form-group">
              <label for="currentPassword">Current Password</label>
              <input
                id="currentPassword"
                type="password"
                formControlName="currentPassword"
                placeholder="Enter your current password"
                class="form-control"
                [class.is-invalid]="passwordForm.get('currentPassword')?.invalid && passwordForm.get('currentPassword')?.touched"
              />
              <span *ngIf="passwordForm.get('currentPassword')?.invalid && passwordForm.get('currentPassword')?.touched" class="field-error">
                Current password is required.
              </span>
            </div>

            <div class="form-group">
              <label for="newPassword">New Password</label>
              <input
                id="newPassword"
                type="password"
                formControlName="newPassword"
                placeholder="Enter a new strong password"
                class="form-control"
                [class.is-invalid]="passwordForm.get('newPassword')?.invalid && passwordForm.get('newPassword')?.touched"
              />
              <span *ngIf="passwordForm.get('newPassword')?.invalid && passwordForm.get('newPassword')?.touched" class="field-error">
                Password must be at least 8 characters long.
              </span>
            </div>

            <div class="form-group">
              <label for="confirmNewPassword">Confirm New Password</label>
              <input
                id="confirmNewPassword"
                type="password"
                formControlName="confirmNewPassword"
                placeholder="Confirm your new password"
                class="form-control"
                [class.is-invalid]="passwordForm.get('confirmNewPassword')?.invalid && passwordForm.get('confirmNewPassword')?.touched"
              />
              <span *ngIf="passwordsMismatch" class="field-error">
                Passwords do not match.
              </span>
            </div>

            <!-- Password Policy Checklist -->
            <div class="policy-box">
              <span class="policy-title">Security Requirements:</span>
              <ul class="policy-list">
                <li [class.checked]="hasLength">At least 8 characters</li>
                <li [class.checked]="hasUppercase">At least one uppercase letter (A-Z)</li>
                <li [class.checked]="hasLowercase">At least one lowercase letter (a-z)</li>
                <li [class.checked]="hasNumber">At least one numerical digit (0-9)</li>
                <li [class.checked]="hasSpecial">At least one special symbol (!@#$%^&*)</li>
              </ul>
            </div>

            <div class="form-actions">
              <button
                type="submit"
                class="btn-save"
                [disabled]="submitting || passwordForm.invalid || passwordsMismatch">
                {{ submitting ? 'Updating Password...' : 'Update Password' }}
              </button>
            </div>
          </form>
        </div>

        <!-- Security Best Practices & Patron Tips -->
        <div class="tips-column">
          <div class="tip-card">
            <h4>🛡️ Account Protection Tips</h4>
            <ul class="tip-list">
              <li><strong>Do not share credentials:</strong> Never share your patron login with peers or family members.</li>
              <li><strong>Barcodes & PINs:</strong> Your digital barcode gives physical borrowing access at checkout desks.</li>
              <li><strong>Public Computers:</strong> Always click "Sign Out" when accessing the portal from campus or library workstations.</li>
              <li><strong>Multi-Tenant Isolation:</strong> Your patron records are strictly isolated and never accessible by other institutions.</li>
            </ul>
          </div>

          <div class="session-card" *ngIf="authService.currentUser() as user">
            <h4>Active Session</h4>
            <div class="session-details">
              <div><span class="lbl">Account:</span> <span class="val">{{ user.email }}</span></div>
              <div><span class="lbl">User ID:</span> <span class="val"><code>{{ user.id }}</code></span></div>
              <div><span class="lbl">Role:</span> <span class="val">{{ user.roles?.join(', ') || 'Patron' }}</span></div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .security-page { display: flex; flex-direction: column; gap: 1.5rem; }
    .page-header h2 { margin: 0 0 0.35rem 0; font-size: 1.5rem; color: #0f172a; }
    .security-layout {
      display: grid;
      grid-template-columns: 1fr 360px;
      gap: 1.5rem;
    }
    @media (max-width: 900px) {
      .security-layout { grid-template-columns: 1fr; }
    }
    .security-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.5rem;
    }
    .card-head {
      margin-bottom: 1.25rem;
      h3 { margin: 0 0 0.25rem 0; font-size: 1.15rem; color: #1e293b; }
      .card-sub { margin: 0; font-size: 0.85rem; color: #64748b; }
    }
    .form-group {
      margin-bottom: 1.15rem;
      label {
        display: block;
        font-size: 0.875rem;
        font-weight: 600;
        color: #334155;
        margin-bottom: 0.35rem;
      }
    }
    .form-control {
      width: 100%;
      padding: 0.6rem 0.8rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.9rem;
      outline: none;
      transition: border-color 0.2s;
      &:focus { border-color: #2563eb; box-shadow: 0 0 0 3px rgba(37,99,235,0.1); }
      &.is-invalid { border-color: #ef4444; }
    }
    .field-error {
      display: block;
      font-size: 0.775rem;
      color: #dc2626;
      margin-top: 0.25rem;
    }
    .policy-box {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1rem;
      margin-bottom: 1.5rem;
    }
    .policy-title {
      font-size: 0.8rem;
      font-weight: 700;
      color: #475569;
      display: block;
      margin-bottom: 0.5rem;
    }
    .policy-list {
      margin: 0;
      padding-left: 1.25rem;
      font-size: 0.8rem;
      color: #64748b;
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
      li.checked { color: #166534; font-weight: 600; }
    }
    .form-actions { display: flex; justify-content: flex-end; }
    .btn-save {
      background: #2563eb;
      color: #fff;
      border: none;
      padding: 0.65rem 1.5rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 600;
      cursor: pointer;
      &:hover:not(:disabled) { background: #1d4ed8; }
      &:disabled { background: #cbd5e1; cursor: not-allowed; }
    }
    .tips-column { display: flex; flex-direction: column; gap: 1.25rem; }
    .tip-card, .session-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 1.25rem;
      h4 { margin: 0 0 0.75rem 0; font-size: 0.95rem; color: #1e293b; }
    }
    .tip-list {
      margin: 0;
      padding-left: 1.15rem;
      font-size: 0.825rem;
      color: #475569;
      display: flex;
      flex-direction: column;
      gap: 0.6rem;
      line-height: 1.35;
    }
    .session-details {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      font-size: 0.825rem;
      .lbl { color: #64748b; margin-right: 0.4rem; }
      .val { color: #1e293b; font-weight: 600; }
    }
  `]
})
export class MemberSecurityComponent implements OnInit {
  private readonly memberPortalService = inject(MemberPortalService);
  readonly authService = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);
  private readonly cdr = inject(ChangeDetectorRef);

  submitting = false;

  passwordForm: FormGroup = this.fb.group({
    currentPassword: ['', [Validators.required]],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmNewPassword: ['', [Validators.required]]
  });

  get passwordsMismatch(): boolean {
    const p1 = this.passwordForm.get('newPassword')?.value;
    const p2 = this.passwordForm.get('confirmNewPassword')?.value;
    return !!p1 && !!p2 && p1 !== p2;
  }

  get hasLength(): boolean {
    return (this.passwordForm.get('newPassword')?.value || '').length >= 8;
  }
  get hasUppercase(): boolean {
    return /[A-Z]/.test(this.passwordForm.get('newPassword')?.value || '');
  }
  get hasLowercase(): boolean {
    return /[a-z]/.test(this.passwordForm.get('newPassword')?.value || '');
  }
  get hasNumber(): boolean {
    return /[0-9]/.test(this.passwordForm.get('newPassword')?.value || '');
  }
  get hasSpecial(): boolean {
    return /[^a-zA-Z0-9]/.test(this.passwordForm.get('newPassword')?.value || '');
  }

  ngOnInit(): void {}

  onChangePassword(): void {
    if (this.passwordForm.invalid || this.passwordsMismatch) return;

    this.submitting = true;
    const req = {
      currentPassword: this.passwordForm.get('currentPassword')?.value,
      newPassword: this.passwordForm.get('newPassword')?.value,
      confirmNewPassword: this.passwordForm.get('confirmNewPassword')?.value
    };

    this.memberPortalService.changePassword(req).subscribe({
      next: () => {
        this.toast.success('Your account password has been updated.', 'Password Changed');
        this.passwordForm.reset();
        this.submitting = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        const msg = err.error?.detail || err.error?.message || 'Password update failed. Verify your current password.';
        this.toast.error(msg, 'Security Error');
        this.submitting = false;
        this.cdr.markForCheck();
      }
    });
  }
}
