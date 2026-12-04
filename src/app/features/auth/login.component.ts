import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { InputComponent } from '../../shared/components/input/input.component';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, InputComponent],
  template: `
    <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="login-form">
      <app-input
        label="Username or Email"
        placeholder="Enter your username or institutional email"
        formControlName="usernameOrEmail"
        [errorMessage]="getUsernameError()"
        [required]="true"
      >
        <span label-prefix class="label-icon" aria-hidden="true">
          <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <rect x="2" y="4" width="20" height="16" rx="2"/>
            <path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7"/>
          </svg>
        </span>
      </app-input>

      <app-input
        label="Password"
        type="password"
        placeholder="Enter your password"
        formControlName="password"
        [errorMessage]="getPasswordError()"
        [required]="true"
      >
        <span label-prefix class="label-icon" aria-hidden="true">
          <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <rect x="3" y="11" width="18" height="11" rx="2" ry="2"/>
            <path d="M7 11V7a5 5 0 0 1 10 0v4"/>
          </svg>
        </span>
        <a routerLink="/auth/forgot-password" label-suffix class="forgot-link">
          Forgot password?
        </a>
      </app-input>

      <div class="form-actions">
        <button type="submit" class="btn-signin" [disabled]="loginForm.invalid || isSubmitting">
          <svg *ngIf="!isSubmitting" viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4"/>
            <polyline points="10 17 15 12 10 7"/>
            <line x1="15" y1="12" x2="3" y2="12"/>
          </svg>
          <span *ngIf="isSubmitting" class="spinner-inline" aria-hidden="true"></span>
          <span>{{ isSubmitting ? 'Signing In...' : 'Sign In' }}</span>
        </button>
      </div>

      <div class="or-divider">
        <span>or</span>
      </div>

      <button type="button" class="btn-sso" (click)="onMicrosoftSignIn()">
        <svg viewBox="0 0 21 21" width="16" height="16" aria-hidden="true">
          <rect x="1" y="1" width="9" height="9" fill="#f25022"/>
          <rect x="11" y="1" width="9" height="9" fill="#7fba00"/>
          <rect x="1" y="11" width="9" height="9" fill="#00a4ef"/>
          <rect x="11" y="11" width="9" height="9" fill="#ffb900"/>
        </svg>
        <span>Sign in with Microsoft</span>
      </button>

      <div class="form-footer">
        <span class="footer-text">New user? </span>
        <a routerLink="/auth/register" class="register-link">Create an account</a>
      </div>
    </form>
  `,
  styles: [`
    .login-form {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .label-icon {
      display: inline-flex;
      align-items: center;
      color: #16a34a;
    }

    :host ::ng-deep .form-control {
      background-color: #eef4fb;
      border: 1px solid #dbe4f0;
      border-radius: 0.5rem;
      padding: 0.65rem 0.85rem;
      font-size: 0.9rem;
      color: #0f172a;
      transition: border-color 0.15s ease, box-shadow 0.15s ease, background-color 0.15s ease;
    }

    :host ::ng-deep .form-control:focus {
      background-color: #ffffff;
      border-color: #16a34a;
      box-shadow: 0 0 0 3px rgba(22, 163, 74, 0.15);
    }

    .forgot-link {
      font-size: 0.78rem;
      font-weight: 600;
      color: #15803d;
      text-decoration: none;
      cursor: pointer;
      transition: color 0.15s ease;
    }

    .forgot-link:hover {
      color: #166534;
      text-decoration: underline;
    }

    .form-actions {
      margin-top: 0.25rem;
    }

    .btn-signin {
      width: 100%;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 0.5rem;
      padding: 0.72rem 1.25rem;
      border: none;
      border-radius: 0.5rem;
      font-size: 0.95rem;
      font-weight: 600;
      color: #ffffff;
      background: linear-gradient(90deg, #14532d 0%, #166534 45%, #22c55e 100%);
      box-shadow: 0 6px 16px rgba(22, 101, 52, 0.28);
      cursor: pointer;
      transition: transform 0.12s ease, filter 0.15s ease, opacity 0.15s ease;
    }

    .btn-signin:hover:not(:disabled) {
      filter: brightness(1.05);
      transform: translateY(-1px);
    }

    .btn-signin:disabled {
      opacity: 0.65;
      cursor: not-allowed;
      transform: none;
    }

    .spinner-inline {
      width: 15px;
      height: 15px;
      border: 2px solid rgba(255, 255, 255, 0.85);
      border-right-color: transparent;
      border-radius: 50%;
      animation: spin 0.6s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    .or-divider {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      color: #94a3b8;
      font-size: 0.78rem;
      margin: 0.1rem 0;
    }

    .or-divider::before,
    .or-divider::after {
      content: '';
      flex: 1;
      height: 1px;
      background-color: #e2e8f0;
    }

    .or-divider span {
      padding: 0.15rem 0.5rem;
      background: #f8fafc;
      border-radius: 9999px;
      color: #64748b;
    }

    .btn-sso {
      width: 100%;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 0.55rem;
      padding: 0.65rem 1rem;
      background: #ffffff;
      border: 1px solid #cbd5e1;
      border-radius: 0.5rem;
      font-size: 0.88rem;
      font-weight: 500;
      color: #1e293b;
      cursor: pointer;
      transition: background-color 0.15s ease, border-color 0.15s ease;
    }

    .btn-sso:hover {
      background-color: #f8fafc;
      border-color: #94a3b8;
    }

    .form-footer {
      text-align: center;
      margin-top: 0.35rem;
    }

    .footer-text {
      font-size: 0.85rem;
      color: #64748b;
    }

    .register-link {
      font-size: 0.85rem;
      font-weight: 700;
      color: #1e293b;
      text-decoration: none;
      cursor: pointer;
      transition: color 0.15s ease;
    }

    .register-link:hover {
      color: #15803d;
      text-decoration: underline;
    }
  `]
})
export class LoginComponent {
  loginForm: FormGroup;
  isSubmitting = false;
  returnUrl = '/opac';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private toastService: ToastService
  ) {
    this.loginForm = this.fb.group({
      usernameOrEmail: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });

    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/opac';
  }

  getUsernameError(): string | undefined {
    const control = this.loginForm.get('usernameOrEmail');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Username or email is required.';
      if (control.errors['minlength']) return 'Username must be at least 3 characters.';
    }
    return undefined;
  }

  getPasswordError(): string | undefined {
    const control = this.loginForm.get('password');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Password is required.';
      if (control.errors['minlength']) return 'Password must be at least 6 characters.';
    }
    return undefined;
  }

  onMicrosoftSignIn(): void {
    this.toastService.info(
      'Microsoft Entra SSO is not configured for this institution yet. Please sign in with your institutional credentials.',
      'Microsoft SSO'
    );
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.isSubmitting = true;
      const { usernameOrEmail, password } = this.loginForm.value;

      this.authService.login({ usernameOrEmail, password }).subscribe({
        next: (response) => {
          this.isSubmitting = false;
          if (response.succeeded) {
            if (this.returnUrl && this.returnUrl !== '/opac') {
              this.router.navigateByUrl(this.returnUrl);
            } else {
              const roles = response.user?.roles || [];
              if (roles.includes('SuperAdmin')) {
                this.router.navigate(['/platform-admin']);
              } else if (roles.includes('InstitutionAdmin')) {
                this.router.navigate(['/institution-admin']);
              } else if (roles.includes('Librarian')) {
                this.router.navigate(['/librarian']);
              } else if (roles.includes('Member')) {
                this.router.navigate(['/member']);
              } else {
                this.router.navigateByUrl('/opac');
              }
            }
          }
        },
        error: () => {
          this.isSubmitting = false;
        }
      });
    } else {
      this.loginForm.markAllAsTouched();
    }
  }
}
