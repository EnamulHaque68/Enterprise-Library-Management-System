import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card" [class.card-bordered]="bordered">
      <div *ngIf="title || hasHeader" class="card-header">
        <div>
          <h3 *ngIf="title" class="card-title">{{ title }}</h3>
          <p *ngIf="subtitle" class="card-subtitle">{{ subtitle }}</p>
        </div>
        <div class="card-actions">
          <ng-content select="[card-actions]"></ng-content>
        </div>
      </div>
      <div class="card-body">
        <ng-content></ng-content>
      </div>
      <div *ngIf="hasFooter" class="card-footer">
        <ng-content select="[card-footer]"></ng-content>
      </div>
    </div>
  `,
  styles: [`
    .card {
      background-color: var(--color-bg-surface);
      border-radius: var(--radius-lg);
      box-shadow: var(--shadow-sm);
      overflow: hidden;
      display: flex;
      flex-direction: column;
    }
    .card-bordered {
      border: 1px solid var(--color-border);
    }
    .card-header {
      padding: var(--space-4) var(--space-5);
      border-bottom: 1px solid var(--color-border);
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--space-4);
    }
    .card-title {
      font-size: var(--font-size-md);
      font-weight: 600;
      color: var(--color-text-main);
    }
    .card-subtitle {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted);
      margin-top: var(--space-1);
    }
    .card-body {
      padding: var(--space-5);
      flex: 1 1 auto;
    }
    .card-footer {
      padding: var(--space-3) var(--space-5);
      background-color: var(--color-bg-muted);
      border-top: 1px solid var(--color-border);
    }
  `]
})
export class CardComponent {
  @Input() title?: string;
  @Input() subtitle?: string;
  @Input() bordered = true;
  @Input() hasHeader = false;
  @Input() hasFooter = false;
}
