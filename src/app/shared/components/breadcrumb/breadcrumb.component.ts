import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { BreadcrumbItem } from '../../models/breadcrumb-item.model';

@Component({
  selector: 'app-breadcrumb',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav aria-label="Breadcrumb" class="breadcrumb-nav">
      <ol class="breadcrumb-list">
        <li *ngFor="let item of items; let last = last" class="breadcrumb-item" [class.active]="last || item.active">
          <a *ngIf="!last && item.url" [routerLink]="item.url" class="breadcrumb-link">{{ item.label }}</a>
          <span *ngIf="last || !item.url" class="breadcrumb-current">{{ item.label }}</span>
          <span *ngIf="!last" class="breadcrumb-separator" aria-hidden="true">/</span>
        </li>
      </ol>
    </nav>
  `,
  styles: [`
    .breadcrumb-nav {
      margin-bottom: var(--space-4);
    }
    .breadcrumb-list {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      list-style: none;
      gap: var(--space-2);
      font-size: var(--font-size-xs);
    }
    .breadcrumb-item {
      display: inline-flex;
      align-items: center;
      gap: var(--space-2);
    }
    .breadcrumb-link {
      color: var(--color-text-muted);
      &:hover { color: var(--color-primary); }
    }
    .breadcrumb-current {
      color: var(--color-text-main);
      font-weight: 500;
    }
    .breadcrumb-separator {
      color: var(--color-text-subtle);
    }
  `]
})
export class BreadcrumbComponent {
  @Input() items: BreadcrumbItem[] = [];
}
