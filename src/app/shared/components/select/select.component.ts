import { Component, Input, forwardRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';

export interface SelectOption {
  value: any;
  label: string;
}

@Component({
  selector: 'app-select',
  standalone: true,
  imports: [CommonModule, FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SelectComponent),
      multi: true
    }
  ],
  template: `
    <div class="form-group">
      <label *ngIf="label" [for]="id" class="form-label">
        {{ label }}
        <span *ngIf="required" class="required-indicator">*</span>
      </label>
      <select
        [id]="id"
        [disabled]="disabled"
        [value]="value"
        (change)="onSelectChange($event)"
        (blur)="onBlur()"
        class="form-select"
        [class.is-invalid]="!!errorMessage"
      >
        <option *ngIf="placeholder" value="" disabled selected>{{ placeholder }}</option>
        <option *ngFor="let option of options" [value]="option.value">
          {{ option.label }}
        </option>
      </select>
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
    .form-label {
      font-size: var(--font-size-xs);
      font-weight: 500;
      color: var(--color-text-main);
    }
    .required-indicator { color: var(--color-danger); }
    .form-select {
      width: 100%;
      padding: var(--space-2) var(--space-3);
      font-size: var(--font-size-sm);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-bg-surface);
      color: var(--color-text-main);

      &:focus {
        outline: none;
        border-color: var(--color-border-focus);
        box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
      }
      &.is-invalid { border-color: var(--color-danger); }
    }
    .form-error { font-size: var(--font-size-xs); color: var(--color-danger); }
  `]
})
export class SelectComponent implements ControlValueAccessor {
  @Input() id = 'select-' + Math.random().toString(36).substring(2, 7);
  @Input() label?: string;
  @Input() placeholder?: string;
  @Input() options: SelectOption[] = [];
  @Input() required = false;
  @Input() disabled = false;
  @Input() errorMessage?: string;

  public value: any = '';

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(val: any): void { this.value = val ?? ''; }
  registerOnChange(fn: any): void { this.onChange = fn; }
  registerOnTouched(fn: any): void { this.onTouched = fn; }
  setDisabledState?(isDisabled: boolean): void { this.disabled = isDisabled; }

  onSelectChange(event: Event): void {
    const val = (event.target as HTMLSelectElement).value;
    this.value = val;
    this.onChange(val);
  }

  onBlur(): void { this.onTouched(); }
}
