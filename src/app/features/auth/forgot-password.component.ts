import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonComponent, InputComponent],
  template: `
    <div class="forgot-wrapper">
      <div class="forgot-header">
        <h3 class="forgot-title">Forgot Password?</h3>
        <p class="forgot-subtitle">
          Enter your registered username or email and we will dispatch a secure reset link to your inbox.
        </p>
      </div>

      @if (isSubmitted && isSuccess) {
        <div class="success-box">
          <div class="success-icon">✉️</div>
          <h4>Check Your Email</h4>
          <p>
            If an account matches <strong>{{ submittedEmail }}</strong>, you will receive password reset instructions shortly.
          </p>
          <div class="action-row">
            <a routerLink="/auth/login" class="btn-primary-link">
              ← Return to Sign In
            </a>
          </div>
        </div>
      } @else {
        <form [formGroup]="forgotForm" (ngSubmit)="onSubmit()" class="forgot-form">
          <app-input
            label="Email Address"
            type="email"
            placeholder="e.g. user@institution.edu"
            formControlName="email"
            [errorMessage]="getEmailError()"
            [required]="true"
          ></app-input>

          <div class="form-actions">
            <app-button variant="primary" type="submit" [disabled]="forgotForm.invalid || isSubmitting">
              {{ isSubmitting ? 'Sending Instructions...' : 'Send Reset Link' }}
            </app-button>
          </div>

          <div class="form-footer">
            <a routerLink="/auth/login" class="back-link">← Back to Sign In</a>
            <span class="divider">•</span>
            <a routerLink="/opac" class="back-link">Public Catalog</a>
          </div>
        </form>
      }
    </div>
  `,
  styles: [`
    .forgot-wrapper {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .forgot-header {
      text-align: center;
      margin-bottom: var(--space-2);
    }
    .forgot-title {
      font-size: 1.25rem;
      font-weight: 700;
      color: #0f172a;
      margin: 0 0 0.35rem 0;
    }
    .forgot-subtitle {
      font-size: var(--font-size-xs, 0.8125rem);
      color: #64748b;
      margin: 0;
      line-height: 1.45;
    }
    .forgot-form {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .form-actions {
      margin-top: var(--space-1);
      button { width: 100%; }
    }
    .form-footer {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: var(--space-2);
      font-size: var(--font-size-xs, 0.8125rem);
      margin-top: var(--space-2);
    }
    .back-link {
      color: var(--color-primary, #2563eb);
      text-decoration: none;
      font-weight: 500;
      transition: color 0.15s ease;
      &:hover {
        color: var(--color-primary-hover, #1d4ed8);
        text-decoration: underline;
      }
    }
    .divider {
      color: #cbd5e1;
    }
    .success-box {
      text-align: center;
      padding: 1.5rem 1rem;
      background-color: #f0fdf4;
      border: 1px solid #bbf7d0;
      border-radius: var(--radius-lg, 0.5rem);
      color: #166534;
    }
    .success-icon {
      font-size: 2.25rem;
      margin-bottom: 0.5rem;
    }
    .success-box h4 {
      font-size: 1.1rem;
      font-weight: 700;
      margin: 0 0 0.5rem 0;
      color: #15803d;
    }
    .success-box p {
      font-size: 0.85rem;
      line-height: 1.5;
      color: #166534;
      margin: 0 0 1.25rem 0;
    }
    .action-row {
      display: flex;
      justify-content: center;
    }
    .btn-primary-link {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      background-color: var(--color-primary, #2563eb);
      color: #ffffff;
      padding: 0.5rem 1.25rem;
      border-radius: var(--radius-md, 0.375rem);
      font-size: 0.875rem;
      font-weight: 600;
      text-decoration: none;
      transition: background-color 0.15s ease;
      &:hover {
        background-color: var(--color-primary-hover, #1d4ed8);
      }
    }
  `]
})
export class ForgotPasswordComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);

  forgotForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email]]
  });

  isSubmitting = false;
  isSubmitted = false;
  isSuccess = false;
  submittedEmail = '';

  getEmailError(): string | undefined {
    const control = this.forgotForm.get('email');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Email address is required.';
      if (control.errors['email']) return 'Please enter a valid email address.';
    }
    return undefined;
  }

  onSubmit(): void {
    if (this.forgotForm.valid) {
      this.isSubmitting = true;
      const email = this.forgotForm.value.email.trim();

      this.authService.forgotPassword(email).subscribe({
        next: () => {
          this.isSubmitting = false;
          this.isSubmitted = true;
          this.isSuccess = true;
          this.submittedEmail = email;
        },
        error: () => {
          this.isSubmitting = false;
          this.isSubmitted = true;
          this.isSuccess = true;
          this.submittedEmail = email;
        }
      });
    } else {
      this.forgotForm.markAllAsTouched();
    }
  }
}
