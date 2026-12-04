import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { AuthService } from '../../core/services/auth.service';
import { RegisterRequest } from '../../core/models/auth.models';

export function passwordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const password = control.get('password');
  const confirmPassword = control.get('confirmPassword');
  if (password && confirmPassword && password.value !== confirmPassword.value) {
    return { passwordsMismatch: true };
  }
  return null;
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonComponent, InputComponent],
  template: `
    <form [formGroup]="registerForm" (ngSubmit)="onSubmit()" class="register-form">
      <div class="names-row">
        <app-input
          label="First Name"
          placeholder="e.g. Tanvir"
          formControlName="firstName"
          [errorMessage]="getFieldError('firstName', 'First name is required.')"
          [required]="true"
        ></app-input>

        <app-input
          label="Last Name"
          placeholder="e.g. Ahmed"
          formControlName="lastName"
          [errorMessage]="getFieldError('lastName', 'Last name is required.')"
          [required]="true"
        ></app-input>
      </div>

      <app-input
        label="Email Address"
        type="email"
        placeholder="e.g. tanvir.ahmed@example.com"
        formControlName="email"
        [errorMessage]="getEmailError()"
        [required]="true"
      ></app-input>

      <app-input
        label="Phone Number"
        type="tel"
        placeholder="e.g. +880 1712-345678"
        formControlName="phoneNumber"
      ></app-input>

      <app-input
        label="Address"
        placeholder="e.g. House 42, Road 11, Banani, Dhaka"
        formControlName="address"
      ></app-input>

      <app-input
        label="Password"
        type="password"
        placeholder="At least 6 characters"
        formControlName="password"
        [errorMessage]="getPasswordError()"
        [required]="true"
      ></app-input>

      <app-input
        label="Confirm Password"
        type="password"
        placeholder="Re-enter your password"
        formControlName="confirmPassword"
        [errorMessage]="getConfirmPasswordError()"
        [required]="true"
      ></app-input>

      <div class="form-actions">
        <app-button variant="primary" type="submit" [disabled]="registerForm.invalid || isSubmitting">
          {{ isSubmitting ? 'Creating Account...' : 'Create Account' }}
        </app-button>
      </div>

      <div class="form-footer">
        <span class="footer-text">Already have an account? </span>
        <a routerLink="/auth/login" class="login-link">Sign In</a>
      </div>
    </form>
  `,
  styles: [`
    .register-form {
      display: flex;
      flex-direction: column;
      gap: var(--space-3, 0.75rem);
    }
    .names-row {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: var(--space-3, 0.75rem);
    }
    @media (max-width: 480px) {
      .names-row {
        grid-template-columns: 1fr;
      }
    }
    .form-actions {
      margin-top: var(--space-3, 0.75rem);
      button { width: 100%; }
    }
    .form-footer {
      text-align: center;
      margin-top: var(--space-3, 0.75rem);
    }
    .footer-text {
      font-size: var(--font-size-sm, 0.875rem);
      color: var(--color-text-muted, #64748b);
    }
    .login-link {
      font-size: var(--font-size-sm, 0.875rem);
      font-weight: 600;
      color: var(--color-primary, #2563eb);
      text-decoration: none;
      cursor: pointer;
      transition: color 0.15s ease;
      &:hover {
        color: var(--color-primary-hover, #1d4ed8);
        text-decoration: underline;
      }
    }
  `]
})
export class RegisterComponent {
  registerForm: FormGroup;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group(
      {
        firstName: ['', [Validators.required, Validators.minLength(2)]],
        lastName: ['', [Validators.required, Validators.minLength(2)]],
        email: ['', [Validators.required, Validators.email]],
        phoneNumber: ['+880 '],
        address: [''],
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', [Validators.required]]
      },
      { validators: passwordsMatchValidator }
    );
  }

  getFieldError(field: string, defaultMsg: string): string | undefined {
    const control = this.registerForm.get(field);
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return defaultMsg;
      if (control.errors['minlength']) return 'Must be at least 2 characters.';
    }
    return undefined;
  }

  getEmailError(): string | undefined {
    const control = this.registerForm.get('email');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Email address is required.';
      if (control.errors['email']) return 'Please enter a valid email address.';
    }
    return undefined;
  }

  getPasswordError(): string | undefined {
    const control = this.registerForm.get('password');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Password is required.';
      if (control.errors['minlength']) return 'Password must be at least 6 characters.';
    }
    return undefined;
  }

  getConfirmPasswordError(): string | undefined {
    const confirmControl = this.registerForm.get('confirmPassword');
    if (confirmControl?.touched) {
      if (confirmControl.errors?.['required']) return 'Please confirm your password.';
      if (this.registerForm.errors?.['passwordsMismatch']) return 'Passwords do not match.';
    }
    return undefined;
  }

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const val = this.registerForm.value;

    const req: RegisterRequest = {
      firstName: val.firstName.trim(),
      lastName: val.lastName.trim(),
      email: val.email.trim(),
      username: val.email.split('@')[0].trim(),
      password: val.password,
      phoneNumber: val.phoneNumber?.trim() || null,
      address: val.address?.trim() || null
    };

    this.authService.register(req).subscribe({
      next: () => {
        this.isSubmitting = false;
        const targetRoute = this.authService.getDefaultRouteForUser();
        this.router.navigate([targetRoute]);
      },
      error: () => {
        this.isSubmitting = false;
      }
    });
  }
}
