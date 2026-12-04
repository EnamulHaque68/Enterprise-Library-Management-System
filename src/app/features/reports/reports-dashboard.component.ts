import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReportService } from '../../core/services/report.service';
import { ReportDefinitionDto, ReportFilterRequest, ReportResultDto } from '../../core/models/report.models';

@Component({
  selector: 'app-reports-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="reports-container">
      <!-- Header Banner -->
      <div class="reports-header">
        <div class="header-titles">
          <h1>Operational & Management Reports</h1>
          <p>Generate, filter, and export standardized library reports with database-level pagination and OWASP CSV formula injection defense.</p>
        </div>
        <div class="header-actions">
          <button
            class="btn btn-secondary"
            [disabled]="isLoading() || isExporting()"
            (click)="exportCurrentReport()"
            title="Download RFC 4180 CSV export with formula injection defense">
            <span *ngIf="isExporting()">⏳ Exporting...</span>
            <span *ngIf="!isExporting()">📥 Export to CSV</span>
          </button>
          <button
            class="btn btn-primary"
            [disabled]="isLoading()"
            (click)="generateReport(1)">
            <span *ngIf="isLoading()">⏳ Generating...</span>
            <span *ngIf="!isLoading()">⚡ Run Report</span>
          </button>
        </div>
      </div>

      <!-- Report Selector and Filters Bar -->
      <div class="filter-card">
        <div class="filter-row primary-row">
          <div class="form-group flex-2">
            <label for="reportSelect">Select Report</label>
            <select
              id="reportSelect"
              [(ngModel)]="selectedReportKey"
              (change)="onReportChange()">
              <optgroup *ngFor="let cat of reportCategories()" [label]="cat">
                <option *ngFor="let r of getReportsByCategory(cat)" [value]="r.reportKey">
                  {{ r.title }}
                </option>
              </optgroup>
            </select>
          </div>

          <div class="form-group">
            <label for="startDate">Start Date</label>
            <input id="startDate" type="date" [(ngModel)]="startDate" />
          </div>

          <div class="form-group">
            <label for="endDate">End Date</label>
            <input id="endDate" type="date" [(ngModel)]="endDate" />
          </div>

          <div class="form-group">
            <label for="pageSize">Page Size</label>
            <select id="pageSize" [(ngModel)]="pageSize" (change)="generateReport(1)">
              <option [ngValue]="10">10 rows</option>
              <option [ngValue]="25">25 rows</option>
              <option [ngValue]="50">50 rows</option>
              <option [ngValue]="100">100 rows</option>
            </select>
          </div>
        </div>

        <div class="filter-row secondary-row">
          <div class="form-group">
            <label for="searchTerm">Keyword Filter</label>
            <input
              id="searchTerm"
              type="text"
              placeholder="Search title, member, barcode, reason..."
              [(ngModel)]="searchTerm"
              (keyup.enter)="generateReport(1)" />
          </div>

          <div class="form-group">
            <label for="status">Status Filter</label>
            <input
              id="status"
              type="text"
              placeholder="e.g. Active, Overdue, Returned..."
              [(ngModel)]="status"
              (keyup.enter)="generateReport(1)" />
          </div>

          <div class="form-group">
            <label for="branchId">Branch ID (Optional)</label>
            <input
              id="branchId"
              type="text"
              placeholder="Filter by Branch GUID..."
              [(ngModel)]="branchId"
              (keyup.enter)="generateReport(1)" />
          </div>

          <div class="form-actions">
            <button class="btn btn-outline" (click)="resetFilters()">Reset Filters</button>
          </div>
        </div>

        <!-- Report Description Box -->
        <div class="report-meta-box" *ngIf="currentReportDefinition()">
          <span class="report-category-badge">{{ currentReportDefinition()?.category }}</span>
          <span class="report-desc-text">{{ currentReportDefinition()?.description }}</span>
        </div>
      </div>

      <!-- Error / Alert Banner -->
      <div class="alert alert-error" *ngIf="errorMessage()">
        <span>⚠️ {{ errorMessage() }}</span>
        <button class="btn-close" (click)="errorMessage.set(null)">×</button>
      </div>

      <div class="alert alert-success" *ngIf="successMessage()">
        <span>✓ {{ successMessage() }}</span>
        <button class="btn-close" (click)="successMessage.set(null)">×</button>
      </div>

      <!-- Summary Metrics Row -->
      <div class="metrics-grid" *ngIf="reportData() && hasMetrics()">
        <div class="metric-card" *ngFor="let metric of metricEntries()">
          <div class="metric-label">{{ metric.key }}</div>
          <div class="metric-value">{{ metric.value }}</div>
        </div>
      </div>

      <!-- Report Table Section -->
      <div class="table-card">
        <div class="table-card-header">
          <div class="table-title">
            <h3>{{ reportData()?.title || 'Report Output' }}</h3>
            <span class="table-subtitle" *ngIf="reportData()">
              Showing {{ reportData()?.rows?.length || 0 }} of {{ reportData()?.totalRecords || 0 }} records
              <span *ngIf="reportData()?.dateRangeDescription"> • {{ reportData()?.dateRangeDescription }}</span>
            </span>
          </div>
          <div class="pagination-info" *ngIf="reportData()">
            Page {{ reportData()?.pageNumber }} of {{ reportData()?.totalPages || 1 }}
          </div>
        </div>

        <!-- Loading Skeleton / Spinner -->
        <div class="loading-state" *ngIf="isLoading()">
          <div class="spinner"></div>
          <p>Compiling report query across database entities...</p>
        </div>

        <!-- Table View -->
        <div class="table-responsive" *ngIf="!isLoading() && reportData() && reportData()!.rows.length > 0">
          <table class="data-table">
            <thead>
              <tr>
                <th *ngFor="let col of reportData()!.headers">{{ col }}</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let row of reportData()!.rows">
                <td *ngFor="let col of reportData()!.headers">
                  <span [class.badge-status]="isStatusColumn(col)" [ngClass]="getStatusClass(row[col])">
                    {{ row[col] || '-' }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Empty State -->
        <div class="empty-state" *ngIf="!isLoading() && (!reportData() || reportData()!.rows.length === 0)">
          <div class="empty-icon">📊</div>
          <h4>No data found for this report and filter criteria</h4>
          <p>Adjust your date range, search query, or status filters and click <strong>Run Report</strong>.</p>
        </div>

        <!-- Pagination Bar -->
        <div class="pagination-bar" *ngIf="reportData() && reportData()!.totalPages > 1">
          <button
            class="btn btn-outline btn-sm"
            [disabled]="!reportData()?.hasPreviousPage || isLoading()"
            (click)="generateReport(reportData()!.pageNumber - 1)">
            ← Previous
          </button>

          <span class="pagination-status">
            Page {{ reportData()?.pageNumber }} of {{ reportData()?.totalPages }}
          </span>

          <button
            class="btn btn-outline btn-sm"
            [disabled]="!reportData()?.hasNextPage || isLoading()"
            (click)="generateReport(reportData()!.pageNumber + 1)">
            Next →
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .reports-container {
      padding: 1.5rem;
      max-width: 1400px;
      margin: 0 auto;
    }

    .reports-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
      flex-wrap: wrap;
      gap: 1rem;
    }

    .header-titles h1 {
      font-size: 1.75rem;
      font-weight: 700;
      color: #1e293b;
      margin: 0 0 0.25rem 0;
    }

    .header-titles p {
      color: #64748b;
      font-size: 0.925rem;
      margin: 0;
    }

    .header-actions {
      display: flex;
      gap: 0.75rem;
    }

    .btn {
      padding: 0.6rem 1.25rem;
      border-radius: 0.375rem;
      font-weight: 600;
      font-size: 0.875rem;
      border: 1px solid transparent;
      cursor: pointer;
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      transition: background-color 0.2s, border-color 0.2s;
    }

    .btn:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }

    .btn-primary {
      background-color: #2563eb;
      color: #ffffff;
    }
    .btn-primary:hover:not(:disabled) {
      background-color: #1d4ed8;
    }

    .btn-secondary {
      background-color: #0f766e;
      color: #ffffff;
    }
    .btn-secondary:hover:not(:disabled) {
      background-color: #0d9488;
    }

    .btn-outline {
      background-color: #ffffff;
      border-color: #cbd5e1;
      color: #334155;
    }
    .btn-outline:hover:not(:disabled) {
      background-color: #f1f5f9;
    }

    .btn-sm {
      padding: 0.4rem 0.85rem;
      font-size: 0.8rem;
    }

    .filter-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 0.5rem;
      padding: 1.25rem;
      margin-bottom: 1.5rem;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }

    .filter-row {
      display: flex;
      gap: 1rem;
      flex-wrap: wrap;
      align-items: flex-end;
    }

    .secondary-row {
      margin-top: 1rem;
    }

    .form-group {
      display: flex;
      flex-direction: column;
      flex: 1;
      min-width: 160px;
    }

    .form-group.flex-2 {
      flex: 2;
      min-width: 240px;
    }

    .form-group label {
      font-size: 0.8rem;
      font-weight: 600;
      color: #475569;
      margin-bottom: 0.35rem;
    }

    .form-group input,
    .form-group select {
      padding: 0.5rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 0.375rem;
      font-size: 0.875rem;
      color: #1e293b;
      outline: none;
      background: #f8fafc;
      transition: border-color 0.15s;
    }

    .form-group input:focus,
    .form-group select:focus {
      border-color: #2563eb;
      background: #ffffff;
    }

    .form-actions {
      display: flex;
      align-items: flex-end;
      margin-bottom: 2px;
    }

    .report-meta-box {
      margin-top: 1rem;
      padding-top: 0.75rem;
      border-top: 1px dashed #e2e8f0;
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .report-category-badge {
      background: #e0e7ff;
      color: #3730a3;
      font-size: 0.75rem;
      font-weight: 700;
      padding: 0.25rem 0.6rem;
      border-radius: 9999px;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }

    .report-desc-text {
      color: #64748b;
      font-size: 0.85rem;
    }

    .alert {
      padding: 0.75rem 1rem;
      border-radius: 0.375rem;
      margin-bottom: 1.25rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 0.875rem;
    }

    .alert-error {
      background: #fee2e2;
      border: 1px solid #fca5a5;
      color: #991b1b;
    }

    .alert-success {
      background: #dcfce7;
      border: 1px solid #86efac;
      color: #166534;
    }

    .btn-close {
      background: none;
      border: none;
      font-size: 1.25rem;
      cursor: pointer;
      color: inherit;
    }

    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }

    .metric-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 0.5rem;
      padding: 1rem;
      box-shadow: 0 1px 2px rgba(0,0,0,0.05);
    }

    .metric-label {
      font-size: 0.75rem;
      font-weight: 600;
      color: #64748b;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      margin-bottom: 0.35rem;
    }

    .metric-value {
      font-size: 1.5rem;
      font-weight: 700;
      color: #0f172a;
    }

    .table-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 0.5rem;
      overflow: hidden;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }

    .table-card-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #e2e8f0;
      display: flex;
      justify-content: space-between;
      align-items: center;
      background: #f8fafc;
    }

    .table-title h3 {
      font-size: 1.1rem;
      font-weight: 700;
      color: #1e293b;
      margin: 0;
    }

    .table-subtitle {
      font-size: 0.8rem;
      color: #64748b;
    }

    .pagination-info {
      font-size: 0.8rem;
      font-weight: 600;
      color: #64748b;
    }

    .loading-state {
      padding: 3rem;
      text-align: center;
      color: #64748b;
    }

    .spinner {
      width: 36px;
      height: 36px;
      border: 3px solid #cbd5e1;
      border-top-color: #2563eb;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
      margin: 0 auto 1rem auto;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    .table-responsive {
      overflow-x: auto;
      max-height: 600px;
    }

    .data-table {
      width: 100%;
      border-collapse: collapse;
      text-align: left;
      font-size: 0.85rem;
    }

    .data-table th {
      background: #f1f5f9;
      color: #475569;
      font-weight: 600;
      padding: 0.75rem 1rem;
      border-bottom: 1px solid #cbd5e1;
      white-space: nowrap;
      position: sticky;
      top: 0;
      z-index: 10;
    }

    .data-table td {
      padding: 0.65rem 1rem;
      border-bottom: 1px solid #e2e8f0;
      color: #334155;
      white-space: nowrap;
    }

    .data-table tr:hover td {
      background: #f8fafc;
    }

    .badge-status {
      display: inline-block;
      padding: 0.2rem 0.5rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
    }

    .status-green { background: #dcfce7; color: #166534; }
    .status-red { background: #fee2e2; color: #991b1b; }
    .status-yellow { background: #fef9c3; color: #854d0e; }
    .status-blue { background: #dbeafe; color: #1e40af; }
    .status-gray { background: #f1f5f9; color: #475569; }

    .empty-state {
      padding: 3.5rem 1.5rem;
      text-align: center;
      color: #64748b;
    }

    .empty-icon {
      font-size: 2.5rem;
      margin-bottom: 0.75rem;
    }

    .empty-state h4 {
      font-size: 1.1rem;
      color: #1e293b;
      margin: 0 0 0.5rem 0;
    }

    .pagination-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1.25rem;
      border-top: 1px solid #e2e8f0;
      background: #f8fafc;
    }

    .pagination-status {
      font-size: 0.85rem;
      color: #475569;
      font-weight: 500;
    }
  `]
})
export class ReportsDashboardComponent implements OnInit {
  private readonly reportService = inject(ReportService);

  readonly catalogue = signal<ReportDefinitionDto[]>([]);
  readonly reportCategories = signal<string[]>([]);
  readonly reportData = signal<ReportResultDto | null>(null);
  readonly currentReportDefinition = signal<ReportDefinitionDto | null>(null);

  readonly isLoading = signal<boolean>(false);
  readonly isExporting = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  selectedReportKey = 'daily-circulation';
  startDate = new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
  endDate = new Date().toISOString().slice(0, 10);
  branchId = '';
  status = '';
  searchTerm = '';
  pageSize = 25;

  ngOnInit(): void {
    this.loadCatalogue();
  }

  loadCatalogue(): void {
    this.isLoading.set(true);
    this.reportService.getReportCatalogue().subscribe({
      next: (catalogue) => {
        this.catalogue.set(catalogue);
        const categories = Array.from(new Set(catalogue.map(r => r.category)));
        this.reportCategories.set(categories);

        if (catalogue.length > 0) {
          const defaultReport = catalogue.find(r => r.reportKey === this.selectedReportKey) || catalogue[0];
          this.selectedReportKey = defaultReport.reportKey;
          this.currentReportDefinition.set(defaultReport);
          this.generateReport(1);
        } else {
          this.isLoading.set(false);
        }
      },
      error: (err) => {
        this.errorMessage.set('Failed to load reports catalogue: ' + (err.error?.message || err.message));
        this.isLoading.set(false);
      }
    });
  }

  getReportsByCategory(category: string): ReportDefinitionDto[] {
    return this.catalogue().filter(r => r.category === category);
  }

  onReportChange(): void {
    const def = this.catalogue().find(r => r.reportKey === this.selectedReportKey) || null;
    this.currentReportDefinition.set(def);
    this.generateReport(1);
  }

  resetFilters(): void {
    this.startDate = new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
    this.endDate = new Date().toISOString().slice(0, 10);
    this.branchId = '';
    this.status = '';
    this.searchTerm = '';
    this.generateReport(1);
  }

  generateReport(pageNumber: number): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const request = this.buildFilterRequest(pageNumber);

    this.reportService.generateReport(request).subscribe({
      next: (result) => {
        this.reportData.set(result);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set('Error generating report: ' + (err.error?.message || err.message));
        this.isLoading.set(false);
      }
    });
  }

  exportCurrentReport(): void {
    this.isExporting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const request = this.buildFilterRequest(1);
    request.pageSize = 10000; // Export complete dataset

    this.reportService.exportReportToCsv(request).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        const filename = `${this.selectedReportKey}_${new Date().toISOString().slice(0, 10)}.csv`;
        a.download = filename;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);

        this.isExporting.set(false);
        this.successMessage.set(`Successfully exported ${filename} with OWASP CSV formula injection protection.`);
      },
      error: (err) => {
        this.errorMessage.set('Failed to export CSV: ' + (err.error?.message || err.message));
        this.isExporting.set(false);
      }
    });
  }

  private buildFilterRequest(pageNumber: number): ReportFilterRequest {
    return {
      reportKey: this.selectedReportKey,
      startDate: this.startDate ? new Date(this.startDate).toISOString() : undefined,
      endDate: this.endDate ? new Date(this.endDate + 'T23:59:59.999Z').toISOString() : undefined,
      branchId: this.branchId.trim() || undefined,
      status: this.status.trim() || undefined,
      searchTerm: this.searchTerm.trim() || undefined,
      pageNumber: pageNumber,
      pageSize: this.pageSize
    };
  }

  hasMetrics(): boolean {
    const data = this.reportData();
    return !!data?.summaryMetrics && Object.keys(data.summaryMetrics).length > 0;
  }

  metricEntries(): { key: string; value: string }[] {
    const data = this.reportData();
    if (!data?.summaryMetrics) return [];
    return Object.entries(data.summaryMetrics).map(([key, value]) => ({ key, value }));
  }

  isStatusColumn(col: string): boolean {
    const lower = col.toLowerCase();
    return lower.includes('status') || lower.includes('state');
  }

  getStatusClass(val: string): string {
    if (!val) return 'status-gray';
    const lower = val.toLowerCase();
    if (lower.includes('active') || lower.includes('returned') || lower.includes('paid') || lower.includes('available') || lower.includes('completed')) {
      return 'status-green';
    }
    if (lower.includes('overdue') || lower.includes('damaged') || lower.includes('lost') || lower.includes('cancelled') || lower.includes('unpaid')) {
      return 'status-red';
    }
    if (lower.includes('pending') || lower.includes('partial') || lower.includes('allocated') || lower.includes('queued')) {
      return 'status-yellow';
    }
    if (lower.includes('onloan') || lower.includes('ready') || lower.includes('issued')) {
      return 'status-blue';
    }
    return 'status-gray';
  }
}
