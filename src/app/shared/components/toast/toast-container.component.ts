import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService, ToastMessage } from '../../../core/services/toast.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-container" aria-live="polite">
      <div
        *ngFor="let toast of toastService.toasts()"
        [class]="'toast toast-' + toast.type"
      >
        <div class="toast-body">
          <strong *ngIf="toast.title" class="toast-title">{{ toast.title }}</strong>
          <div class="toast-message">{{ toast.message }}</div>
        </div>
        <button
          type="button"
          class="toast-close"
          (click)="toastService.dismiss(toast.id)"
          aria-label="Close notification"
        >
          ×
        </button>
      </div>
    </div>
  `,
  styles: [`
    .toast-container {
      position: fixed;
      bottom: var(--space-4);
      right: var(--space-4);
      z-index: 2000;
      display: flex;
      flex-direction: column;
      gap: var(--space-2);
      max-width: 380px;
      width: 100%;
      pointer-events: none;
    }
    .toast {
      pointer-events: auto;
      padding: var(--space-3) var(--space-4);
      border-radius: var(--radius-lg);
      box-shadow: var(--shadow-lg);
      background-color: var(--color-bg-surface);
      display: flex;
      align-items: flex-start;
      justify-content: space-between;
      gap: var(--space-3);
      border-left: 4px solid var(--color-border);
      animation: slideIn var(--transition-fast);
    }
    .toast-success { border-left-color: var(--color-success); }
    .toast-danger { border-left-color: var(--color-danger); }
    .toast-warning { border-left-color: var(--color-warning); }
    .toast-info { border-left-color: var(--color-info); }

    .toast-title { font-size: var(--font-size-xs); font-weight: 600; display: block; }
    .toast-message { font-size: var(--font-size-xs); color: var(--color-text-main); margin-top: 2px; }
    .toast-close {
      background: none;
      border: none;
      font-size: 1.25rem;
      color: var(--color-text-muted);
      cursor: pointer;
      line-height: 1;
      &:hover { color: var(--color-text-main); }
    }
    @keyframes slideIn { from { transform: translateX(100%); opacity: 0; } to { transform: translateX(0); opacity: 1; } }
  `]
})
export class ToastContainerComponent {
  constructor(public toastService: ToastService) {}
}
