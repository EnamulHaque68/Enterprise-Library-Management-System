import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'app-error-state',
  standalone: true,
  imports: [CommonModule, ButtonComponent],
  template: `
    <div class="error-state" role="alert">
      <div class="error-icon" aria-hidden="true">⚠️</div>
      <h4 class="error-title">{{ title }}</h4>
      <p class="error-message">{{ message }}</p>
      <div *ngIf="correlationId" class="error-correlation">
        Trace ID: <code>{{ correlationId }}</code>
      </div>
      <div *ngIf="retryable" class="error-action">
        <app-button variant="outline" size="sm" (click)="onRetry()">
          Try Again
        </app-button>
      </div>
    </div>
  `,
  styles: [`
    .error-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      text-align: center;
      padding: var(--space-8) var(--space-4);
      background-color: var(--color-danger-bg);
      border: 1px solid rgba(185, 28, 28, 0.2);
      border-radius: var(--radius-lg);
    }
    .error-icon { font-size: 2.5rem; margin-bottom: var(--space-2); }
    .error-title { font-size: var(--font-size-md); font-weight: 600; color: var(--color-danger); }
    .error-message { font-size: var(--font-size-xs); color: var(--color-text-main); margin-top: var(--space-1); max-width: 400px; }
    .error-correlation {
      margin-top: var(--space-2);
      font-size: var(--font-size-xs);
      color: var(--color-text-muted);
      code { font-family: var(--font-family-mono); background: rgba(0,0,0,0.05); padding: 2px 4px; border-radius: 4px; }
    }
    .error-action { margin-top: var(--space-4); }
  `]
})
export class ErrorStateComponent {
  @Input() title = 'An error occurred';
  @Input() message = 'Failed to load information from the server.';
  @Input() correlationId?: string;
  @Input() retryable = true;

  @Output() retry = new EventEmitter<void>();

  onRetry(): void {
    this.retry.emit();
  }
}
