import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableColumn } from '../../models/table-column.model';
import { LoadingSpinnerComponent } from '../loading-spinner/loading-spinner.component';
import { EmptyStateComponent } from '../empty-state/empty-state.component';

@Component({
  selector: 'app-data-table',
  standalone: true,
  imports: [CommonModule, LoadingSpinnerComponent, EmptyStateComponent],
  template: `
    <div class="table-container">
      <table class="data-table">
        <thead>
          <tr>
            <th *ngFor="let col of columns" [style.width]="col.width" [class]="'text-' + (col.align || 'left')">
              {{ col.header }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr *ngIf="loading">
            <td [attr.colspan]="columns.length" class="table-loading">
              <app-loading-spinner size="sm" message="Loading records..."></app-loading-spinner>
            </td>
          </tr>
          <tr *ngIf="!loading && (!data || data.length === 0)">
            <td [attr.colspan]="columns.length" class="table-empty">
              <app-empty-state [title]="emptyTitle" [description]="emptyMessage"></app-empty-state>
            </td>
          </tr>
          <tr *ngFor="let row of (!loading ? data : [])">
            <td *ngFor="let col of columns" [class]="'text-' + (col.align || 'left')">
              {{ col.formatter ? col.formatter(row) : row[col.key] }}
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  `,
  styles: [`
    .table-container {
      width: 100%;
      overflow-x: auto;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
      background-color: var(--color-bg-surface);
    }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      text-align: left;
      font-size: var(--font-size-sm);

      thead th {
        background-color: var(--color-bg-muted);
        padding: var(--space-3) var(--space-4);
        font-weight: 600;
        color: var(--color-text-muted);
        border-bottom: 1px solid var(--color-border);
        font-size: var(--font-size-xs);
        text-transform: uppercase;
        letter-spacing: 0.05em;
      }

      tbody td {
        padding: var(--space-3) var(--space-4);
        border-bottom: 1px solid var(--color-border);
        color: var(--color-text-main);
      }

      tbody tr:last-child td {
        border-bottom: none;
      }

      tbody tr:hover:not(.table-loading):not(.table-empty) {
        background-color: var(--color-bg-muted);
      }
    }
    .text-left { text-align: left; }
    .text-center { text-align: center; }
    .text-right { text-align: right; }
    .table-loading, .table-empty {
      padding: var(--space-8) !important;
      text-align: center;
    }
  `]
})
export class DataTableComponent {
  @Input() columns: TableColumn[] = [];
  @Input() data: any[] = [];
  @Input() loading = false;
  @Input() emptyTitle = 'No data available';
  @Input() emptyMessage = 'There are no records to display.';
}
