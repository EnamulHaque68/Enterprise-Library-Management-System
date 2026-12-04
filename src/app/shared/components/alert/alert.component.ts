import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-alert',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div [class]="'alert alert-' + type" role="alert">
      <div class="alert-content">
        <strong *ngIf="title" class="alert-title">{{ title }}</strong>
        <div class="alert-message">
          <ng-content></ng-content>
        </div>
      </div>
      <button *ngIf="dismissible" type="button" class="alert-close" (click)="dismiss()" aria-label="Dismiss alert">
        ×
      </button>
    </div>
  `,
  styles: [`
    .alert {
      padding: var(--space-3) var(--space-4);
      border-radius: var(--radius-md);
      display: flex;
      align-items: flex-start;
      justify-content: space-between;
      gap: var(--space-3);
      font-size: var(--font-size-sm);
      border-left: 4px solid transparent;
    }
    .alert-info {
      background-color: var(--color-info-bg);
      color: var(--color-info);
      border-left-color: var(--color-info);
    }
    .alert-success {
      background-color: var(--color-success-bg);
      color: var(--color-success);
      border-left-color: var(--color-success);
    }
    .alert-warning {
      background-color: var(--color-warning-bg);
      color: var(--color-warning);
      border-left-color: var(--color-warning);
    }
    .alert-danger {
      background-color: var(--color-danger-bg);
      color: var(--color-danger);
      border-left-color: var(--color-danger);
    }
    .alert-title { display: block; margin-bottom: var(--space-1); font-weight: 600; }
    .alert-close {
      background: none;
      border: none;
      font-size: 1.25rem;
      line-height: 1;
      cursor: pointer;
      color: inherit;
      opacity: 0.7;
      &:hover { opacity: 1; }
    }
  `]
})
export class AlertComponent {
  @Input() type: 'info' | 'success' | 'warning' | 'danger' = 'info';
  @Input() title?: string;
  @Input() dismissible = false;

  @Output() dismissed = new EventEmitter<void>();

  dismiss(): void {
    this.dismissed.emit();
  }
}
