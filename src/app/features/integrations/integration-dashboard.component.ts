import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IntegrationService } from '../../core/services/integration.service';
import {
  IntegrationConfigurationDto,
  UpdateIntegrationConfigRequest,
  IntegrationExecutionLogDto,
  ExternalBookMetadataDto
} from '../../core/models/integration.models';

@Component({
  selector: 'app-integration-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <h1>External Integrations & Webhooks</h1>
        <p>Manage hardware scanner adapters, communication gateways (SMTP/SMS), payment processors, bibliographic metadata enrichment, and outbound event webhooks.</p>

        <div class="tabs">
          <button
            class="tab-btn"
            [class.active]="activeTab() === 'configs'"
            (click)="activeTab.set('configs')">
            🔌 Connected Providers
          </button>
          <button
            class="tab-btn"
            [class.active]="activeTab() === 'logs'"
            (click)="activeTab.set('logs'); loadLogs()">
            📋 Execution Audit Logs
          </button>
          <button
            class="tab-btn"
            [class.active]="activeTab() === 'lookup'"
            (click)="activeTab.set('lookup')">
            🔍 ISBN Metadata Lookup
          </button>
        </div>
      </div>

      <!-- TAB 1: INTEGRATION CONFIGURATIONS -->
      <div class="tab-content" *ngIf="activeTab() === 'configs'">
        <div class="cards-grid">
          <div class="integration-card" *ngFor="let config of configurations()">
            <div class="card-header">
              <div class="icon-title">
                <span class="provider-icon">{{ getProviderIcon(config.integrationType) }}</span>
                <div>
                  <h3>{{ config.name }}</h3>
                  <small class="text-muted">{{ config.providerName }}</small>
                </div>
              </div>
              <span class="badge" [ngClass]="getHealthBadgeClass(config.healthStatus)">
                {{ config.healthStatus }}
              </span>
            </div>

            <div class="card-body">
              <div class="info-row">
                <span class="label">Status:</span>
                <span class="val" [class.text-success]="config.isEnabled" [class.text-muted]="!config.isEnabled">
                  {{ config.isEnabled ? 'Active & Enabled' : 'Disabled' }}
                </span>
              </div>
              <div class="info-row" *ngIf="config.baseUrl">
                <span class="label">Endpoint:</span>
                <span class="val code-val">{{ config.baseUrl }}</span>
              </div>
              <div class="info-row" *ngIf="config.apiKeyMasked">
                <span class="label">API Key:</span>
                <span class="val code-val">{{ config.apiKeyMasked }}</span>
              </div>
              <div class="info-row" *ngIf="config.lastHealthCheckUtc">
                <span class="label">Last Ping:</span>
                <span class="val">{{ config.lastHealthCheckUtc | date:'yyyy-MM-dd HH:mm' }}</span>
              </div>
            </div>

            <div class="card-actions">
              <button class="btn btn-sm btn-secondary" (click)="testConnection(config)">
                ⚡ Test Ping
              </button>
              <button class="btn btn-sm btn-primary" (click)="openEditModal(config)">
                ⚙️ Configure
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- TAB 2: EXECUTION AUDIT LOGS -->
      <div class="tab-content" *ngIf="activeTab() === 'logs'">
        <div class="card">
          <h2>Outbound Execution & Health Audit Logs</h2>
          <div class="table-responsive">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Timestamp</th>
                  <th>Integration</th>
                  <th>Action</th>
                  <th>Status</th>
                  <th>Response Code</th>
                  <th>Latency</th>
                  <th>Summary</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let log of executionLogs()">
                  <td>{{ log.executedAtUtc | date:'yyyy-MM-dd HH:mm:ss' }}</td>
                  <td><strong>{{ log.integrationType }}</strong></td>
                  <td><code>{{ log.action }}</code></td>
                  <td>
                    <span class="badge" [class.badge-success]="log.isSuccess" [class.badge-danger]="!log.isSuccess">
                      {{ log.isSuccess ? 'Success' : 'Failed' }}
                    </span>
                  </td>
                  <td>{{ log.responseStatusCode ?? 'N/A' }}</td>
                  <td>{{ log.durationMs }} ms</td>
                  <td>{{ log.responseSummary || log.errorMessage || 'OK' }}</td>
                </tr>
                <tr *ngIf="executionLogs().length === 0">
                  <td colspan="7" class="text-center text-muted">No integration execution logs recorded.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- TAB 3: ISBN METADATA LOOKUP -->
      <div class="tab-content" *ngIf="activeTab() === 'lookup'">
        <div class="card">
          <h2>Test External Metadata Provider (OpenLibrary)</h2>
          <p>Query external library catalogs by ISBN to test metadata enrichment integration.</p>

          <div class="lookup-box">
            <input type="text" [(ngModel)]="lookupIsbn" placeholder="Enter ISBN (e.g. 9780140449174)" />
            <button class="btn btn-primary" (click)="performLookup()" [disabled]="isLookingUp()">
              {{ isLookingUp() ? 'Looking up...' : 'Enrich Catalog Data' }}
            </button>
          </div>

          <div class="metadata-result" *ngIf="metadataResult()">
            <h3>{{ metadataResult()?.title }}</h3>
            <p *ngIf="metadataResult()?.authors?.length"><strong>Authors:</strong> {{ metadataResult()?.authors?.join(', ') }}</p>
            <p *ngIf="metadataResult()?.publisher"><strong>Publisher:</strong> {{ metadataResult()?.publisher }} ({{ metadataResult()?.publishYear }})</p>
            <p *ngIf="metadataResult()?.pageCount"><strong>Pages:</strong> {{ metadataResult()?.pageCount }} | <strong>Language:</strong> {{ metadataResult()?.language }}</p>
            <p *ngIf="metadataResult()?.description"><strong>Description:</strong> {{ metadataResult()?.description }}</p>
          </div>
        </div>
      </div>

      <!-- EDIT CONFIG MODAL -->
      <div class="modal-overlay" *ngIf="editingConfig()">
        <div class="modal-dialog">
          <div class="modal-header">
            <h2>Configure {{ editingConfig()?.name }}</h2>
            <button class="close-btn" (click)="closeEditModal()">×</button>
          </div>
          <div class="modal-body">
            <div class="form-group checkbox-group">
              <label>
                <input type="checkbox" [(ngModel)]="formIsEnabled" />
                Enable this integration
              </label>
            </div>
            <div class="form-group">
              <label>Base URL / Gateway Endpoint</label>
              <input type="text" [(ngModel)]="formBaseUrl" placeholder="https://api.provider.com" />
            </div>
            <div class="form-group">
              <label>API Key / Client Token</label>
              <input type="password" [(ngModel)]="formApiKey" placeholder="Leave blank to keep existing key" />
              <small class="text-muted" *ngIf="editingConfig()?.apiKeyMasked">Current: {{ editingConfig()?.apiKeyMasked }}</small>
            </div>
            <div class="form-group">
              <label>Secret / Webhook Signing Key</label>
              <input type="password" [(ngModel)]="formSecret" placeholder="HMAC Secret Key" />
            </div>
            <div class="form-group">
              <label>Advanced JSON Configuration</label>
              <textarea [(ngModel)]="formConfigJson" rows="4" placeholder='{"timeoutMs": 5000, "retryCount": 3}'></textarea>
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-secondary" (click)="closeEditModal()">Cancel</button>
            <button class="btn btn-primary" (click)="saveConfiguration()">Save Changes</button>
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
    .cards-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
      gap: 1.5rem;
    }
    .integration-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1.5rem;
      display: flex;
      flex-direction: column;
      justify-content: space-between;
      transition: box-shadow 0.2s ease;
    }
    .integration-card:hover {
      box-shadow: 0 4px 6px rgba(0,0,0,0.05);
    }
    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
    }
    .icon-title {
      display: flex;
      gap: 0.75rem;
      align-items: center;
    }
    .provider-icon {
      font-size: 1.75rem;
    }
    .card-header h3 {
      margin: 0;
      font-size: 1.1rem;
      color: #1e293b;
    }
    .card-body {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      font-size: 0.875rem;
      margin-bottom: 1.5rem;
    }
    .info-row {
      display: flex;
      justify-content: space-between;
    }
    .label {
      color: #64748b;
      font-weight: 500;
    }
    .val {
      font-weight: 600;
      color: #334155;
    }
    .code-val {
      font-family: monospace;
      font-size: 0.8rem;
      background: #f8fafc;
      padding: 0.1rem 0.3rem;
      border-radius: 4px;
    }
    .card-actions {
      display: flex;
      justify-content: flex-end;
      gap: 0.5rem;
      border-top: 1px solid #f1f5f9;
      padding-top: 1rem;
    }
    .card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1.5rem;
      margin-bottom: 1.5rem;
    }
    .lookup-box {
      display: flex;
      gap: 0.75rem;
      margin-bottom: 1.5rem;
    }
    .lookup-box input {
      flex: 1;
      padding: 0.5rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.9rem;
    }
    .metadata-result {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 6px;
      padding: 1.25rem;
    }
    .metadata-result h3 {
      margin-top: 0;
      color: #1e40af;
    }
    .modal-overlay {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: rgba(0,0,0,0.5);
      display: flex;
      justify-content: center;
      align-items: center;
      z-index: 1000;
    }
    .modal-dialog {
      background: #ffffff;
      border-radius: 8px;
      width: 90%;
      max-width: 550px;
      padding: 1.5rem;
    }
    .modal-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 1px solid #e2e8f0;
      padding-bottom: 0.75rem;
      margin-bottom: 1rem;
    }
    .modal-header h2 {
      margin: 0;
      font-size: 1.25rem;
    }
    .close-btn {
      background: none;
      border: none;
      font-size: 1.5rem;
      cursor: pointer;
    }
    .form-group {
      margin-bottom: 1rem;
    }
    .form-group label {
      display: block;
      font-size: 0.875rem;
      font-weight: 600;
      color: #475569;
      margin-bottom: 0.25rem;
    }
    .form-group input, .form-group textarea {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.875rem;
      box-sizing: border-box;
    }
    .checkbox-group label {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      cursor: pointer;
    }
    .checkbox-group input[type="checkbox"] {
      width: auto;
    }
    .modal-footer {
      display: flex;
      justify-content: flex-end;
      gap: 0.75rem;
      border-top: 1px solid #e2e8f0;
      padding-top: 1rem;
      margin-top: 1rem;
    }
    .badge {
      padding: 0.2rem 0.5rem;
      border-radius: 12px;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .badge-success { background: #dcfce7; color: #166534; }
    .badge-warning { background: #fef3c7; color: #92400e; }
    .badge-danger { background: #fee2e2; color: #991b1b; }
    .badge-info { background: #e0f2fe; color: #0369a1; }
    .badge-secondary { background: #f1f5f9; color: #64748b; }
    .btn {
      padding: 0.5rem 1rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 500;
      cursor: pointer;
      border: 1px solid transparent;
    }
    .btn-primary { background: #2563eb; color: #ffffff; }
    .btn-secondary { background: #f1f5f9; color: #334155; border-color: #cbd5e1; }
    .btn-sm { padding: 0.3rem 0.65rem; font-size: 0.8rem; }
    .table-responsive { overflow-x: auto; }
    .data-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .data-table th, .data-table td { padding: 0.75rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
    .data-table th { background: #f8fafc; font-weight: 600; color: #475569; }
    .text-muted { color: #94a3b8; }
    .text-success { color: #16a34a; }
    .text-danger { color: #dc2626; }
    .text-center { text-align: center; }
  `]
})
export class IntegrationDashboardComponent implements OnInit {
  private readonly service = inject(IntegrationService);

  activeTab = signal<'configs' | 'logs' | 'lookup'>('configs');
  configurations = signal<IntegrationConfigurationDto[]>([]);
  executionLogs = signal<IntegrationExecutionLogDto[]>([]);

  // Modal editing
  editingConfig = signal<IntegrationConfigurationDto | null>(null);
  formIsEnabled = false;
  formBaseUrl = '';
  formApiKey = '';
  formSecret = '';
  formConfigJson = '';

  // Metadata lookup
  lookupIsbn = '9780140449174';
  isLookingUp = signal<boolean>(false);
  metadataResult = signal<ExternalBookMetadataDto | null>(null);

  ngOnInit(): void {
    this.loadConfigurations();
  }

  loadConfigurations(): void {
    this.service.getConfigurations().subscribe({
      next: (res) => this.configurations.set(res)
    });
  }

  loadLogs(): void {
    this.service.getExecutionLogs().subscribe({
      next: (res) => this.executionLogs.set(res.items)
    });
  }

  testConnection(config: IntegrationConfigurationDto): void {
    this.service.testIntegration(config.id).subscribe({
      next: () => {
        this.loadConfigurations();
      }
    });
  }

  openEditModal(config: IntegrationConfigurationDto): void {
    this.editingConfig.set(config);
    this.formIsEnabled = config.isEnabled;
    this.formBaseUrl = config.baseUrl || '';
    this.formApiKey = '';
    this.formSecret = '';
    this.formConfigJson = config.configurationJson || '';
  }

  closeEditModal(): void {
    this.editingConfig.set(null);
  }

  saveConfiguration(): void {
    const config = this.editingConfig();
    if (!config) return;

    const req: UpdateIntegrationConfigRequest = {
      isEnabled: this.formIsEnabled,
      baseUrl: this.formBaseUrl || undefined,
      apiKey: this.formApiKey || undefined,
      secret: this.formSecret || undefined,
      configurationJson: this.formConfigJson || undefined
    };

    this.service.updateConfiguration(config.id, req).subscribe({
      next: () => {
        this.closeEditModal();
        this.loadConfigurations();
      }
    });
  }

  performLookup(): void {
    if (!this.lookupIsbn.trim()) return;

    this.isLookingUp.set(true);
    this.service.lookupBookMetadata(this.lookupIsbn).subscribe({
      next: (res) => {
        this.metadataResult.set(res);
        this.isLookingUp.set(false);
      },
      error: () => {
        this.isLookingUp.set(false);
      }
    });
  }

  getProviderIcon(type: string): string {
    switch (type) {
      case 'BarcodeScanner': return '🏷️';
      case 'EmailProvider': return '✉️';
      case 'SmsGateway': return '📱';
      case 'PaymentGateway': return '💳';
      case 'MetadataProvider': return '📚';
      case 'Webhooks': return '🪝';
      default: return '🔌';
    }
  }

  getHealthBadgeClass(status: string): string {
    switch (status) {
      case 'Healthy': return 'badge-success';
      case 'Degraded': return 'badge-warning';
      case 'Error': return 'badge-danger';
      default: return 'badge-secondary';
    }
  }
}
