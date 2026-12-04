import { Component, Input, forwardRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';

@Component({
  selector: 'app-input',
  standalone: true,
  imports: [CommonModule, FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputComponent),
      multi: true
    }
  ],
  template: `
    <div class="form-group">
      <div class="label-container" *ngIf="label">
        <label [for]="id" class="form-label">
          <ng-content select="[label-prefix]"></ng-content>
          {{ label }}
          <span *ngIf="required" class="required-indicator">*</span>
        </label>
        <ng-content select="[label-suffix]"></ng-content>
      </div>

      <div class="input-wrapper" [class.has-toggle]="isPasswordType">
        <input
          [id]="id"
          [type]="computedType"
          [placeholder]="placeholder"
          [disabled]="disabled"
          [value]="value"
          (input)="onInputChange($event)"
          (blur)="onBlur()"
          class="form-control"
          [class.is-invalid]="!!errorMessage"
        />

        <button
          *ngIf="isPasswordType"
          type="button"
          class="password-toggle-btn"
          (click)="togglePasswordVisibility()"
          [attr.aria-label]="showPassword ? 'Hide password' : 'Show password'"
          [title]="showPassword ? 'Hide password' : 'Show password'"
          tabindex="-1"
        >
          <!-- Eye slashed (hide password) -->
          <svg *ngIf="showPassword" xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path>
            <line x1="1" y1="1" x2="23" y2="23"></line>
          </svg>
          <!-- Eye open (show password) -->
          <svg *ngIf="!showPassword" xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
            <circle cx="12" cy="12" r="3"></circle>
          </svg>
        </button>
      </div>

      <div *ngIf="hint && !errorMessage" class="form-hint">{{ hint }}</div>
      <div *ngIf="errorMessage" class="form-error">{{ errorMessage }}</div>
    </div>
  `,
  styles: [`
    .form-group {
      display: flex;
      flex-direction: column;
      gap: var(--space-1);
      width: 100%;
    }
    .label-container {
      display: flex;
      justify-content: space-between;
      align-items: center;
      width: 100%;
    }
    .form-label {
      display: inline-flex;
      align-items: center;
      gap: 0.375rem;
      font-size: var(--font-size-xs);
      font-weight: 600;
      color: var(--color-text-main);
    }
    .required-indicator {
      color: var(--color-danger);
    }
    .input-wrapper {
      position: relative;
      width: 100%;
      display: flex;
      align-items: center;
    }
    .input-wrapper.has-toggle .form-control {
      padding-right: 2.5rem;
    }
    .password-toggle-btn {
      position: absolute;
      right: 0.5rem;
      top: 50%;
      transform: translateY(-50%);
      display: flex;
      align-items: center;
      justify-content: center;
      background: none;
      border: none;
      padding: 0.25rem 0.35rem;
      color: #94a3b8;
      cursor: pointer;
      border-radius: var(--radius-sm, 0.25rem);
      transition: color 0.15s ease, background-color 0.15s ease;

      &:hover {
        color: #334155;
        background-color: #f1f5f9;
      }
      &:focus-visible {
        outline: 2px solid #3b82f6;
      }
    }
    .form-control {
      width: 100%;
      padding: var(--space-2) var(--space-3);
      font-size: var(--font-size-sm);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-bg-surface);
      color: var(--color-text-main);
      transition: border-color var(--transition-fast), box-shadow var(--transition-fast);

      &:focus {
        outline: none;
        border-color: var(--color-border-focus);
        box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
      }

      &:disabled {
        background-color: var(--color-bg-muted);
        cursor: not-allowed;
        opacity: 0.7;
      }

      &.is-invalid {
        border-color: var(--color-danger);
        &:focus {
          box-shadow: 0 0 0 3px rgba(185, 28, 28, 0.15);
        }
      }
    }
    .form-hint {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted);
    }
    .form-error {
      font-size: var(--font-size-xs);
      color: var(--color-danger);
    }
  `]
})
export class InputComponent implements ControlValueAccessor {
  @Input() id = 'input-' + Math.random().toString(36).substring(2, 7);
  @Input() label?: string;
  @Input() placeholder = '';
  @Input() type = 'text';
  @Input() required = false;
  @Input() disabled = false;
  @Input() hint?: string;
  @Input() errorMessage?: string;

  public value: any = '';
  public showPassword = false;

  get isPasswordType(): boolean {
    return this.type === 'password';
  }

  get computedType(): string {
    if (this.isPasswordType) {
      return this.showPassword ? 'text' : 'password';
    }
    return this.type;
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(val: any): void {
    this.value = val ?? '';
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState?(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  onInputChange(event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.value = val;
    this.onChange(val);
  }

  onBlur(): void {
    this.onTouched();
  }
}
