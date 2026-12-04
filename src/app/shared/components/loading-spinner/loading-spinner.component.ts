import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div [class]="'spinner-wrapper' + (overlay ? ' overlay' : '')">
      <div [class]="'spinner spinner-' + size" role="status" aria-label="Loading">
        <span class="sr-only">Loading...</span>
      </div>
      <p *ngIf="message" class="spinner-message">{{ message }}</p>
    </div>
  `,
  styles: [`
    .spinner-wrapper {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: var(--space-4);
      gap: var(--space-2);
    }
    .spinner-wrapper.overlay {
      position: absolute;
      inset: 0;
      background-color: rgba(255, 255, 255, 0.7);
      backdrop-filter: blur(1px);
      z-index: 50;
    }
    .spinner {
      border: 3px solid var(--color-border);
      border-top-color: var(--color-primary);
      border-radius: 50%;
      animation: spin 0.7s linear infinite;
    }
    .spinner-sm { width: 18px; height: 18px; border-width: 2px; }
    .spinner-md { width: 32px; height: 32px; border-width: 3px; }
    .spinner-lg { width: 48px; height: 48px; border-width: 4px; }
    .spinner-message { font-size: var(--font-size-xs); color: var(--color-text-muted); }
    .sr-only { position: absolute; width: 1px; height: 1px; padding: 0; overflow: hidden; clip: rect(0,0,0,0); border: 0; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class LoadingSpinnerComponent {
  @Input() size: 'sm' | 'md' | 'lg' = 'md';
  @Input() overlay = false;
  @Input() message?: string;
}
