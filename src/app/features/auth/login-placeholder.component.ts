import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login-placeholder',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonComponent, InputComponent],
  template: `
    <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="login-form">
      <app-input
        label="Username or Email"
        placeholder="Enter your username or email"
        formControlName="username"
        [errorMessage]="getUsernameError()"
        [required]="true"
      ></app-input>

      <app-input
        label="Password"
        type="password"
        placeholder="Enter your password"
        formControlName="password"
        [errorMessage]="getPasswordError()"
        [required]="true"
      ></app-input>

      <div class="form-actions">
        <app-button variant="primary" type="submit" [disabled]="loginForm.invalid">
          Sign In
        </app-button>
      </div>

      <div class="form-footer">
        <a routerLink="/opac" class="text-sm">← Back to Public Catalog</a>
      </div>
    </form>
  `,
  styles: [`
    .login-form {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .form-actions {
      margin-top: var(--space-2);
      button { width: 100%; }
    }
    .form-footer {
      text-align: center;
      margin-top: var(--space-2);
    }
  `]
})
export class LoginPlaceholderComponent {
  loginForm: FormGroup;

  constructor(private fb: FormBuilder, private toastService: ToastService) {
    this.loginForm = this.fb.group({
      username: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  getUsernameError(): string | undefined {
    const control = this.loginForm.get('username');
    if (control?.touched && control?.errors) {
      if (control.errors['required']) return 'Username is required.';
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

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.toastService.info('Phase 4 Foundation: Full JWT login authentication will be connected in Phase 5.', 'Authentication Notice');
    } else {
      this.loginForm.markAllAsTouched();
    }
  }
}
