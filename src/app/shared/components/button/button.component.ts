import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  template: `
    <button
      [type]="type"
      [disabled]="disabled || loading"
      [class]="'btn btn-' + variant + ' btn-' + size"
      [class.btn-loading]="loading"
    >
      <span *ngIf="loading" class="spinner-small" aria-hidden="true"></span>
      <ng-content></ng-content>
    </button>
  `,
  styles: [`
    .btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: var(--space-2);
      font-weight: 500;
      border-radius: var(--radius-md);
      border: 1px solid transparent;
      cursor: pointer;
      transition: background-color var(--transition-fast), border-color var(--transition-fast);
      user-select: none;
      white-space: nowrap;

      &:focus-visible {
        outline: 2px solid var(--color-border-focus);
        outline-offset: 2px;
      }

      &:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
    }

    .btn-sm { padding: var(--space-1) var(--space-2); font-size: var(--font-size-xs); }
    .btn-md { padding: var(--space-2) var(--space-4); font-size: var(--font-size-sm); }
    .btn-lg { padding: var(--space-3) var(--space-6); font-size: var(--font-size-md); }

    .btn-primary {
      background-color: var(--color-primary);
      color: var(--color-text-inverse);
      &:hover:not(:disabled) { background-color: var(--color-primary-hover); }
    }

    .btn-secondary {
      background-color: var(--color-secondary);
      color: var(--color-text-inverse);
      &:hover:not(:disabled) { background-color: var(--color-secondary-hover); }
    }

    .btn-outline {
      background-color: transparent;
      border-color: var(--color-border);
      color: var(--color-text-main);
      &:hover:not(:disabled) { background-color: var(--color-bg-muted); }
    }

    .btn-danger {
      background-color: var(--color-danger);
      color: var(--color-text-inverse);
      &:hover:not(:disabled) { background-color: #991b1b; }
    }

    .btn-ghost {
      background-color: transparent;
      color: var(--color-text-muted);
      &:hover:not(:disabled) { background-color: var(--color-bg-muted); color: var(--color-text-main); }
    }

    .spinner-small {
      width: 14px;
      height: 14px;
      border: 2px solid currentColor;
      border-right-color: transparent;
      border-radius: 50%;
      animation: spin 0.6s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }
  `]
})
export class ButtonComponent {
  @Input() variant: 'primary' | 'secondary' | 'outline' | 'danger' | 'ghost' = 'primary';
  @Input() size: 'sm' | 'md' | 'lg' = 'md';
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() disabled = false;
  @Input() loading = false;
}
