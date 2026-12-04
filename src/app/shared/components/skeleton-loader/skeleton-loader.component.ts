import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-skeleton-loader',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div
      *ngFor="let item of items"
      [class]="'skeleton skeleton-' + variant"
      [style.width]="width"
      [style.height]="height"
    ></div>
  `,
  styles: [`
    .skeleton {
      background: linear-gradient(90deg, #f1f5f9 25%, #e2e8f0 50%, #f1f5f9 75%);
      background-size: 200% 100%;
      animation: shimmer 1.5s infinite;
      margin-bottom: var(--space-2);
    }
    .skeleton-text {
      height: 14px;
      border-radius: var(--radius-sm);
    }
    .skeleton-rect {
      border-radius: var(--radius-md);
    }
    .skeleton-circle {
      border-radius: var(--radius-full);
    }
    @keyframes shimmer {
      0% { background-position: 200% 0; }
      100% { background-position: -200% 0; }
    }
  `]
})
export class SkeletonLoaderComponent {
  @Input() variant: 'text' | 'rect' | 'circle' = 'text';
  @Input() width = '100%';
  @Input() height = '14px';
  @Input() count = 1;

  get items(): number[] {
    return Array.from({ length: this.count }, (_, i) => i);
  }
}
