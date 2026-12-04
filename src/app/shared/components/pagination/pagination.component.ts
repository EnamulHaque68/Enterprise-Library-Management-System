import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="totalCount > 0" class="pagination-wrapper">
      <div class="pagination-info">
        Showing {{ fromItem }} to {{ toItem }} of {{ totalCount }} entries
      </div>
      <div class="pagination-controls">
        <button
          type="button"
          class="page-btn"
          [disabled]="pageNumber <= 1"
          (click)="onPageChange(pageNumber - 1)"
          aria-label="Previous Page"
        >
          ‹
        </button>
        <span class="page-current">Page {{ pageNumber }} of {{ totalPages || 1 }}</span>
        <button
          type="button"
          class="page-btn"
          [disabled]="pageNumber >= totalPages"
          (click)="onPageChange(pageNumber + 1)"
          aria-label="Next Page"
        >
          ›
        </button>
      </div>
    </div>
  `,
  styles: [`
    .pagination-wrapper {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: var(--space-3) 0;
      font-size: var(--font-size-xs);
      color: var(--color-text-muted);
    }
    .pagination-controls {
      display: flex;
      align-items: center;
      gap: var(--space-2);
    }
    .page-btn {
      width: 28px;
      height: 28px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-md);
      background-color: var(--color-bg-surface);
      color: var(--color-text-main);
      cursor: pointer;
      font-size: var(--font-size-md);
      &:disabled {
        opacity: 0.4;
        cursor: not-allowed;
      }
      &:hover:not(:disabled) {
        background-color: var(--color-bg-muted);
      }
    }
    .page-current {
      font-weight: 500;
      color: var(--color-text-main);
    }
  `]
})
export class PaginationComponent {
  @Input() pageNumber = 1;
  @Input() pageSize = 10;
  @Input() totalCount = 0;
  @Input() totalPages = 1;

  @Output() pageChange = new EventEmitter<number>();

  get fromItem(): number {
    return (this.pageNumber - 1) * this.pageSize + 1;
  }

  get toItem(): number {
    return Math.min(this.pageNumber * this.pageSize, this.totalCount);
  }

  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.pageChange.emit(page);
    }
  }
}
