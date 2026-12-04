import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [CommonModule, ButtonComponent],
  template: `
    <div class="empty-state">
      <div class="empty-icon" aria-hidden="true">{{ icon }}</div>
      <h4 class="empty-title">{{ title }}</h4>
      <p class="empty-description">{{ description }}</p>
      <div *ngIf="actionText" class="empty-action">
        <app-button variant="primary" size="sm" (click)="onAction()">
          {{ actionText }}
        </app-button>
      </div>
    </div>
  `,
  styles: [`
    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      text-align: center;
      padding: var(--space-10) var(--space-4);
      background-color: var(--color-bg-surface);
      border: 1px dashed var(--color-border);
      border-radius: var(--radius-lg);
    }
    .empty-icon {
      font-size: 2.5rem;
      margin-bottom: var(--space-3);
      color: var(--color-text-subtle);
    }
    .empty-title {
      font-size: var(--font-size-md);
      font-weight: 600;
      color: var(--color-text-main);
      margin-bottom: var(--space-1);
    }
    .empty-description {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted);
      max-width: 320px;
      line-height: 1.5;
    }
    .empty-action {
      margin-top: var(--space-4);
    }
  `]
})
export class EmptyStateComponent {
  @Input() icon = '📁';
  @Input() title = 'No data found';
  @Input() description = 'There are no records matching your criteria.';
  @Input() actionText?: string;

  @Output() actionClicked = new EventEmitter<void>();

  onAction(): void {
    this.actionClicked.emit();
  }
}
