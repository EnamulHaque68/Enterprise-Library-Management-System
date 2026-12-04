import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ImportExportService } from '../../core/services/import-export.service';
import {
  ImportPreviewDto,
  ImportJobDto,
  ExportJobDto,
  CreateExportRequest
} from '../../core/models/import-export.models';

@Component({
  selector: 'app-import-export-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <h1>Data Import & Export Center</h1>
        <p>Batch import library catalog and patron records, generate secure CSV exports with formula injection defense, and monitor background data jobs.</p>

        <!-- Nav Tabs -->
        <div class="tabs">
          <button
            class="tab-btn"
            [class.active]="activeTab() === 'import'"
            (click)="activeTab.set('import')">
            📥 Bulk Data Import
          </button>
          <button
            class="tab-btn"
            [class.active]="activeTab() === 'export'"
            (click)="activeTab.set('export')">
            📤 Data Export Center
          </button>
        </div>
      </div>

      <!-- TAB 1: BULK IMPORT -->
      <div class="tab-content" *ngIf="activeTab() === 'import'">
        <!-- Upload Card -->
        <div class="card upload-card">
          <h2>1. Select Import Scope & Upload File</h2>
          <div class="form-row">
            <div class="form-group">
              <label>Target Entity</label>
              <select [(ngModel)]="importEntityType">
                <option value="Books">Books (Catalog)</option>
                <option value="Members">Members (Patrons)</option>
                <option value="Copies">Physical Copies (Barcodes)</option>
              </select>
            </div>
            <div class="form-group">
              <label>Conflict Resolution Policy</label>
              <select [(ngModel)]="conflictPolicy">
                <option value="SkipDuplicates">Skip Duplicates (Recommended)</option>
                <option value="UpdateExisting">Update Existing Records</option>
                <option value="RejectOnDuplicate">Reject Batch if Any Duplicate</option>
              </select>
            </div>
          </div>

          <!-- File Upload Zone -->
          <div class="drop-zone" [class.has-file]="selectedFile">
            <input type="file" #fileInput (change)="onFileSelected($event)" accept=".csv" />
            <div class="drop-text" *ngIf="!selectedFile">
              <span class="upload-icon">📁</span>
              <p>Drag and drop a <strong>.CSV</strong> file here, or click to browse</p>
              <small>File must be RFC 4180 compliant and under 10 MB</small>
            </div>
            <div class="drop-text" *ngIf="selectedFile">
              <span class="upload-icon">📄</span>
              <p>Selected File: <strong>{{ selectedFile.name }}</strong> ({{ formatBytes(selectedFile.size) }})</p>
              <button class="btn btn-sm btn-outline" (click)="clearFile($event, fileInput)">Remove File</button>
            </div>
          </div>

          <div class="card-actions">
            <button
              class="btn btn-primary"
              [disabled]="!selectedFile || isValidating()"
              (click)="uploadAndValidate()">
              {{ isValidating() ? 'Validating...' : 'Upload & Validate Rows' }}
            </button>
          </div>
        </div>

        <!-- Validation Preview Section -->
        <div class="card preview-card" *ngIf="preview()">
          <div class="preview-header">
            <h2>2. Import Validation Preview</h2>
            <div class="summary-pills">
              <span class="pill pill-total">Total Rows: {{ preview()?.totalRows }}</span>
              <span class="pill pill-valid">Valid: {{ preview()?.validRows }}</span>
              <span class="pill pill-invalid" *ngIf="(preview()?.invalidRows ?? 0) > 0">
                Invalid: {{ preview()?.invalidRows }}
              </span>
            </div>
          </div>

          <!-- Action buttons for validation -->
          <div class="preview-actions">
            <button
              class="btn btn-success"
              [disabled]="isConfirming() || (preview()?.validRows ?? 0) === 0"
              (click)="confirmImport()">
              {{ isConfirming() ? 'Processing Import...' : 'Confirm & Process Import' }}
            </button>
            <button class="btn btn-outline-danger" (click)="cancelImport()">Cancel Import</button>
          </div>

          <!-- Row Errors Grid -->
          <div class="error-section" *ngIf="(preview()?.errors?.length ?? 0) > 0">
            <h3>Row-Level Validation Issues ({{ preview()?.errors?.length }})</h3>
            <div class="table-responsive">
              <table class="data-table error-table">
                <thead>
                  <tr>
                    <th>Row #</th>
                    <th>Field</th>
                    <th>Value</th>
                    <th>Severity</th>
                    <th>Error Message</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let err of preview()?.errors">
                    <td><code>Row {{ err.rowNumber }}</code></td>
                    <td><strong>{{ err.fieldName }}</strong></td>
                    <td><span class="raw-val">{{ err.rawValue || '(empty)' }}</span></td>
                    <td>
                      <span class="badge" [class.badge-danger]="err.severity === 'Error'" [class.badge-warning]="err.severity === 'Warning'">
                        {{ err.severity }}
                      </span>
                    </td>
                    <td>{{ err.errorMessage }}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <!-- Import History Table -->
        <div class="card history-card">
          <h2>Recent Import Jobs</h2>
          <div class="table-responsive">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Job ID / File</th>
                  <th>Entity</th>
                  <th>Status</th>
                  <th>Conflict Policy</th>
                  <th>Total Rows</th>
                  <th>Success</th>
                  <th>Failed</th>
                  <th>Created At</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let job of importJobs()">
                  <td>
                    <strong>{{ job.originalFileName }}</strong>
                    <br /><small class="text-muted">{{ job.id | slice:0:8 }}</small>
                  </td>
                  <td>{{ job.entityType }}</td>
                  <td>
                    <span class="badge" [ngClass]="getJobStatusClass(job.status)">{{ job.status }}</span>
                  </td>
                  <td>{{ job.conflictPolicy }}</td>
                  <td>{{ job.totalRows }}</td>
                  <td class="text-success">{{ job.successfulRows }}</td>
                  <td class="text-danger">{{ job.failedRows }}</td>
                  <td>{{ job.createdAtUtc | date:'yyyy-MM-dd HH:mm' }}</td>
                </tr>
                <tr *ngIf="importJobs().length === 0">
                  <td colspan="8" class="text-center text-muted">No bulk import jobs found.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- TAB 2: DATA EXPORT -->
      <div class="tab-content" *ngIf="activeTab() === 'export'">
        <!-- Generate Export Card -->
        <div class="card export-card">
          <h2>Generate Data Export</h2>
          <p>Export library records into sanitized CSV format. Formula injection characters are escaped automatically.</p>
          <div class="form-row">
            <div class="form-group">
              <label>Select Dataset to Export</label>
              <select [(ngModel)]="exportEntityType">
                <option value="Books">Books Catalog</option>
                <option value="Members">Library Members</option>
                <option value="Copies">Physical Copies & Barcodes</option>
                <option value="Events">Library Events</option>
              </select>
            </div>
            <div class="form-group">
              <label>Export Format</label>
              <select [(ngModel)]="exportFormat">
                <option value="CSV">Comma Separated Values (.CSV)</option>
              </select>
            </div>
          </div>
          <div class="card-actions">
            <button class="btn btn-primary" [disabled]="isExporting()" (click)="triggerExport()">
              {{ isExporting() ? 'Generating Export...' : '+ Generate Export' }}
            </button>
          </div>
        </div>

        <!-- Export Jobs History -->
        <div class="card history-card">
          <h2>Export Downloads History</h2>
          <div class="table-responsive">
            <table class="data-table">
              <thead>
                <tr>
                  <th>File Name</th>
                  <th>Dataset</th>
                  <th>Records</th>
                  <th>File Size</th>
                  <th>Status</th>
                  <th>Expires</th>
                  <th>Download</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let exp of exportJobs()">
                  <td><strong>{{ exp.fileName }}</strong></td>
                  <td>{{ exp.entityType }}</td>
                  <td>{{ exp.totalRecords }}</td>
                  <td>{{ formatBytes(exp.fileSizeBytes) }}</td>
                  <td>
                    <span class="badge" [ngClass]="getExportStatusClass(exp.status)">{{ exp.status }}</span>
                  </td>
                  <td>
                    <span *ngIf="!exp.isExpired">{{ exp.expiresAtUtc | date:'yyyy-MM-dd HH:mm' }}</span>
                    <span class="badge badge-danger" *ngIf="exp.isExpired">Expired</span>
                  </td>
                  <td>
                    <a
                      *ngIf="!exp.isExpired && exp.status === 'Completed'"
                      [href]="getDownloadUrl(exp.id)"
                      class="btn btn-sm btn-outline"
                      download>
                      ⬇️ Download
                    </a>
                  </td>
                </tr>
                <tr *ngIf="exportJobs().length === 0">
                  <td colspan="7" class="text-center text-muted">No exports generated yet.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 1.5rem;
    }
    .dashboard-header {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 12px;
      padding: 2rem;
      margin-bottom: 1.5rem;
    }
    .dashboard-header h1 {
      margin: 0 0 0.5rem 0;
      font-size: 1.75rem;
      color: #0f172a;
    }
    .dashboard-header p {
      color: #64748b;
      margin: 0 0 1.5rem 0;
    }
    .tabs {
      display: flex;
      gap: 1rem;
      border-bottom: 2px solid #e2e8f0;
      padding-bottom: 0.5rem;
    }
    .tab-btn {
      background: none;
      border: none;
      font-size: 1rem;
      font-weight: 600;
      color: #64748b;
      padding: 0.5rem 1rem;
      cursor: pointer;
      border-radius: 6px;
      transition: all 0.2s ease;
    }
    .tab-btn:hover {
      color: #2563eb;
      background: #f1f5f9;
    }
    .tab-btn.active {
      color: #2563eb;
      background: #eff6ff;
    }
    .card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1.5rem;
      margin-bottom: 1.5rem;
    }
    .card h2 {
      margin-top: 0;
      font-size: 1.25rem;
      color: #1e293b;
    }
    .form-row {
      display: flex;
      gap: 1.5rem;
      margin-bottom: 1.5rem;
    }
    .form-group {
      flex: 1;
    }
    .form-group label {
      display: block;
      font-size: 0.875rem;
      font-weight: 600;
      color: #475569;
      margin-bottom: 0.35rem;
    }
    .form-group select {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.875rem;
    }
    .drop-zone {
      position: relative;
      border: 2px dashed #94a3b8;
      border-radius: 8px;
      padding: 2.5rem 1rem;
      text-align: center;
      background: #f8fafc;
      transition: all 0.2s ease;
      cursor: pointer;
    }
    .drop-zone:hover {
      border-color: #3b82f6;
      background: #f0fdf4;
    }
    .drop-zone input[type="file"] {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      opacity: 0;
      cursor: pointer;
    }
    .upload-icon {
      font-size: 2.5rem;
      display: block;
      margin-bottom: 0.5rem;
    }
    .drop-text p {
      margin: 0 0 0.25rem 0;
      color: #334155;
    }
    .drop-text small {
      color: #64748b;
    }
    .card-actions {
      display: flex;
      justify-content: flex-end;
      margin-top: 1.5rem;
    }
    .preview-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }
    .summary-pills {
      display: flex;
      gap: 0.5rem;
    }
    .pill {
      padding: 0.25rem 0.75rem;
      border-radius: 20px;
      font-size: 0.875rem;
      font-weight: 600;
    }
    .pill-total { background: #f1f5f9; color: #334155; }
    .pill-valid { background: #dcfce7; color: #15803d; }
    .pill-invalid { background: #fee2e2; color: #b91c1c; }
    .preview-actions {
      display: flex;
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .table-responsive {
      overflow-x: auto;
    }
    .data-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
    }
    .data-table th, .data-table td {
      padding: 0.75rem;
      text-align: left;
      border-bottom: 1px solid #e2e8f0;
    }
    .data-table th {
      background: #f8fafc;
      font-weight: 600;
      color: #475569;
    }
    .raw-val {
      font-family: monospace;
      color: #b91c1c;
      background: #fef2f2;
      padding: 0.1rem 0.3rem;
      border-radius: 4px;
    }
    .badge {
      display: inline-block;
      padding: 0.2rem 0.5rem;
      border-radius: 12px;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .badge-success { background: #dcfce7; color: #166534; }
    .badge-warning { background: #fef3c7; color: #92400e; }
    .badge-danger { background: #fee2e2; color: #991b1b; }
    .badge-info { background: #e0f2fe; color: #0369a1; }
    .btn {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 500;
      cursor: pointer;
      border: 1px solid transparent;
    }
    .btn-primary { background: #2563eb; color: #ffffff; }
    .btn-success { background: #16a34a; color: #ffffff; }
    .btn-outline { background: transparent; border-color: #cbd5e1; color: #2563eb; }
    .btn-outline-danger { background: transparent; border-color: #ef4444; color: #ef4444; }
    .btn-sm { padding: 0.25rem 0.5rem; font-size: 0.75rem; }
    .text-muted { color: #94a3b8; }
    .text-success { color: #16a34a; }
    .text-danger { color: #dc2626; }
    .text-center { text-align: center; }
  `]
})
export class ImportExportDashboardComponent implements OnInit {
  private readonly service = inject(ImportExportService);

  activeTab = signal<'import' | 'export'>('import');

  // Import state
  importEntityType = 'Books';
  conflictPolicy = 'SkipDuplicates';
  selectedFile: File | null = null;
  isValidating = signal<boolean>(false);
  isConfirming = signal<boolean>(false);
  preview = signal<ImportPreviewDto | null>(null);
  importJobs = signal<ImportJobDto[]>([]);

  // Export state
  exportEntityType = 'Books';
  exportFormat = 'CSV';
  isExporting = signal<boolean>(false);
  exportJobs = signal<ExportJobDto[]>([]);

  ngOnInit(): void {
    this.loadImportJobs();
    this.loadExportJobs();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  clearFile(event: Event, input: HTMLInputElement): void {
    event.stopPropagation();
    this.selectedFile = null;
    input.value = '';
    this.preview.set(null);
  }

  uploadAndValidate(): void {
    if (!this.selectedFile) return;

    this.isValidating.set(true);
    this.service.uploadImportFile(this.importEntityType, this.conflictPolicy, this.selectedFile).subscribe({
      next: (res) => {
        this.preview.set(res);
        this.isValidating.set(false);
        this.loadImportJobs();
      },
      error: () => {
        this.isValidating.set(false);
      }
    });
  }

  confirmImport(): void {
    const p = this.preview();
    if (!p) return;

    this.isConfirming.set(true);
    this.service.confirmImport(p.importJobId).subscribe({
      next: () => {
        this.isConfirming.set(false);
        this.preview.set(null);
        this.selectedFile = null;
        this.loadImportJobs();
      },
      error: () => {
        this.isConfirming.set(false);
      }
    });
  }

  cancelImport(): void {
    const p = this.preview();
    if (!p) return;

    this.service.cancelImport(p.importJobId).subscribe({
      next: () => {
        this.preview.set(null);
        this.selectedFile = null;
        this.loadImportJobs();
      }
    });
  }

  loadImportJobs(): void {
    this.service.getImportJobs(1, 10).subscribe({
      next: (res) => this.importJobs.set(res.items)
    });
  }

  triggerExport(): void {
    this.isExporting.set(true);
    const req: CreateExportRequest = {
      entityType: this.exportEntityType,
      fileFormat: this.exportFormat
    };

    this.service.createExport(req).subscribe({
      next: () => {
        this.isExporting.set(false);
        this.loadExportJobs();
      },
      error: () => {
        this.isExporting.set(false);
      }
    });
  }

  loadExportJobs(): void {
    this.service.getExportJobs(1, 10).subscribe({
      next: (res) => this.exportJobs.set(res.items)
    });
  }

  getDownloadUrl(id: string): string {
    return this.service.getDownloadUrl(id);
  }

  formatBytes(bytes: number): string {
    if (bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  getJobStatusClass(status: string): string {
    switch (status) {
      case 'Completed': return 'badge-success';
      case 'CompletedWithErrors': return 'badge-warning';
      case 'Failed': return 'badge-danger';
      case 'Processing': return 'badge-info';
      default: return 'badge-secondary';
    }
  }

  getExportStatusClass(status: string): string {
    switch (status) {
      case 'Completed': return 'badge-success';
      case 'Expired': return 'badge-danger';
      case 'Processing': return 'badge-info';
      default: return 'badge-secondary';
    }
  }
}
