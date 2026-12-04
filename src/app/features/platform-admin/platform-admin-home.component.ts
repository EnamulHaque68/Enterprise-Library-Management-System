import { Component, OnInit, inject, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { DashboardService } from '../../core/services/dashboard.service';
import { PlatformAdminService } from '../../core/services/platform-admin.service';
import { AnalyticsService } from '../../core/services/analytics.service';
import { AuditService } from '../../core/services/audit.service';
import { PlatformAdminDashboardDto } from '../../core/models/dashboard.models';
import { PlatformSystemDiagnosticsDto, UpdateTenantStatusRequest } from '../../core/models/platform-admin.models';
import { ComprehensiveAnalyticsDto } from '../../core/models/analytics.models';
import { AuditLogDto } from '../../core/models/audit.models';

interface UsageSeriesPoint {
  label: string;
  primary: number;
  secondary: number;
}

interface CatalogSlice {
  label: string;
  count: number;
  pct: number;
  color: string;
  dash: string;
  offset: number;
}

@Component({
  selector: 'app-platform-admin-home',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="pa-page">
      <!-- Top Header -->
      <header class="pa-header">
        <div class="pa-title-wrap">
          <span class="leaf-emblem" aria-hidden="true">
            <svg viewBox="0 0 36 36" width="32" height="32" fill="none">
              <path d="M18 30C18 18 10 12 4 12C4 21 10 27 18 28Z" fill="#22c55e"/>
              <path d="M18 30C18 15 26 7 33 7C33 19 26 26 18 28Z" fill="#15803d"/>
            </svg>
          </span>
          <div>
            <h2>Platform Super Admin Dashboard</h2>
            <p class="subtitle">Global SaaS multi-tenant infrastructure, tenant telemetry, and cross-organization health.</p>
          </div>
        </div>
        <div class="pa-header-actions">
          <span class="date-pill">📅 {{ today | date:'MMM dd, yyyy' }}</span>
          <button type="button" class="btn-diag" (click)="openDiagnosticsModal()">
            <span>📈 System Diagnostics</span>
          </button>
        </div>
      </header>

      @if (loading) {
        <div class="loading-state">Loading platform telemetry &amp; analytics...</div>
      } @else if (error) {
        <div class="error-box">{{ error }}</div>
      } @else if (data) {
        <!-- Row 1: 4 Pastel KPI Cards -->
        <section class="kpi-row">
          <div class="kpi-card kpi-green">
            <div class="kpi-head">
              <span class="kpi-ico ico-green">👥</span>
              <span class="kpi-title">Total Tenants (SaaS)</span>
            </div>
            <div class="kpi-num">{{ data.totalTenants }}</div>
            <div class="kpi-sub">
              <strong class="txt-green">{{ data.activeTenants }} Active</strong> &bull;
              <span [class.txt-red]="data.suspendedTenants > 0">{{ data.suspendedTenants }} Suspended</span>
            </div>
          </div>

          <div class="kpi-card kpi-blue">
            <div class="kpi-head">
              <span class="kpi-ico ico-blue">🏛️</span>
              <span class="kpi-title">Organizational Hierarchy</span>
            </div>
            <div class="kpi-num">{{ data.totalBranches }}</div>
            <div class="kpi-sub">{{ data.totalInstitutions }} Institution &bull; {{ data.totalLibraries }} Library Campuses</div>
          </div>

          <div class="kpi-card kpi-purple">
            <div class="kpi-head">
              <span class="kpi-ico ico-purple">🪪</span>
              <span class="kpi-title">Platform Users</span>
            </div>
            <div class="kpi-num">{{ data.totalPlatformUsers }}</div>
            <div class="kpi-sub">Across all tenant partitions</div>
          </div>

          <div class="kpi-card kpi-amber">
            <div class="kpi-head">
              <span class="kpi-ico ico-amber">📚</span>
              <span class="kpi-title">Global Catalog &amp; Inventory</span>
            </div>
            <div class="kpi-num">{{ data.totalGlobalCopies }}</div>
            <div class="kpi-sub">{{ data.totalGlobalBooks }} Distinct titles registered</div>
          </div>
        </section>

        <!-- Row 2: Platform Usage Overview + Catalog by Type + System Health -->
        <section class="mid-row">
          <!-- Platform Usage Chart -->
          <div class="card">
            <div class="card-head">
              <div>
                <h3>📊 Platform Usage Overview</h3>
              </div>
              <select class="range-select" [(ngModel)]="usageRange" (ngModelChange)="loadUsageRange()">
                <option value="30">Last 30 Days</option>
                <option value="90">Last 90 Days</option>
              </select>
            </div>

            <div class="usage-body">
              <div class="chart-svg-wrap">
                <svg viewBox="0 0 460 175" class="usage-svg" role="img" aria-label="Platform usage trend chart">
                  <defs>
                    <linearGradient id="gLoans" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stop-color="#22c55e" stop-opacity="0.28"/>
                      <stop offset="100%" stop-color="#22c55e" stop-opacity="0"/>
                    </linearGradient>
                    <linearGradient id="gAccess" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stop-color="#3b82f6" stop-opacity="0.25"/>
                      <stop offset="100%" stop-color="#3b82f6" stop-opacity="0"/>
                    </linearGradient>
                  </defs>
                  <!-- Horizontal Grid Lines -->
                  <line x1="32" y1="20" x2="445" y2="20" stroke="#f1f5f9" stroke-width="1"/>
                  <line x1="32" y1="58" x2="445" y2="58" stroke="#f1f5f9" stroke-width="1"/>
                  <line x1="32" y1="96" x2="445" y2="96" stroke="#f1f5f9" stroke-width="1"/>
                  <line x1="32" y1="134" x2="445" y2="134" stroke="#e2e8f0" stroke-width="1"/>
                  <text x="4" y="24" class="ax">{{ usageMax }}</text>
                  <text x="4" y="62" class="ax">{{ usageMid }}</text>
                  <text x="4" y="138" class="ax">0</text>

                  <path [attr.d]="primaryAreaPath" fill="url(#gLoans)"/>
                  <path [attr.d]="secondaryAreaPath" fill="url(#gAccess)"/>
                  <path [attr.d]="primaryLinePath" fill="none" stroke="#16a34a" stroke-width="2.4" stroke-linecap="round"/>
                  <path [attr.d]="secondaryLinePath" fill="none" stroke="#2563eb" stroke-width="2.2" stroke-linecap="round"/>

                  @for (pt of chartDots; track pt.x) {
                    <circle [attr.cx]="pt.x" [attr.cy]="pt.y1" r="3" fill="#fff" stroke="#16a34a" stroke-width="2">
                      <title>{{ pt.label }}: {{ pt.v1 }} loans</title>
                    </circle>
                    <circle [attr.cx]="pt.x" [attr.cy]="pt.y2" r="2.6" fill="#fff" stroke="#2563eb" stroke-width="1.8">
                      <title>{{ pt.label }}: {{ pt.v2 }} returns</title>
                    </circle>
                  }
                  @for (tick of xTicks; track tick.x) {
                    <text [attr.x]="tick.x" y="156" text-anchor="middle" class="ax">{{ tick.label }}</text>
                  }
                </svg>
              </div>

              <div class="usage-stats">
                <div class="ustat">
                  <div class="ustat-lbl"><span class="dot d-green"></span> Circulation Loans</div>
                  <div class="ustat-val">{{ usageLoansTotal }} <small class="txt-green">{{ onTimeReturnRate }}% on-time</small></div>
                </div>
                <div class="ustat">
                  <div class="ustat-lbl"><span class="dot d-blue"></span> Digital Accesses</div>
                  <div class="ustat-val">{{ usageDigitalTotal }} <small class="txt-blue">{{ utilizationPct }}% stock active</small></div>
                </div>
                <a routerLink="/analytics" class="view-analytics-link">Open Intelligence Center &rarr;</a>
              </div>
            </div>
          </div>

          <!-- Catalog by Type Donut -->
          <div class="card">
            <div class="card-head">
              <h3>📗 Catalog by Type</h3>
            </div>
            <div class="donut-wrap">
              <svg viewBox="0 0 140 140" class="donut-svg" role="img" aria-label="Catalog breakdown">
                <circle cx="70" cy="70" r="52" fill="none" stroke="#f1f5f9" stroke-width="18"/>
                @for (slice of catalogSlices; track slice.label) {
                  <circle
                    cx="70"
                    cy="70"
                    r="52"
                    fill="none"
                    [attr.stroke]="slice.color"
                    stroke-width="18"
                    [attr.stroke-dasharray]="slice.dash"
                    [attr.stroke-dashoffset]="slice.offset"
                    transform="rotate(-90 70 70)">
                    <title>{{ slice.label }}: {{ slice.count }} ({{ slice.pct }}%)</title>
                  </circle>
                }
                <text x="70" y="67" text-anchor="middle" class="donut-num">{{ totalDonutItems }}</text>
                <text x="70" y="83" text-anchor="middle" class="donut-sub">Assets</text>
              </svg>

              <div class="donut-legend">
                @for (slice of catalogSlices; track slice.label) {
                  <div class="leg-row">
                    <span class="leg-left"><span class="dot" [style.background]="slice.color"></span>{{ slice.label }}</span>
                    <span class="leg-right"><strong>{{ slice.count }}</strong> ({{ slice.pct }}%)</span>
                  </div>
                }
              </div>
            </div>
          </div>

          <!-- System Health -->
          <div class="card">
            <div class="card-head">
              <h3>💚 System Health</h3>
              <span class="health-pill" [class.degraded]="data.systemHealth.overallStatus !== 'Operational'">
                ● {{ data.systemHealth.overallStatus === 'Operational' ? 'Healthy' : data.systemHealth.overallStatus }}
              </span>
            </div>
            <div class="health-list">
              <div class="health-item">
                <span>🗄️ Database <small>({{ data.systemHealth.databaseLatencyMs | number:'1.0-1' }} ms)</small></span>
                <span class="chk" [class.warn]="!data.systemHealth.databaseHealthy">{{ data.systemHealth.databaseHealthy ? '✓' : '!' }}</span>
              </div>
              <div class="health-item">
                <span>⚙️ Background Workers</span>
                <span class="chk" [class.warn]="!data.systemHealth.backgroundWorkersHealthy">{{ data.systemHealth.backgroundWorkersHealthy ? '✓' : '!' }}</span>
              </div>
              <div class="health-item">
                <span>📁 Storage</span>
                <span class="chk" [class.warn]="!data.systemHealth.fileStorageHealthy">{{ data.systemHealth.fileStorageHealthy ? '✓' : '!' }}</span>
              </div>
              <div class="health-item">
                <span>🔌 APIs &amp; Integrations</span>
                <span class="chk">✓</span>
              </div>
            </div>
          </div>
        </section>

        <!-- Row 3: Tenant Directory & Recent Activities -->
        <section class="bot-row">
          <div class="card" id="tenant-directory">
            <div class="card-head">
              <div>
                <h3>🏢 Tenant Organizations Directory</h3>
                <p class="card-sub">Provisioned multi-tenant subscriptions and lifecycle status.</p>
              </div>
              <a routerLink="/organization" class="btn-emerald">+ Manage Orgs</a>
            </div>
            <div class="table-wrap">
              <table class="pa-table">
                <thead>
                  <tr>
                    <th>Code</th>
                    <th>Organization Name</th>
                    <th>Status</th>
                    <th>Users</th>
                    <th>Books</th>
                    <th>Provisioned</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  @for (tenant of data.recentTenants; track tenant.tenantId) {
                    <tr>
                      <td><code>{{ tenant.identifier }}</code></td>
                      <td><strong>{{ tenant.name }}</strong></td>
                      <td>
                        <span class="status-pill" [class.active]="tenant.status === 'Active'">● {{ tenant.status }}</span>
                      </td>
                      <td>{{ tenant.usersCount }}</td>
                      <td>{{ tenant.booksCount }}</td>
                      <td>{{ tenant.createdAtUtc | date:'mediumDate' }}</td>
                      <td>
                        <button type="button" class="btn-dots" title="Change tenant lifecycle status" (click)="openStatusModal(tenant)">
                          Status &hellip;
                        </button>
                      </td>
                    </tr>
                  } @empty {
                    <tr>
                      <td colspan="7" class="empty-td">No provisioned tenants found.</td>
                    </tr>
                  }
                </tbody>
              </table>
            </div>
          </div>

          <div class="card">
            <div class="card-head">
              <h3>🕒 Recent Activities</h3>
              <a routerLink="/audit-logs" class="view-all">View All</a>
            </div>
            <div class="act-list">
              @for (log of recentLogs; track log.id) {
                <div class="act-item">
                  <span class="act-ico">{{ getActionIcon(log.action) }}</span>
                  <div class="act-body">
                    <div class="act-title">{{ formatActivity(log) }}</div>
                    <div class="act-meta">{{ log.userName || 'System' }} &bull; {{ getRelativeTime(log.timestampUtc) }}</div>
                  </div>
                </div>
              } @empty {
                <div class="empty-td">No recent audit activities recorded.</div>
              }
            </div>
          </div>
        </section>

        <!-- Row 4: Quick Actions -->
        <section class="card">
          <div class="card-head">
            <h3>⚡ Quick Actions</h3>
          </div>
          <div class="qa-grid">
            <a routerLink="/organization" class="qa-tile qa-green"><span>🏢</span><strong>Manage Tenants</strong></a>
            <a routerLink="/users" class="qa-tile qa-blue"><span>👤</span><strong>Create User</strong></a>
            <a routerLink="/catalog" class="qa-tile qa-purple"><span>📖</span><strong>Add Catalog Item</strong></a>
            <a routerLink="/import-export" class="qa-tile qa-amber"><span>📤</span><strong>Import Catalog</strong></a>
            <a routerLink="/reports" class="qa-tile qa-rose"><span>📊</span><strong>View Reports</strong></a>
            <a routerLink="/settings" class="qa-tile qa-teal"><span>⚙️</span><strong>System Settings</strong></a>
          </div>
        </section>
      }
    </div>

    <!-- Change Tenant Status Modal -->
    <div class="modal-overlay" *ngIf="selectedTenant()" (click)="closeStatusModal()">
      <div class="modal-content" (click)="$event.stopPropagation()">
        <div class="modal-header">
          <h3>Update Lifecycle Status: {{ selectedTenant()!.name }}</h3>
          <button class="btn-close" (click)="closeStatusModal()">&times;</button>
        </div>
        <div class="modal-body">
          <div class="form-group mb-4">
            <label>New Tenant Status</label>
            <select class="form-control" [(ngModel)]="newStatus">
              <option value="Active">Active</option>
              <option value="Suspended">Suspended</option>
              <option value="Archived">Archived</option>
            </select>
          </div>
          <div class="form-group">
            <label>Audit Reason (Required)</label>
            <textarea class="form-control" rows="3" [(ngModel)]="statusReason" placeholder="Provide reason for tenant status transition..."></textarea>
          </div>
        </div>
        <div class="modal-footer">
          <button class="btn btn-secondary" (click)="closeStatusModal()">Cancel</button>
          <button class="btn btn-emerald" [disabled]="isUpdatingStatus() || !statusReason.trim()" (click)="submitStatusUpdate()">
            {{ isUpdatingStatus() ? 'Updating...' : 'Confirm Status Change' }}
          </button>
        </div>
      </div>
    </div>

    <!-- System Diagnostics Modal -->
    <div class="modal-overlay" *ngIf="showDiagnostics()" (click)="closeDiagnosticsModal()">
      <div class="modal-content" (click)="$event.stopPropagation()">
        <div class="modal-header">
          <h3>Platform System Diagnostics</h3>
          <button class="btn-close" (click)="closeDiagnosticsModal()">&times;</button>
        </div>
        <div class="modal-body" *ngIf="diagnostics()">
          <div class="diag-grid">
            <div class="diag-item"><span class="diag-label">Runtime Version</span><span class="diag-val">{{ diagnostics()!.runtimeVersion }}</span></div>
            <div class="diag-item"><span class="diag-label">Framework</span><span class="diag-val">{{ diagnostics()!.frameworkDescription }}</span></div>
            <div class="diag-item"><span class="diag-label">Machine Name</span><span class="diag-val">{{ diagnostics()!.machineName }}</span></div>
            <div class="diag-item"><span class="diag-label">OS Architecture</span><span class="diag-val">{{ diagnostics()!.osArchitecture }}</span></div>
            <div class="diag-item"><span class="diag-label">Server Uptime</span><span class="diag-val">{{ diagnostics()!.serverUptime }}</span></div>
            <div class="diag-item"><span class="diag-label">DB Latency</span><span class="diag-val">{{ diagnostics()!.databaseLatencyMs | number:'1.1-2' }} ms</span></div>
            <div class="diag-item"><span class="diag-label">Active Tenants</span><span class="diag-val">{{ diagnostics()!.activeTenants }} / {{ diagnostics()!.totalTenants }}</span></div>
            <div class="diag-item"><span class="diag-label">Platform Accounts</span><span class="diag-val">{{ diagnostics()!.totalPlatformUsers }} users</span></div>
          </div>
        </div>
        <div class="modal-footer">
          <button class="btn btn-secondary" (click)="closeDiagnosticsModal()">Close</button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .pa-page{display:flex;flex-direction:column;gap:1.15rem}
    .pa-header{display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:1rem}
    .pa-title-wrap{display:flex;align-items:center;gap:.85rem}
    .pa-title-wrap h2{margin:0 0 .15rem;font-size:1.5rem;font-weight:700;color:#0f172a}
    .subtitle,.card-sub{margin:0;font-size:.84rem;color:#64748b}
    .pa-header-actions{display:flex;align-items:center;gap:.65rem}
    .date-pill{padding:.45rem .85rem;background:#fff;border:1px solid #cbd5e1;border-radius:8px;font-size:.82rem;font-weight:600;color:#334155}
    .btn-diag,.btn-emerald{padding:.48rem .95rem;border:none;border-radius:8px;background:linear-gradient(90deg,#14532d,#16a34a);color:#fff;font-size:.84rem;font-weight:600;cursor:pointer;text-decoration:none;display:inline-flex;align-items:center;gap:.35rem}

    .kpi-row{display:grid;grid-template-columns:repeat(4,1fr);gap:1rem}
    .kpi-card{border-radius:12px;padding:1.1rem 1.25rem;border:1px solid #e2e8f0;box-shadow:0 1px 3px rgba(15,23,42,.04)}
    .kpi-green{background:linear-gradient(135deg,#fff,#f0fdf4)}
    .kpi-blue{background:linear-gradient(135deg,#fff,#eff6ff)}
    .kpi-purple{background:linear-gradient(135deg,#fff,#f5f3ff)}
    .kpi-amber{background:linear-gradient(135deg,#fff,#fffbeb)}
    .kpi-head{display:flex;align-items:center;gap:.55rem;margin-bottom:.4rem}
    .kpi-ico{width:30px;height:30px;border-radius:8px;display:inline-flex;align-items:center;justify-content:center;font-size:.95rem}
    .ico-green{background:#dcfce7}.ico-blue{background:#dbeafe}.ico-purple{background:#ede9fe}.ico-amber{background:#fef3c7}
    .kpi-title{font-size:.82rem;font-weight:600;color:#334155}
    .kpi-num{font-size:2rem;font-weight:800;color:#0f172a;line-height:1.1;margin-bottom:.25rem}
    .kpi-sub{font-size:.76rem;color:#64748b}
    .txt-green{color:#15803d}.txt-red{color:#dc2626}.txt-blue{color:#2563eb}

    .mid-row{display:grid;grid-template-columns:1.9fr 1.1fr .95fr;gap:1rem}
    .bot-row{display:grid;grid-template-columns:1.55fr 1fr;gap:1rem}
    .card{background:#fff;border:1px solid #e2e8f0;border-radius:12px;padding:1.1rem 1.25rem;box-shadow:0 1px 3px rgba(15,23,42,.04)}
    .card-head{display:flex;justify-content:space-between;align-items:center;margin-bottom:.85rem;gap:.5rem}
    .card-head h3{margin:0;font-size:1rem;font-weight:700;color:#0f172a}
    .range-select{padding:.3rem .6rem;border:1px solid #cbd5e1;border-radius:6px;font-size:.78rem;color:#334155;background:#f8fafc}

    .usage-body{display:grid;grid-template-columns:1fr 145px;gap:.85rem;align-items:center}
    .usage-svg{width:100%;height:auto;display:block}
    .ax{font-size:9px;fill:#94a3b8}
    .usage-stats{display:flex;flex-direction:column;gap:.8rem}
    .ustat-lbl{font-size:.74rem;color:#64748b;display:flex;align-items:center;gap:.35rem}
    .ustat-val{font-size:1.35rem;font-weight:800;color:#0f172a;line-height:1.2}
    .ustat-val small{font-size:.72rem;font-weight:600;display:block}
    .dot{width:8px;height:8px;border-radius:50%;display:inline-block}
    .d-green{background:#16a34a}.d-blue{background:#2563eb}
    .view-analytics-link,.view-all{font-size:.76rem;font-weight:600;color:#15803d;text-decoration:none}

    .donut-wrap{display:flex;align-items:center;gap:1rem}
    .donut-svg{width:128px;height:128px;flex-shrink:0}
    .donut-num{font-size:20px;font-weight:800;fill:#0f172a}
    .donut-sub{font-size:10px;fill:#64748b}
    .donut-legend{flex:1;display:flex;flex-direction:column;gap:.45rem;font-size:.78rem}
    .leg-row{display:flex;justify-content:space-between;align-items:center;gap:.4rem}
    .leg-left{display:flex;align-items:center;gap:.4rem;color:#334155;font-weight:500}
    .leg-right{color:#64748b}

    .health-pill{padding:.18rem .55rem;border-radius:9999px;font-size:.72rem;font-weight:700;background:#dcfce7;color:#15803d}
    .health-pill.degraded{background:#fef3c7;color:#b45309}
    .health-list{display:flex;flex-direction:column;gap:.55rem}
    .health-item{display:flex;justify-content:space-between;align-items:center;padding:.45rem .65rem;border-radius:8px;background:#f8fafc;font-size:.82rem;font-weight:600;color:#1e293b}
    .health-item small{font-weight:400;color:#64748b}
    .chk{width:20px;height:20px;border-radius:50%;background:#16a34a;color:#fff;display:inline-flex;align-items:center;justify-content:center;font-size:.7rem;font-weight:800}
    .chk.warn{background:#d97706}

    .table-wrap{overflow-x:auto}
    .pa-table{width:100%;border-collapse:collapse;font-size:.82rem}
    .pa-table th{text-align:left;padding:.55rem .65rem;color:#64748b;font-weight:600;border-bottom:1px solid #e2e8f0;background:#f8fafc}
    .pa-table td{padding:.6rem .65rem;border-bottom:1px solid #f1f5f9;color:#1e293b}
    .status-pill{padding:.18rem .55rem;border-radius:9999px;font-size:.72rem;font-weight:700;background:#f1f5f9;color:#475569}
    .status-pill.active{background:#dcfce7;color:#15803d}
    .btn-dots{padding:.25rem .6rem;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font-size:.76rem;font-weight:600;cursor:pointer}
    .btn-dots:hover{background:#f0fdf4;border-color:#86efac}

    .act-list{display:flex;flex-direction:column;gap:.6rem}
    .act-item{display:flex;align-items:center;gap:.75rem;padding:.5rem .6rem;border-radius:8px;background:#f8fafc}
    .act-ico{width:30px;height:30px;border-radius:8px;background:#dcfce7;display:inline-flex;align-items:center;justify-content:center;font-size:.9rem;flex-shrink:0}
    .act-title{font-size:.82rem;font-weight:600;color:#0f172a}
    .act-meta{font-size:.72rem;color:#64748b}
    .empty-td{text-align:center;color:#94a3b8;padding:1.25rem}

    .qa-grid{display:grid;grid-template-columns:repeat(6,1fr);gap:.75rem}
    .qa-tile{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:.4rem;padding:.9rem .5rem;border-radius:10px;border:1px solid #e2e8f0;text-decoration:none;color:#1e293b;font-size:.8rem;transition:.15s}
    .qa-tile span{font-size:1.25rem}
    .qa-tile:hover{transform:translateY(-2px);box-shadow:0 4px 10px rgba(15,23,42,.06)}
    .qa-green{background:#f0fdf4}.qa-blue{background:#eff6ff}.qa-purple{background:#f5f3ff}.qa-amber{background:#fffbeb}.qa-rose{background:#fff1f2}.qa-teal{background:#f0fdfa}

    .loading-state,.error-box{padding:2.5rem;text-align:center;color:#64748b;background:#fff;border-radius:12px;border:1px solid #e2e8f0}
    .error-box{color:#b91c1c;background:#fee2e2}
    .form-group{display:flex;flex-direction:column;gap:.25rem;margin-bottom:.75rem}
    .form-group label{font-size:.75rem;font-weight:600;color:#475569;text-transform:uppercase}
    .form-control{padding:.45rem .65rem;border:1px solid #cbd5e1;border-radius:6px;font-size:.875rem}
    .modal-overlay{position:fixed;inset:0;background:rgba(0,0,0,.45);display:flex;justify-content:center;align-items:center;z-index:9999}
    .modal-content{background:#fff;border-radius:10px;width:90%;max-width:600px;max-height:85vh;display:flex;flex-direction:column;overflow:hidden}
    .modal-header{padding:1rem 1.5rem;border-bottom:1px solid #e2e8f0;display:flex;justify-content:space-between;align-items:center}
    .modal-header h3{margin:0;font-size:1.1rem;color:#1e293b}
    .btn-close{background:none;border:none;font-size:1.5rem;cursor:pointer;color:#64748b}
    .modal-body{padding:1.25rem 1.5rem;overflow-y:auto}
    .modal-footer{padding:.75rem 1.5rem;border-top:1px solid #e2e8f0;display:flex;justify-content:flex-end;gap:.5rem;background:#f8fafc}
    .btn-secondary{padding:.45rem .9rem;background:#f1f5f9;color:#334155;border:1px solid #cbd5e1;border-radius:6px;cursor:pointer;font-weight:600}
    .diag-grid{display:grid;grid-template-columns:1fr 1fr;gap:.85rem}
    .diag-item{background:#f8fafc;padding:.75rem;border-radius:6px;border:1px solid #e2e8f0}
    .diag-label{display:block;font-size:.72rem;color:#64748b;text-transform:uppercase;font-weight:600}
    .diag-val{font-size:.92rem;font-weight:600;color:#1e293b;font-family:monospace}

    @media(max-width:1200px){.kpi-row{grid-template-columns:repeat(2,1fr)}.mid-row,.bot-row{grid-template-columns:1fr}.qa-grid{grid-template-columns:repeat(3,1fr)}}
    @media(max-width:640px){.kpi-row,.qa-grid,.usage-body,.diag-grid{grid-template-columns:1fr}.donut-wrap{flex-direction:column}}
  `]
})
export class PlatformAdminHomeComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);
  private readonly platformAdminService = inject(PlatformAdminService);
  private readonly analyticsService = inject(AnalyticsService);
  private readonly auditService = inject(AuditService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly today = new Date();
  data: PlatformAdminDashboardDto | null = null;
  loading = true;
  error: string | null = null;
  usageRange: '30' | '90' = '30';

  selectedTenant = signal<any | null>(null);
  newStatus = 'Active';
  statusReason = '';
  isUpdatingStatus = signal<boolean>(false);

  showDiagnostics = signal<boolean>(false);
  diagnostics = signal<PlatformSystemDiagnosticsDto | null>(null);

  recentLogs: AuditLogDto[] = [];
  catalogSlices: CatalogSlice[] = [];
  totalDonutItems = 0;

  usageLoansTotal = 0;
  usageDigitalTotal = 0;
  onTimeReturnRate = 0;
  utilizationPct = 0;
  usageMax = 10;
  usageMid = 5;
  primaryLinePath = '';
  secondaryLinePath = '';
  primaryAreaPath = '';
  secondaryAreaPath = '';
  chartDots: Array<{ x: number; y1: number; y2: number; label: string; v1: number; v2: number }> = [];
  xTicks: Array<{ x: number; label: string }> = [];

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.error = null;
    const days = Number(this.usageRange);
    const fromIso = new Date(Date.now() - days * 86400000).toISOString();
    const toIso = new Date().toISOString();

    forkJoin({
      dash: this.dashboardService.getPlatformAdminDashboard(),
      analytics: this.analyticsService.getComprehensiveAnalytics(fromIso, toIso).pipe(catchError(() => of(null))),
      audit: this.auditService.getAuditLogs({ pageNumber: 1, pageSize: 4 }).pipe(catchError(() => of(null)))
    }).subscribe({
      next: ({ dash, analytics, audit }) => {
        this.data = dash;
        this.recentLogs = audit?.items || [];
        this.buildAnalyticsVisuals(dash, analytics);
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.error = err.error?.detail || err.message || 'Failed to load platform dashboard.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadUsageRange(): void {
    const days = Number(this.usageRange);
    const fromIso = new Date(Date.now() - days * 86400000).toISOString();
    const toIso = new Date().toISOString();
    this.analyticsService.getComprehensiveAnalytics(fromIso, toIso).pipe(catchError(() => of(null))).subscribe((analytics) => {
      if (this.data) {
        this.buildAnalyticsVisuals(this.data, analytics);
        this.cdr.markForCheck();
      }
    });
  }

  private buildAnalyticsVisuals(dash: PlatformAdminDashboardDto, analytics: ComprehensiveAnalyticsDto | null): void {
    // 1. Usage chart series from real circulation trends
    const circ = analytics?.circulation;
    const dig = analytics?.digitalAndEvents;
    const cat = analytics?.catalog;

    this.usageLoansTotal = circ?.totalLoansInPeriod ?? 0;
    this.usageDigitalTotal = (dig?.totalDigitalViews ?? 0) + (dig?.totalDigitalDownloads ?? 0);
    this.onTimeReturnRate = Math.round(circ?.onTimeReturnRatePercentage ?? 0);
    this.utilizationPct = Math.round(cat?.utilizationRatePercentage ?? 0);

    const rawTrends = circ?.circulationTrends || [];
    const points: UsageSeriesPoint[] = rawTrends.length >= 2
      ? rawTrends.map((t) => ({ label: t.period.slice(5), primary: t.primaryValue, secondary: t.secondaryValue }))
      : [
          { label: 'Start', primary: 0, secondary: 0 },
          { label: 'Today', primary: circ?.totalLoansInPeriod ?? 0, secondary: circ?.totalReturnsInPeriod ?? 0 }
        ];

    const maxVal = Math.max(4, ...points.flatMap((p) => [p.primary, p.secondary]));
    this.usageMax = Math.ceil(maxVal);
    this.usageMid = Math.round(this.usageMax / 2);

    const x0 = 36, x1 = 440, yTop = 20, yBot = 134;
    const stepX = points.length > 1 ? (x1 - x0) / (points.length - 1) : 0;

    this.chartDots = points.map((p, idx) => {
      const x = Math.round((x0 + idx * stepX) * 10) / 10;
      const y1 = Math.round((yBot - (p.primary / this.usageMax) * (yBot - yTop)) * 10) / 10;
      const y2 = Math.round((yBot - (p.secondary / this.usageMax) * (yBot - yTop)) * 10) / 10;
      return { x, y1, y2, label: p.label, v1: p.primary, v2: p.secondary };
    });

    this.primaryLinePath = this.chartDots.map((d, i) => `${i === 0 ? 'M' : 'L'}${d.x} ${d.y1}`).join(' ');
    this.secondaryLinePath = this.chartDots.map((d, i) => `${i === 0 ? 'M' : 'L'}${d.x} ${d.y2}`).join(' ');
    this.primaryAreaPath = `${this.primaryLinePath} L${this.chartDots[this.chartDots.length - 1].x} ${yBot} L${this.chartDots[0].x} ${yBot} Z`;
    this.secondaryAreaPath = `${this.secondaryLinePath} L${this.chartDots[this.chartDots.length - 1].x} ${yBot} L${this.chartDots[0].x} ${yBot} Z`;

    const stride = Math.max(1, Math.floor(this.chartDots.length / 5));
    this.xTicks = this.chartDots
      .filter((_, i) => i === 0 || i === this.chartDots.length - 1 || i % stride === 0)
      .map((d) => ({ x: d.x, label: d.label }));

    // 2. Catalog Donut Breakdown from real physical copies + digital titles
    const palette = ['#065f46', '#16a34a', '#3b82f6', '#f59e0b', '#8b5cf6'];
    const rawSlices = (cat?.formatBreakdown?.length ? cat.formatBreakdown : [
      { label: 'Physical Copies', count: dash.totalGlobalCopies, percentage: 100 }
    ]).map((item, idx) => ({
      label: item.label,
      count: item.count,
      color: palette[idx % palette.length]
    }));

    const digitalTitles = dig?.totalDigitalTitles ?? 0;
    if (digitalTitles > 0 && !rawSlices.some((s) => s.label.toLowerCase().includes('digital'))) {
      rawSlices.push({ label: 'Digital Assets', count: digitalTitles, color: '#0ea5e9' });
    }

    this.totalDonutItems = rawSlices.reduce((sum, s) => sum + s.count, 0) || dash.totalGlobalCopies;
    const circumference = 2 * Math.PI * 52;
    let cumulative = 0;
    this.catalogSlices = rawSlices.map((s) => {
      const fraction = this.totalDonutItems > 0 ? s.count / this.totalDonutItems : 0;
      const segLen = fraction * circumference;
      const slice: CatalogSlice = {
        label: s.label,
        count: s.count,
        pct: Math.round(fraction * 100),
        color: s.color,
        dash: `${segLen.toFixed(2)} ${(circumference - segLen).toFixed(2)}`,
        offset: -cumulative
      };
      cumulative += segLen;
      return slice;
    });
  }

  getActionIcon(action: string): string {
    const a = (action || '').toLowerCase();
    if (a.includes('login')) return '🔑';
    if (a.includes('create')) return '➕';
    if (a.includes('update') || a.includes('change')) return '⚙️';
    if (a.includes('export')) return '📤';
    return '✅';
  }

  formatActivity(log: AuditLogDto): string {
    return `${log.action} • ${log.entityType}`;
  }

  getRelativeTime(iso: string): string {
    const diffMin = Math.max(1, Math.floor((Date.now() - new Date(iso).getTime()) / 60000));
    if (diffMin < 60) return `${diffMin} min ago`;
    const hrs = Math.floor(diffMin / 60);
    if (hrs < 24) return `${hrs} hour${hrs > 1 ? 's' : ''} ago`;
    const days = Math.floor(hrs / 24);
    return `${days} day${days > 1 ? 's' : ''} ago`;
  }

  openStatusModal(tenant: any): void {
    this.selectedTenant.set(tenant);
    this.newStatus = tenant.status;
    this.statusReason = '';
  }

  closeStatusModal(): void {
    this.selectedTenant.set(null);
  }

  submitStatusUpdate(): void {
    if (!this.selectedTenant() || !this.statusReason.trim()) return;
    this.isUpdatingStatus.set(true);
    const req: UpdateTenantStatusRequest = { status: this.newStatus, reason: this.statusReason.trim() };
    this.platformAdminService.updateTenantStatus(this.selectedTenant().tenantId, req).subscribe({
      next: () => {
        this.isUpdatingStatus.set(false);
        this.closeStatusModal();
        this.loadDashboard();
      },
      error: (err) => {
        this.isUpdatingStatus.set(false);
        alert(err.error?.detail || 'Failed to update tenant status.');
      }
    });
  }

  openDiagnosticsModal(): void {
    this.showDiagnostics.set(true);
    this.platformAdminService.getDiagnostics().subscribe((res) => {
      this.diagnostics.set(res);
      this.cdr.markForCheck();
    });
  }

  closeDiagnosticsModal(): void {
    this.showDiagnostics.set(false);
  }
}
