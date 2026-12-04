import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SettingsService } from '../../core/services/settings.service';
import {
  SystemSettingDto,
  EffectiveSettingsDto,
  LibraryPolicyDto,
  UpdateLibraryPolicyRequest,
  BatchUpdateSettingsRequest
} from '../../core/models/settings.models';

@Component({
  selector: 'app-settings-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="settings-container">
      <!-- Header -->
      <div class="settings-header">
        <div class="header-titles">
          <h1>System Configuration & Library Policies</h1>
          <p>Tenant-wide settings, operational parameters, library circulation policies, and 4-tier resolution hierarchy.</p>
        </div>
        <div class="header-actions">
          <button
            class="btn btn-outline"
            [disabled]="isLoading()"
            (click)="refreshCurrentTab()">
            🔄 Refresh
          </button>
        </div>
      </div>

      <!-- Notification Alerts -->
      <div class="alert alert-success" *ngIf="successMessage()">
        {{ successMessage() }}
      </div>
      <div class="alert alert-danger" *ngIf="errorMessage()">
        {{ errorMessage() }}
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-nav">
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'General'"
          (click)="selectTab('General')">
          🏛️ General
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'Localization'"
          (click)="selectTab('Localization')">
          🌍 Localization
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'Security'"
          (click)="selectTab('Security')">
          🔒 Security
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'FileStorage'"
          (click)="selectTab('FileStorage')">
          💾 File Storage
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'Notification'"
          (click)="selectTab('Notification')">
          🔔 Notifications
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'Policies'"
          (click)="selectTab('Policies')">
          📋 Circulation Policies
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'Effective'"
          (click)="selectTab('Effective')">
          🔍 Effective Settings
        </button>
      </div>

      <!-- Category Settings Tab (General, Localization, Security, FileStorage, Notification) -->
      <div class="tab-card" *ngIf="isCategoryTab(activeTab())">
        <div class="card-header">
          <div>
            <h3>{{ activeTab() }} Configuration</h3>
            <p class="text-muted">Manage system parameters for the {{ activeTab() }} subsystem.</p>
          </div>
          <div class="card-actions">
            <button
              class="btn btn-secondary"
              [disabled]="isSaving()"
              (click)="resetCategory()">
              Reset to Defaults
            </button>
            <button
              class="btn btn-primary"
              [disabled]="isSaving()"
              (click)="saveCategorySettings()">
              <span *ngIf="isSaving()">Saving...</span>
              <span *ngIf="!isSaving()">💾 Save Changes</span>
            </button>
          </div>
        </div>

        <div class="settings-form" *ngIf="!isLoading()">
          <div class="form-row" *ngFor="let setting of categorySettings()">
            <div class="setting-meta">
              <label class="setting-title">{{ getShortKey(setting.settingKey) }}</label>
              <span class="setting-desc">{{ setting.description || 'Configurable tenant parameter' }}</span>
              <span class="scope-pill">{{ setting.scope }}</span>
            </div>
            <div class="setting-input">
              <!-- Boolean toggle -->
              <input
                *ngIf="setting.dataType === 'Boolean'"
                type="checkbox"
                class="checkbox-lg"
                [checked]="setting.settingValue.toLowerCase() === 'true'"
                (change)="onCheckboxChange(setting, $event)" />

              <!-- Number input -->
              <input
                *ngIf="setting.dataType === 'Number'"
                type="number"
                class="form-control"
                [(ngModel)]="setting.settingValue" />

              <!-- String / Json text input -->
              <input
                *ngIf="setting.dataType !== 'Boolean' && setting.dataType !== 'Number'"
                type="text"
                class="form-control"
                [(ngModel)]="setting.settingValue" />
            </div>
          </div>
          <div *ngIf="categorySettings().length === 0" class="empty-state">
            No configurable settings found in this category.
          </div>
        </div>
        <div *ngIf="isLoading()" class="loading-state">Loading settings...</div>
      </div>

      <!-- Library Circulation Policies Tab -->
      <div class="tab-card" *ngIf="activeTab() === 'Policies'">
        <div class="card-header">
          <div>
            <h3>Circulation & Borrowing Policies (M07)</h3>
            <p class="text-muted">Enforce loan limits, durations, overdue fine calculations, and reservation parameters.</p>
          </div>
          <div class="card-actions">
            <button
              class="btn btn-primary"
              [disabled]="isSaving()"
              (click)="savePolicy()">
              <span *ngIf="isSaving()">Saving...</span>
              <span *ngIf="!isSaving()">💾 Save Policy</span>
            </button>
          </div>
        </div>

        <div class="policy-form" *ngIf="policy() && !isLoading()">
          <h4 class="section-title">Borrowing & Loan Limits</h4>
          <div class="form-grid">
            <div class="form-group">
              <label>Max Loans Allowed (1 - 50)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.maxLoansAllowed" min="1" max="50" />
            </div>
            <div class="form-group">
              <label>Default Loan Duration (Days, 1 - 90)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.defaultLoanDurationDays" min="1" max="90" />
            </div>
            <div class="form-group">
              <label>Max Renewals (0 - 10)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.maxRenewalCount" min="0" max="10" />
            </div>
            <div class="form-group">
              <label>Renewal Duration (Days, 1 - 90)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.renewalDurationDays" min="1" max="90" />
            </div>
          </div>

          <h4 class="section-title">Fines, Charges & Blocks</h4>
          <div class="form-grid">
            <div class="form-group">
              <label>Overdue Fine Rate Per Day ($0 - $100)</label>
              <input type="number" step="0.05" class="form-control" [(ngModel)]="policy()!.overdueFineRatePerDay" min="0" max="100" />
            </div>
            <div class="form-group">
              <label>Grace Period (Days, 0 - 30)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.gracePeriodDays" min="0" max="30" />
            </div>
            <div class="form-group">
              <label>Max Fine Amount Cap ($0 - $1000)</label>
              <input type="number" step="1.00" class="form-control" [(ngModel)]="policy()!.maxFineAmountCap" min="0" max="1000" />
            </div>
            <div class="form-group">
              <label>Borrowing Block Threshold ($0 - $1000)</label>
              <input type="number" step="1.00" class="form-control" [(ngModel)]="policy()!.blockBorrowingOnFinesThreshold" min="0" max="1000" />
            </div>
          </div>

          <h4 class="section-title">Reservations & Holds</h4>
          <div class="form-grid">
            <div class="form-group">
              <label>Max Active Reservations (1 - 20)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.maxActiveReservations" min="1" max="20" />
            </div>
            <div class="form-group">
              <label>Hold Pickup Window (Days, 1 - 30)</label>
              <input type="number" class="form-control" [(ngModel)]="policy()!.holdPickupWindowDays" min="1" max="30" />
            </div>
            <div class="form-group checkbox-group">
              <label>
                <input type="checkbox" [(ngModel)]="policy()!.blockRenewalOnHoldConflict" />
                Block Renewal If Item Is Queued For Another Patron
              </label>
            </div>
            <div class="form-group checkbox-group">
              <label>
                <input type="checkbox" [(ngModel)]="policy()!.allowDuplicateReservations" />
                Allow Duplicate Holds By Same Patron
              </label>
            </div>
          </div>
        </div>
        <div *ngIf="isLoading()" class="loading-state">Loading policy...</div>
      </div>

      <!-- Effective Settings Hierarchy Inspector Tab -->
      <div class="tab-card" *ngIf="activeTab() === 'Effective'">
        <div class="card-header">
          <div>
            <h3>Effective Configuration Hierarchy</h3>
            <p class="text-muted">Resolution precedence: BranchOverride &rarr; InstitutionOverride &rarr; TenantSetting &rarr; SystemDefault</p>
          </div>
        </div>

        <div class="table-responsive" *ngIf="effective() && !isLoading()">
          <table class="data-table">
            <thead>
              <tr>
                <th>Setting Key</th>
                <th>Effective Resolved Value</th>
                <th>Resolution Source Tier</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let item of getEffectiveList()">
                <td class="mono-cell"><code>{{ item.key }}</code></td>
                <td><strong>{{ item.value }}</strong></td>
                <td>
                  <span class="badge" [ngClass]="getSourceBadgeClass(item.source)">
                    {{ item.source }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <div *ngIf="isLoading()" class="loading-state">Computing effective resolution...</div>
      </div>
    </div>
  `,
  styles: [`
    .settings-container { padding: 1.5rem; max-width: 1400px; margin: 0 auto; }
    .settings-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1.5rem; }
    .header-titles h1 { font-size: 1.75rem; font-weight: 700; color: #1e293b; margin: 0 0 0.25rem 0; }
    .header-titles p { color: #64748b; margin: 0; font-size: 0.875rem; }

    .alert { padding: 0.75rem 1rem; border-radius: 6px; margin-bottom: 1rem; font-size: 0.875rem; }
    .alert-success { background: #dcfce7; color: #15803d; border: 1px solid #bbf7d0; }
    .alert-danger { background: #fee2e2; color: #b91c1c; border: 1px solid #fecaca; }

    .tabs-nav { display: flex; gap: 0.5rem; border-bottom: 2px solid #e2e8f0; margin-bottom: 1.5rem; overflow-x: auto; }
    .tab-btn { padding: 0.65rem 1rem; background: none; border: none; border-bottom: 2px solid transparent; margin-bottom: -2px; font-weight: 600; font-size: 0.875rem; color: #64748b; cursor: pointer; transition: all 0.15s; white-space: nowrap; }
    .tab-btn:hover { color: #1e293b; }
    .tab-btn.active { color: #2563eb; border-bottom-color: #2563eb; }

    .tab-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 1.5rem; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1.5rem; padding-bottom: 1rem; border-bottom: 1px solid #f1f5f9; }
    .card-header h3 { margin: 0 0 0.25rem 0; font-size: 1.2rem; color: #1e293b; }
    .card-actions { display: flex; gap: 0.75rem; }

    .btn { padding: 0.5rem 1rem; border-radius: 6px; font-weight: 600; font-size: 0.875rem; cursor: pointer; border: none; }
    .btn:disabled { opacity: 0.6; cursor: not-allowed; }
    .btn-primary { background: #2563eb; color: #fff; }
    .btn-primary:hover:not(:disabled) { background: #1d4ed8; }
    .btn-secondary { background: #f1f5f9; color: #334155; border: 1px solid #cbd5e1; }
    .btn-outline { background: transparent; border: 1px solid #cbd5e1; color: #475569; }

    .settings-form { display: flex; flex-direction: column; gap: 1.25rem; }
    .form-row { display: grid; grid-template-columns: 2fr 1fr; gap: 1.5rem; align-items: center; padding-bottom: 1rem; border-bottom: 1px solid #f8fafc; }
    .setting-meta { display: flex; flex-direction: column; gap: 0.2rem; }
    .setting-title { font-weight: 600; color: #1e293b; font-size: 0.925rem; }
    .setting-desc { font-size: 0.8rem; color: #64748b; }
    .scope-pill { display: inline-block; width: fit-content; background: #e0f2fe; color: #0369a1; padding: 0.1rem 0.4rem; border-radius: 4px; font-size: 0.7rem; font-weight: 600; margin-top: 0.2rem; }

    .form-control { width: 100%; padding: 0.45rem 0.65rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.875rem; }
    .form-control:focus { outline: none; border-color: #2563eb; box-shadow: 0 0 0 2px rgba(37,99,235,0.15); }
    .checkbox-lg { width: 1.25rem; height: 1.25rem; accent-color: #2563eb; cursor: pointer; }

    .section-title { font-size: 1rem; font-weight: 700; color: #334155; margin: 1.5rem 0 1rem 0; border-bottom: 1px solid #f1f5f9; padding-bottom: 0.4rem; }
    .form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 1.25rem; margin-bottom: 1rem; }
    .form-group { display: flex; flex-direction: column; gap: 0.35rem; }
    .form-group label { font-size: 0.8rem; font-weight: 600; color: #475569; }
    .checkbox-group { justify-content: center; }
    .checkbox-group label { display: flex; align-items: center; gap: 0.5rem; font-size: 0.85rem; cursor: pointer; }

    .data-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .data-table th { background: #f8fafc; padding: 0.75rem 1rem; font-weight: 600; color: #475569; text-align: left; border-bottom: 1px solid #e2e8f0; }
    .data-table td { padding: 0.75rem 1rem; border-bottom: 1px solid #f1f5f9; }
    .mono-cell { font-family: monospace; font-size: 0.825rem; }

    .badge { padding: 0.2rem 0.55rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; display: inline-block; }
    .badge-branch { background: #fef3c7; color: #92400e; }
    .badge-institution { background: #e0e7ff; color: #3730a3; }
    .badge-tenant { background: #dcfce7; color: #166534; }
    .badge-default { background: #f1f5f9; color: #475569; }

    .loading-state, .empty-state { text-align: center; padding: 2.5rem; color: #64748b; }
  `]
})
export class SettingsDashboardComponent implements OnInit {
  private readonly settingsService = inject(SettingsService);

  activeTab = signal<string>('General');
  isLoading = signal<boolean>(false);
  isSaving = signal<boolean>(false);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  categorySettings = signal<SystemSettingDto[]>([]);
  policy = signal<LibraryPolicyDto | null>(null);
  effective = signal<EffectiveSettingsDto | null>(null);

  ngOnInit(): void {
    this.loadCategorySettings('General');
  }

  isCategoryTab(tab: string): boolean {
    return ['General', 'Localization', 'Security', 'FileStorage', 'Notification'].includes(tab);
  }

  selectTab(tab: string): void {
    this.activeTab.set(tab);
    this.clearAlerts();

    if (this.isCategoryTab(tab)) {
      this.loadCategorySettings(tab);
    } else if (tab === 'Policies') {
      this.loadPolicy();
    } else if (tab === 'Effective') {
      this.loadEffective();
    }
  }

  refreshCurrentTab(): void {
    this.selectTab(this.activeTab());
  }

  loadCategorySettings(category: string): void {
    this.isLoading.set(true);
    this.settingsService.getSettingsByCategory(category).subscribe({
      next: (res) => {
        this.categorySettings.set(res);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err.error?.detail || 'Failed to load category settings.');
        this.isLoading.set(false);
      }
    });
  }

  loadPolicy(): void {
    this.isLoading.set(true);
    this.settingsService.getPolicy().subscribe({
      next: (res) => {
        this.policy.set(res);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err.error?.detail || 'Failed to load circulation policy.');
        this.isLoading.set(false);
      }
    });
  }

  loadEffective(): void {
    this.isLoading.set(true);
    this.settingsService.getEffectiveSettings().subscribe({
      next: (res) => {
        this.effective.set(res);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err.error?.detail || 'Failed to resolve effective hierarchy.');
        this.isLoading.set(false);
      }
    });
  }

  saveCategorySettings(): void {
    this.clearAlerts();
    this.isSaving.set(true);

    const settingsMap: Record<string, string> = {};
    for (const item of this.categorySettings()) {
      settingsMap[item.settingKey] = item.settingValue;
    }

    const request: BatchUpdateSettingsRequest = {
      category: this.activeTab(),
      settings: settingsMap
    };

    this.settingsService.updateSettings(this.activeTab(), request).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.successMessage.set(`${this.activeTab()} settings saved successfully.`);
        this.loadCategorySettings(this.activeTab());
      },
      error: (err) => {
        this.isSaving.set(false);
        this.errorMessage.set(err.error?.detail || 'Failed to save settings.');
      }
    });
  }

  resetCategory(): void {
    if (!confirm(`Are you sure you want to reset all ${this.activeTab()} settings to system defaults?`)) {
      return;
    }

    this.clearAlerts();
    this.isSaving.set(true);

    this.settingsService.resetCategoryToDefaults(this.activeTab()).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.successMessage.set(`${this.activeTab()} settings have been reset to defaults.`);
        this.loadCategorySettings(this.activeTab());
      },
      error: (err) => {
        this.isSaving.set(false);
        this.errorMessage.set(err.error?.detail || 'Failed to reset settings.');
      }
    });
  }

  savePolicy(): void {
    if (!this.policy()) return;

    this.clearAlerts();
    this.isSaving.set(true);

    const pol = this.policy()!;
    const request: UpdateLibraryPolicyRequest = {
      maxLoansAllowed: Number(pol.maxLoansAllowed),
      defaultLoanDurationDays: Number(pol.defaultLoanDurationDays),
      maxRenewalCount: Number(pol.maxRenewalCount),
      renewalDurationDays: Number(pol.renewalDurationDays),
      overdueFineRatePerDay: Number(pol.overdueFineRatePerDay),
      gracePeriodDays: Number(pol.gracePeriodDays),
      maxFineAmountCap: Number(pol.maxFineAmountCap),
      blockBorrowingOnFinesThreshold: Number(pol.blockBorrowingOnFinesThreshold),
      maxActiveReservations: Number(pol.maxActiveReservations),
      holdPickupWindowDays: Number(pol.holdPickupWindowDays),
      blockRenewalOnHoldConflict: Boolean(pol.blockRenewalOnHoldConflict),
      allowDuplicateReservations: Boolean(pol.allowDuplicateReservations)
    };

    this.settingsService.updatePolicy(request).subscribe({
      next: (res) => {
        this.isSaving.set(false);
        this.policy.set(res);
        this.successMessage.set('Circulation policies updated successfully.');
      },
      error: (err) => {
        this.isSaving.set(false);
        this.errorMessage.set(err.error?.detail || 'Failed to update library policies.');
      }
    });
  }

  onCheckboxChange(setting: SystemSettingDto, event: Event): void {
    const input = event.target as HTMLInputElement;
    setting.settingValue = input.checked ? 'True' : 'False';
  }

  getShortKey(fullKey: string): string {
    const dotIndex = fullKey.indexOf('.');
    return dotIndex >= 0 ? fullKey.substring(dotIndex + 1) : fullKey;
  }

  getEffectiveList(): Array<{ key: string; value: string; source: string }> {
    const eff = this.effective();
    if (!eff || !eff.effectiveValues) return [];

    return Object.keys(eff.effectiveValues).map((k) => ({
      key: k,
      value: eff.effectiveValues[k],
      source: eff.sources[k] || 'SystemDefault'
    }));
  }

  getSourceBadgeClass(source: string): string {
    switch (source) {
      case 'BranchOverride': return 'badge-branch';
      case 'InstitutionOverride': return 'badge-institution';
      case 'TenantSetting': return 'badge-tenant';
      default: return 'badge-default';
    }
  }

  clearAlerts(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);
  }
}
