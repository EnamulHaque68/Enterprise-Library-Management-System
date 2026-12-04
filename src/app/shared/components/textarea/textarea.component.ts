import { Component, Input, forwardRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';

@Component({
  selector: 'app-textarea',
  standalone: true,
  imports: [CommonModule, FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => TextareaComponent),
      multi: true
    }
  ],
  template: `
    <div class="form-group">
      <label *ngIf="label" [for]="id" class="form-label">
        {{ label }}
        <span *ngIf="required" class="required-indicator">*</span>
      </label>
      <textarea
        [id]="id"
        [rows]="rows"
        [placeholder]="placeholder"
        [disabled]="disabled"
        [value]="value"
        (input)="onInputChange($event)"
        (blur)="onBlur()"
        class="form-control"
        [class.is-invalid]="!!errorMessage"
      ></textarea>
      <div *ngIf="errorMessage" class="form-error">{{ errorMessage }}</div>
    </div>
  `,
  styles: [`
    .form-group { display: flex; flex-direction: column; gap: var(--space-1); width: 100%; }
    .form-label { font-size: var(--font-size-xs); font-weight: 500; color: var(--color-text-main); }
    .required-indicator { color: var(--color-danger); }
    .form-control {
      width: 100%;
      padding: var(--space-2) var(--space-3);
      font-size: var(--font-size-sm);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-bg-surface);
      color: var(--color-text-main);
      resize: vertical;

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
export class TextareaComponent implements ControlValueAccessor {
  @Input() id = 'textarea-' + Math.random().toString(36).substring(2, 7);
  @Input() label?: string;
  @Input() placeholder = '';
  @Input() rows = 3;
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

  onInputChange(event: Event): void {
    const val = (event.target as HTMLTextAreaElement).value;
    this.value = val;
    this.onChange(val);
  }

  onBlur(): void { this.onTouched(); }
}
