import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuditService } from '../../core/services/audit.service';
import { AuditLogDto, AuditLogFilterDto, PagedAuditLogResult } from '../../core/models/audit.models';

@Component({
  selector: 'app-audit-logs-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="audit-container">
      <!-- Header -->
      <div class="audit-header">
        <div class="header-titles">
          <h1>System Audit Logs & Activity Trail</h1>
          <p>Tenant-isolated compliance and security audit logs with sensitive credential redaction and RFC 4180 CSV export.</p>
        </div>
        <div class="header-actions">
          <button
            class="btn btn-secondary"
            [disabled]="isLoading() || isExporting()"
            (click)="exportCsv()"
            title="Export filtered audit logs as sanitized CSV">
            <span *ngIf="isExporting()">⏳ Exporting...</span>
            <span *ngIf="!isExporting()">📥 Export to CSV</span>
          </button>
          <button
            class="btn btn-primary"
            [disabled]="isLoading()"
            (click)="loadAuditLogs(1)">
            <span *ngIf="isLoading()">⏳ Refreshing...</span>
            <span *ngIf="!isLoading()">🔄 Refresh</span>
          </button>
        </div>
      </div>

      <!-- Error Banner -->
      <div class="alert alert-danger" *ngIf="errorMessage()">
        {{ errorMessage() }}
      </div>

      <!-- Filters Card -->
      <div class="filter-card">
        <div class="filter-grid">
          <div class="form-group">
            <label for="searchTerm">Search</label>
            <input
              id="searchTerm"
              type="text"
              class="form-control"
              [(ngModel)]="filter.searchTerm"
              placeholder="Search user, entity, or keyword..."
              (keyup.enter)="loadAuditLogs(1)" />
          </div>

          <div class="form-group">
            <label for="actionSelect">Action</label>
            <select id="actionSelect" class="form-control" [(ngModel)]="filter.action" (change)="loadAuditLogs(1)">
              <option [ngValue]="null">All Actions</option>
              <option value="Create">Create</option>
              <option value="Update">Update</option>
              <option value="Delete">Delete</option>
              <option value="Login">Login</option>
              <option value="FailedLogin">Failed Login</option>
              <option value="Export">Export</option>
              <option value="SystemSettingChanged">System Setting Changed</option>
              <option value="LibraryPolicyUpdated">Library Policy Updated</option>
              <option value="TenantStatusChanged">Tenant Status Changed</option>
            </select>
          </div>

          <div class="form-group">
            <label for="entityTypeSelect">Entity Type</label>
            <select id="entityTypeSelect" class="form-control" [(ngModel)]="filter.entityType" (change)="loadAuditLogs(1)">
              <option [ngValue]="null">All Entities</option>
              <option value="Book">Book</option>
              <option value="Member">Member</option>
              <option value="Loan">Loan</option>
              <option value="Reservation">Reservation</option>
              <option value="Fine">Fine</option>
              <option value="Payment">Payment</option>
              <option value="User">User</option>
              <option value="SystemSetting">System Setting</option>
              <option value="Tenant">Tenant</option>
            </select>
          </div>

          <div class="form-group">
            <label for="fromDate">From (UTC)</label>
            <input id="fromDate" type="date" class="form-control" [(ngModel)]="filter.fromDate" (change)="loadAuditLogs(1)" />
          </div>

          <div class="form-group">
            <label for="toDate">To (UTC)</label>
            <input id="toDate" type="date" class="form-control" [(ngModel)]="filter.toDate" (change)="loadAuditLogs(1)" />
          </div>

          <div class="form-group filter-actions">
            <button class="btn btn-outline" (click)="resetFilters()">Clear Filters</button>
          </div>
        </div>
      </div>

      <!-- Logs Table -->
      <div class="table-card">
        <div class="table-responsive">
          <table class="data-table">
            <thead>
              <tr>
                <th>Timestamp (UTC)</th>
                <th>User</th>
                <th>Action</th>
                <th>Entity Type</th>
                <th>Entity ID</th>
                <th>IP Address</th>
                <th>Changes</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngIf="isLoading()">
                <td colspan="7" class="loading-cell">Loading audit logs...</td>
              </tr>
              <tr *ngIf="!isLoading() && (!logsResult() || logsResult()!.items.length === 0)">
                <td colspan="7" class="empty-cell">No audit log records found matching the specified criteria.</td>
              </tr>
              <tr *ngFor="let log of logsResult()?.items">
                <td class="timestamp-cell">{{ log.timestampUtc | date:'yyyy-MM-dd HH:mm:ss' }}</td>
                <td>
                  <span class="user-badge" [title]="log.userId || 'System'">
                    {{ log.userName || 'System / Automated' }}
                  </span>
                </td>
                <td>
                  <span class="badge" [ngClass]="getActionBadgeClass(log.action)">
                    {{ log.action }}
                  </span>
                </td>
                <td><span class="entity-badge">{{ log.entityType || 'Unknown' }}</span></td>
                <td class="mono-cell" [title]="log.entityId || ''">
                  {{ (log.entityId || '') | slice:0:13 }}{{ (log.entityId && log.entityId.length > 13) ? '...' : '' }}
                </td>
                <td class="mono-cell">{{ log.ipAddress || '—' }}</td>
                <td>
                  <button
                    class="btn-sm btn-link"
                    *ngIf="log.oldValuesJson || log.newValuesJson"
                    (click)="openDiffModal(log)">
                    🔍 View Diff
                  </button>
                  <span *ngIf="!log.oldValuesJson && !log.newValuesJson" class="text-muted">—</span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Pagination Bar -->
        <div class="pagination-bar" *ngIf="logsResult() && logsResult()!.totalCount > 0">
          <div class="page-info">
            Showing {{ (logsResult()!.pageNumber - 1) * logsResult()!.pageSize + 1 }} to
            {{ Math.min(logsResult()!.pageNumber * logsResult()!.pageSize, logsResult()!.totalCount) }}
            of {{ logsResult()!.totalCount }} entries
          </div>
          <div class="page-controls">
            <button
              class="btn-page"
              [disabled]="!logsResult()!.hasPreviousPage || isLoading()"
              (click)="loadAuditLogs(logsResult()!.pageNumber - 1)">
              &laquo; Previous
            </button>
            <span class="current-page">Page {{ logsResult()!.pageNumber }} of {{ logsResult()!.totalPages }}</span>
            <button
              class="btn-page"
              [disabled]="!logsResult()!.hasNextPage || isLoading()"
              (click)="loadAuditLogs(logsResult()!.pageNumber + 1)">
              Next &raquo;
            </button>
          </div>
        </div>
      </div>

      <!-- Diff / Inspection Modal -->
      <div class="modal-overlay" *ngIf="selectedLog() as logDetail" (click)="closeDiffModal()" (keydown.escape)="closeDiffModal()">
        <div class="modal-content" role="dialog" aria-modal="true" aria-labelledby="audit-modal-title" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3 id="audit-modal-title">Audit Snapshot: {{ logDetail.action }} on {{ logDetail.entityType }}</h3>
            <button type="button" class="btn-close" aria-label="Close audit detail dialog" (click)="closeDiffModal()">&times;</button>
          </div>
          <div class="modal-body">
            <div class="meta-grid">
              <div><strong>Entity ID:</strong> <code>{{ logDetail.entityId || '—' }}</code></div>
              <div><strong>User:</strong> {{ logDetail.userName || 'System' }}</div>
              <div><strong>Timestamp:</strong> {{ logDetail.timestampUtc | date:'medium' }}</div>
              <div><strong>IP Address:</strong> {{ logDetail.ipAddress || '—' }}</div>
              <div class="full-width" *ngIf="logDetail.userAgent">
                <strong>User Agent:</strong> <span class="text-xs">{{ logDetail.userAgent }}</span>
              </div>
            </div>

            <div class="diff-container">
              <div class="diff-panel" *ngIf="logDetail.oldValuesJson">
                <h4>Previous State (Before)</h4>
                <pre class="json-box">{{ formatJson(logDetail.oldValuesJson) }}</pre>
              </div>
              <div class="diff-panel" *ngIf="logDetail.newValuesJson">
                <h4>Applied State (After)</h4>
                <pre class="json-box highlight">{{ formatJson(logDetail.newValuesJson) }}</pre>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-secondary" (click)="closeDiffModal()">Close</button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .audit-container { padding: 1.5rem; max-width: 1400px; margin: 0 auto; }
    .audit-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: var(--space-6); }
    .header-titles h1 { font-size: var(--font-size-2xl); font-weight: 700; color: var(--color-text-main); margin: 0 0 var(--space-1) 0; }
    .header-titles p { color: var(--color-text-muted); margin: 0; font-size: var(--font-size-sm); }
    .header-actions { display: flex; gap: var(--space-3); }

    .btn { padding: var(--space-2) var(--space-4); border-radius: var(--radius-md); font-weight: 600; font-size: var(--font-size-sm); cursor: pointer; border: none; transition: background var(--transition-fast); }
    .btn:disabled { opacity: 0.6; cursor: not-allowed; }
    .btn-primary { background: var(--color-primary); color: var(--color-text-inverse); }
    .btn-primary:hover:not(:disabled) { background: var(--color-primary-hover); }
    .btn-secondary { background: var(--color-bg-muted); color: var(--color-text-main); border: 1px solid var(--color-border); }
    .btn-secondary:hover:not(:disabled) { background: var(--color-border); }
    .btn-outline { background: transparent; border: 1px solid var(--color-border); color: var(--color-text-muted); padding: 0.4rem 0.75rem; }
    .btn-outline:hover { background: var(--color-bg-app); }
    .btn-sm { padding: 0.25rem 0.5rem; font-size: var(--font-size-xs); border-radius: var(--radius-sm); }
    .btn-link { background: none; border: none; color: var(--color-primary); cursor: pointer; text-decoration: underline; }
    .btn-page { padding: 0.35rem 0.75rem; border: 1px solid var(--color-border); background: var(--color-bg-surface); border-radius: var(--radius-sm); cursor: pointer; }
    .btn-page:disabled { opacity: 0.5; cursor: not-allowed; }

    .filter-card { background: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-lg); padding: var(--space-4) var(--space-5); margin-bottom: var(--space-6); }
    .filter-grid { display: grid; grid-template-columns: 2fr 1fr 1fr 1fr 1fr auto; gap: var(--space-4); align-items: flex-end; }
    .form-group { display: flex; flex-direction: column; gap: var(--space-1); }
    .form-group label { font-size: var(--font-size-xs); font-weight: 600; color: var(--color-text-muted); text-transform: uppercase; }
    .form-control { padding: 0.45rem 0.65rem; border: 1px solid var(--color-border); border-radius: var(--radius-md); font-size: var(--font-size-sm); background: var(--color-bg-surface); }
    .form-control:focus { outline: none; border-color: var(--color-border-focus); box-shadow: 0 0 0 2px rgba(59,130,246,0.15); }

    .table-card { background: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-lg); overflow: hidden; }
    .table-responsive { overflow-x: auto; }
    .data-table { width: 100%; border-collapse: collapse; text-align: left; font-size: 0.875rem; }
    .data-table th { background: #f8fafc; padding: 0.75rem 1rem; font-weight: 600; color: #475569; border-bottom: 1px solid #e2e8f0; }
    .data-table td { padding: 0.75rem 1rem; border-bottom: 1px solid #f1f5f9; color: #334155; }
    .timestamp-cell { white-space: nowrap; font-size: 0.8rem; color: #64748b; }
    .mono-cell { font-family: monospace; font-size: 0.8rem; }
    .loading-cell, .empty-cell { text-align: center; padding: 2.5rem; color: #64748b; }

    .badge { padding: 0.2rem 0.55rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; display: inline-block; }
    .badge-create { background: #dcfce7; color: #15803d; }
    .badge-update { background: #dbeafe; color: #1d4ed8; }
    .badge-delete { background: #fee2e2; color: #b91c1c; }
    .badge-security { background: #fef3c7; color: #b45309; }
    .badge-default { background: #f1f5f9; color: #475569; }

    .user-badge { font-weight: 600; color: #1e293b; }
    .entity-badge { background: #f1f5f9; padding: 0.15rem 0.4rem; border-radius: 4px; font-size: 0.8rem; font-family: monospace; }

    .pagination-bar { display: flex; justify-content: space-between; align-items: center; padding: 0.75rem 1.25rem; background: #f8fafc; border-top: 1px solid #e2e8f0; font-size: 0.875rem; color: #64748b; }
    .page-controls { display: flex; gap: 0.5rem; align-items: center; }
    .current-page { font-weight: 600; color: #1e293b; }

    .modal-overlay { position: fixed; inset: 0; background: rgba(0,0,0,0.45); display: flex; justify-content: center; align-items: center; z-index: 9999; }
    .modal-content { background: #fff; border-radius: 10px; width: 90%; max-width: 850px; max-height: 85vh; display: flex; flex-direction: column; overflow: hidden; box-shadow: 0 20px 25px -5px rgba(0,0,0,0.1); }
    .modal-header { padding: 1rem 1.5rem; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; }
    .modal-header h3 { margin: 0; font-size: 1.15rem; color: #1e293b; }
    .btn-close { background: none; border: none; font-size: 1.5rem; cursor: pointer; color: #64748b; }
    .modal-body { padding: 1.25rem 1.5rem; overflow-y: auto; }
    .modal-footer { padding: 0.75rem 1.5rem; border-top: 1px solid #e2e8f0; display: flex; justify-content: flex-end; background: #f8fafc; }

    .meta-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0.75rem; margin-bottom: 1.25rem; font-size: 0.875rem; background: #f8fafc; padding: 0.75rem 1rem; border-radius: 6px; }
    .full-width { grid-column: span 2; }
    .text-xs { font-size: 0.75rem; }

    .diff-container { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .diff-panel h4 { margin: 0 0 0.5rem 0; font-size: 0.85rem; color: #475569; }
    .json-box { background: #0f172a; color: #e2e8f0; padding: 0.75rem; border-radius: 6px; font-size: 0.78rem; overflow-x: auto; max-height: 320px; font-family: monospace; white-space: pre-wrap; }
    .json-box.highlight { border-left: 3px solid #22c55e; }

    .alert { padding: 0.85rem 1.1rem; border-radius: 8px; margin-bottom: 1.25rem; font-size: 0.875rem; font-weight: 500; }
    .alert-danger { background: #fef2f2; color: #b91c1c; border: 1px solid #fecaca; }

    @media (max-width: 1024px) {
      .filter-grid { grid-template-columns: 1fr 1fr; }
      .audit-header { flex-direction: column; gap: 1rem; }
      .diff-container { grid-template-columns: 1fr; }
    }
  `]
})
export class AuditLogsDashboardComponent implements OnInit {
  private readonly auditService = inject(AuditService);
  protected readonly Math = Math;

  isLoading = signal<boolean>(false);
  isExporting = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  logsResult = signal<PagedAuditLogResult | null>(null);
  selectedLog = signal<AuditLogDto | null>(null);

  filter: AuditLogFilterDto = {
    pageNumber: 1,
    pageSize: 25,
    searchTerm: '',
    action: null,
    entityType: null,
    fromDate: null,
    toDate: null
  };

  ngOnInit(): void {
    this.loadAuditLogs(1);
  }

  loadAuditLogs(page: number): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.filter.pageNumber = page;

    this.auditService.getAuditLogs(this.filter).subscribe({
      next: (res) => {
        this.logsResult.set(res);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.detail || 'Failed to load audit logs. Please ensure you are signed in with audit permissions.');
        this.isLoading.set(false);
      }
    });
  }

  resetFilters(): void {
    this.filter = {
      pageNumber: 1,
      pageSize: 25,
      searchTerm: '',
      action: null,
      entityType: null,
      fromDate: null,
      toDate: null
    };
    this.loadAuditLogs(1);
  }

  exportCsv(): void {
    this.isExporting.set(true);
    this.errorMessage.set(null);
    this.auditService.exportAuditLogs(this.filter).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `audit_logs_${new Date().toISOString().slice(0, 10)}.csv`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
        this.isExporting.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.detail || 'Failed to export audit logs to CSV.');
        this.isExporting.set(false);
      }
    });
  }

  openDiffModal(log: AuditLogDto): void {
    this.selectedLog.set(log);
  }

  closeDiffModal(): void {
    this.selectedLog.set(null);
  }

  formatJson(rawJson: string | null | undefined): string {
    if (!rawJson) return 'No data';
    try {
      const parsed = JSON.parse(rawJson);
      return JSON.stringify(parsed, null, 2);
    } catch {
      return rawJson;
    }
  }

  getActionBadgeClass(action: string): string {
    const act = (action || '').toLowerCase();
    if (act.includes('create') || act.includes('insert') || act.includes('add')) return 'badge-create';
    if (act.includes('update') || act.includes('modify') || act.includes('change')) return 'badge-update';
    if (act.includes('delete') || act.includes('remove')) return 'badge-delete';
    if (act.includes('login') || act.includes('auth') || act.includes('policy')) return 'badge-security';
    return 'badge-default';
  }
}
