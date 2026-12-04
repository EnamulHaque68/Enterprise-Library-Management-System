import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AnalyticsService } from '../../core/services/analytics.service';
import { LmsCurrencyPipe } from '../../shared/pipes/lms-currency.pipe';
import {
  ComprehensiveAnalyticsDto,
  CirculationAnalyticsDto,
  CatalogAnalyticsDto,
  MemberAnalyticsDto,
  FinancialAnalyticsDto,
  DigitalAndEventsAnalyticsDto,
  TimeSeriesPointDto
} from '../../core/models/analytics.models';

type AnalyticsTab = 'circulation' | 'catalog' | 'members' | 'financial' | 'digital-events';
type DatePreset = '7d' | '30d' | '90d' | '180d' | '365d' | 'custom';

@Component({
  selector: 'app-analytics-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, LmsCurrencyPipe],
  template: `
    <div class="analytics-container">
      <!-- Header -->
      <div class="analytics-header">
        <div class="header-titles">
          <h1>Library Intelligence & Analytics</h1>
          <p>Real-time analytics engine providing multi-dimensional insights across circulation, collection health, patron engagement, and finances.</p>
        </div>
        <div class="header-filters">
          <div class="preset-pills" role="group" aria-label="Quick date range">
            <button type="button" class="preset-btn" [class.active]="selectedPreset() === '7d'" (click)="applyPreset('7d')">7D</button>
            <button type="button" class="preset-btn" [class.active]="selectedPreset() === '30d'" (click)="applyPreset('30d')">30D</button>
            <button type="button" class="preset-btn" [class.active]="selectedPreset() === '90d'" (click)="applyPreset('90d')">90D</button>
            <button type="button" class="preset-btn" [class.active]="selectedPreset() === '180d'" (click)="applyPreset('180d')">6M</button>
            <button type="button" class="preset-btn" [class.active]="selectedPreset() === '365d'" (click)="applyPreset('365d')">1Y</button>
          </div>
          <div class="date-input-group">
            <label>From</label>
            <input type="date" [(ngModel)]="fromDate" (ngModelChange)="selectedPreset.set('custom')" />
          </div>
          <div class="date-input-group">
            <label>To</label>
            <input type="date" [(ngModel)]="toDate" (ngModelChange)="selectedPreset.set('custom')" />
          </div>
          <button class="btn btn-primary" (click)="loadAnalytics()" [disabled]="isLoading()">
            <span *ngIf="isLoading()">⏳ Loading...</span>
            <span *ngIf="!isLoading()">🔄 Refresh</span>
          </button>
        </div>
      </div>

      <!-- Executive Pulse Summary Strip -->
      <div class="executive-pulse" *ngIf="!isLoading() && analyticsData()">
        <button type="button" class="pulse-tile" (click)="activeTab.set('circulation')">
          <span class="pulse-kicker">Active Circulation</span>
          <span class="pulse-value">{{ circulation()?.activeLoansCount ?? 0 | number }} <small>active</small></span>
          <span class="pulse-sub" [class.text-red]="(circulation()?.overdueLoansCount ?? 0) > 0">
            {{ circulation()?.overdueLoansCount ?? 0 }} overdue · {{ circulation()?.activeReservationsCount ?? 0 }} holds
          </span>
        </button>
        <button type="button" class="pulse-tile" (click)="activeTab.set('catalog')">
          <span class="pulse-kicker">Collection Utilization</span>
          <span class="pulse-value">{{ catalog()?.utilizationRatePercentage ?? 0 | number:'1.1-1' }}%</span>
          <span class="pulse-sub">{{ catalog()?.totalUniqueTitles ?? 0 }} titles · {{ catalog()?.totalCopies ?? 0 }} copies</span>
        </button>
        <button type="button" class="pulse-tile" (click)="activeTab.set('members')">
          <span class="pulse-kicker">Patron Standing</span>
          <span class="pulse-value">{{ members()?.activeMembers ?? 0 | number }} <small>/ {{ members()?.totalMembers ?? 0 }}</small></span>
          <span class="pulse-sub">{{ members()?.borrowingPatronsCount ?? 0 }} active borrowers (90d)</span>
        </button>
        <button type="button" class="pulse-tile" (click)="activeTab.set('financial')">
          <span class="pulse-kicker">Fine Collection Rate</span>
          <span class="pulse-value text-green">{{ financial()?.collectionRatePercentage ?? 0 | number:'1.1-1' }}%</span>
          <span class="pulse-sub">{{ financial()?.totalOutstandingAmount | lmsCurrency }} outstanding</span>
        </button>
        <button type="button" class="pulse-tile" (click)="activeTab.set('digital-events')">
          <span class="pulse-kicker">Digital & Events</span>
          <span class="pulse-value">{{ ((digitalEvents()?.totalDigitalViews ?? 0) + (digitalEvents()?.totalDigitalDownloads ?? 0)) | number }} <small>hits</small></span>
          <span class="pulse-sub">{{ digitalEvents()?.eventAttendanceRate ?? 0 | number:'1.1-1' }}% event turnout</span>
        </button>
      </div>

      <!-- Navigation Tabs -->
      <div class="tabs-bar">
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'circulation'"
          (click)="activeTab.set('circulation')">
          🔄 Circulation Analytics
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'catalog'"
          (click)="activeTab.set('catalog')">
          📚 Catalog & Collection
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'members'"
          (click)="activeTab.set('members')">
          👥 Member Demographics
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'financial'"
          (click)="activeTab.set('financial')">
          💰 Financial Insights
        </button>
        <button
          class="tab-btn"
          [class.active]="activeTab() === 'digital-events'"
          (click)="activeTab.set('digital-events')">
          🌐 Digital & Events
        </button>
      </div>

      <!-- Error State -->
      <div class="alert alert-error" *ngIf="errorMessage()">
        ⚠️ {{ errorMessage() }}
      </div>

      <!-- Loading State -->
      <div class="loading-state" *ngIf="isLoading()">
        <div class="spinner"></div>
        <p>Crunching analytics data across library database aggregates...</p>
      </div>

      <!-- Main Content Area -->
      <div class="tab-content" *ngIf="!isLoading() && analyticsData()">
        <!-- TAB 1: CIRCULATION ANALYTICS -->
        <div *ngIf="activeTab() === 'circulation'" class="tab-pane">
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-label">Total Loans In Period</div>
              <div class="kpi-val">{{ circulation()?.totalLoansInPeriod | number }}</div>
              <div class="kpi-desc">Renewals processed: {{ circulation()?.totalRenewalsInPeriod ?? 0 }}</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Total Returns & On-Time</div>
              <div class="kpi-val text-green">{{ circulation()?.totalReturnsInPeriod | number }}</div>
              <div class="kpi-desc">On-time return rate: {{ circulation()?.onTimeReturnRatePercentage ?? 0 | number:'1.1-1' }}%</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Currently Checked Out</div>
              <div class="kpi-val">{{ circulation()?.activeLoansCount ?? 0 | number }}</div>
              <div class="kpi-desc" [class.text-red]="(circulation()?.overdueLoansCount ?? 0) > 0">
                {{ circulation()?.overdueLoansCount ?? 0 }} overdue ({{ circulation()?.overdueRatePercentage ?? 0 | number:'1.1-1' }}%)
              </div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Average Loan Duration</div>
              <div class="kpi-val">{{ circulation()?.averageLoanDurationDays | number:'1.1-1' }} <span class="unit">days</span></div>
              <div class="kpi-desc">Mean days before check-in</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Reservations & Holds</div>
              <div class="kpi-val">{{ circulation()?.activeReservationsCount ?? 0 | number }}</div>
              <div class="kpi-desc">Fulfilled: {{ circulation()?.fulfilledReservationsInPeriod ?? 0 }} ({{ circulation()?.holdFulfillmentRatePercentage ?? 0 | number:'1.0-0' }}%)</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Collection Turnover</div>
              <div class="kpi-val">{{ circulation()?.collectionTurnoverRate ?? 0 | number:'1.2-2' }}<span class="unit">x</span></div>
              <div class="kpi-desc">Loans per active physical copy</div>
            </div>
          </div>

          <!-- Circulation Trends Bar Chart -->
          <div class="chart-card">
            <h3>Circulation Trends (Loans vs Returns)</h3>
            <div class="chart-legend">
              <span class="legend-item"><span class="legend-box color-loans"></span> Loans Issued</span>
              <span class="legend-item"><span class="legend-box color-returns"></span> Returned</span>
            </div>
            <div class="bar-chart-container" *ngIf="circulation()?.circulationTrends?.length">
              <div class="bar-group" *ngFor="let point of circulation()!.circulationTrends">
                <div class="bars-wrapper">
                  <div class="bar bar-primary" [style.height.%]="getBarHeight(point.primaryValue, maxSeriesValue(circulation()!.circulationTrends))" [title]="'Loans: ' + point.primaryValue">
                    <span class="bar-tooltip">{{ point.primaryValue }}</span>
                  </div>
                  <div class="bar bar-secondary" [style.height.%]="getBarHeight(point.secondaryValue, maxSeriesValue(circulation()!.circulationTrends))" [title]="'Returns: ' + point.secondaryValue">
                    <span class="bar-tooltip">{{ point.secondaryValue }}</span>
                  </div>
                </div>
                <div class="bar-label">{{ point.period }}</div>
              </div>
            </div>
            <div class="empty-chart" *ngIf="!circulation()?.circulationTrends?.length">
              No historical circulation data found for the selected date range.
            </div>
          </div>

          <!-- Row 1: Category & Branch -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Loans by Subject Category</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of circulation()?.loansByCategory">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} loans ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-blue" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!circulation()?.loansByCategory?.length">
                  No categorical loan data available.
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Circulation Share by Branch</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of circulation()?.loansByBranch">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} loans ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-teal" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!circulation()?.loansByBranch?.length">
                  No branch circulation breakdown available.
                </div>
              </div>
            </div>
          </div>

          <!-- Row 2: Loan Status & Top Borrowed Books -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Loan Lifecycle Status</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of circulation()?.loanStatusBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} loans ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill" [ngClass]="getLoanStatusClass(item.label)" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!circulation()?.loanStatusBreakdown?.length">
                  No loan status distribution available.
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Top Borrowed Books</h3>
              <div class="ranking-table-responsive">
                <table class="ranking-table">
                  <thead>
                    <tr>
                      <th>#</th>
                      <th>Book Title</th>
                      <th>Author</th>
                      <th class="text-right">Borrows</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr *ngFor="let b of circulation()?.topBorrowedBooks; let i = index">
                      <td><span class="rank-badge" [class.rank-gold]="i === 0" [class.rank-silver]="i === 1" [class.rank-bronze]="i === 2">{{ i + 1 }}</span></td>
                      <td>
                        <strong>{{ b.title }}</strong>
                        <div class="sub-meta" *ngIf="b.isbn">ISBN: {{ b.isbn }}</div>
                      </td>
                      <td>{{ b.author }}</td>
                      <td class="text-right font-bold">{{ b.borrowCount }}</td>
                    </tr>
                    <tr *ngIf="!circulation()?.topBorrowedBooks?.length">
                      <td colspan="4" class="text-center text-muted">No circulation records found</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>

        <!-- TAB 2: CATALOG & COLLECTION -->
        <div *ngIf="activeTab() === 'catalog'" class="tab-pane">
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-label">Total Unique Titles</div>
              <div class="kpi-val">{{ catalog()?.totalUniqueTitles | number }}</div>
              <div class="kpi-desc">Distinct bibliographic works</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Total Physical Copies</div>
              <div class="kpi-val">{{ catalog()?.totalCopies | number }}</div>
              <div class="kpi-desc">{{ getTitleCopyRatio() }} copies per title avg</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Available on Shelf</div>
              <div class="kpi-val text-green">{{ catalog()?.availableCopiesCount ?? 0 | number }}</div>
              <div class="kpi-desc">Ready for immediate checkout</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Collection Utilization</div>
              <div class="kpi-val">{{ catalog()?.utilizationRatePercentage ?? 0 | number:'1.1-1' }}%</div>
              <div class="kpi-desc">{{ catalog()?.issuedCopiesCount ?? 0 }} issued · {{ catalog()?.reservedCopiesCount ?? 0 }} reserved</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Collection Asset Value</div>
              <div class="kpi-val">{{ catalog()?.totalCollectionValue ?? 0 | lmsCurrency }}</div>
              <div class="kpi-desc">Cataloged accession value</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Inventory Health</div>
              <div class="kpi-val">{{ catalog()?.completedStocktakesCount ?? 0 | number }} <span class="unit">audits</span></div>
              <div class="kpi-desc">{{ catalog()?.maintenanceOrLostCopiesCount ?? 0 }} copies in repair / missing</div>
            </div>
          </div>

          <!-- Collection Growth Bar Chart -->
          <div class="chart-card">
            <h3>Collection Acquisitions (Last 6 Months)</h3>
            <div class="chart-legend">
              <span class="legend-item"><span class="legend-box color-loans"></span> New Titles</span>
              <span class="legend-item"><span class="legend-box color-returns"></span> Copies Accessioned</span>
            </div>
            <div class="bar-chart-container" *ngIf="catalog()?.collectionGrowth?.length">
              <div class="bar-group" *ngFor="let point of catalog()!.collectionGrowth">
                <div class="bars-wrapper">
                  <div class="bar bar-primary" [style.height.%]="getBarHeight(point.primaryValue, maxSeriesValue(catalog()!.collectionGrowth))" [title]="'New Titles: ' + point.primaryValue">
                    <span class="bar-tooltip">{{ point.primaryValue }}</span>
                  </div>
                  <div class="bar bar-secondary" [style.height.%]="getBarHeight(point.secondaryValue, maxSeriesValue(catalog()!.collectionGrowth))" [title]="'Copies Added: ' + point.secondaryValue">
                    <span class="bar-tooltip">{{ point.secondaryValue }}</span>
                  </div>
                </div>
                <div class="bar-label">{{ point.period }}</div>
              </div>
            </div>
          </div>

          <!-- Row 1: Copy Status & Physical Condition -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Physical Copy Availability Status</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.copyStatusBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} copies ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-teal" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Physical Condition Audit</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.conditionBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} copies ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-emerald" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Row 2: Categories & Languages -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Collection by Subject Classification</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.categoryBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} titles ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-purple" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Collection by Language</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.languageBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} titles ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-indigo" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Row 3: Edition/Format & Top Publishers -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Collection by Format / Edition</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.formatBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} titles ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-cyan" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Top Publishers in Catalog</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of catalog()?.publisherBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} titles ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-blue" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- TAB 3: MEMBER DEMOGRAPHICS -->
        <div *ngIf="activeTab() === 'members'" class="tab-pane">
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-label">Total Registered Patrons</div>
              <div class="kpi-val">{{ members()?.totalMembers | number }}</div>
              <div class="kpi-desc">Enrolled institution patrons</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Active Members</div>
              <div class="kpi-val text-green">{{ members()?.activeMembers | number }}</div>
              <div class="kpi-desc">{{ members()?.activePercentage | number:'1.1-1' }}% in good standing</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Active Borrowers (90d)</div>
              <div class="kpi-val">{{ members()?.borrowingPatronsCount ?? 0 | number }}</div>
              <div class="kpi-desc">{{ members()?.averageLoansPerMember ?? 0 | number:'1.1-1' }} avg loans / active patron</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Active Library Cards</div>
              <div class="kpi-val">{{ members()?.activeLibraryCardsCount ?? 0 | number }}</div>
              <div class="kpi-desc">Suspended accounts: {{ members()?.suspendedMembers ?? 0 }}</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Expiring Within 30 Days</div>
              <div class="kpi-val text-amber">{{ members()?.expiringSoonCount ?? 0 | number }}</div>
              <div class="kpi-desc">Upcoming membership renewals</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Accounts With Arrears</div>
              <div class="kpi-val" [class.text-red]="(members()?.delinquentPatronsCount ?? 0) > 0">{{ members()?.delinquentPatronsCount ?? 0 | number }}</div>
              <div class="kpi-desc">Patrons with overdues or fines</div>
            </div>
          </div>

          <!-- Membership Growth Bar Chart -->
          <div class="chart-card">
            <h3>Membership Enrollment Growth (Last 6 Months)</h3>
            <div class="chart-legend">
              <span class="legend-item"><span class="legend-box color-loans"></span> New Enrollments</span>
              <span class="legend-item"><span class="legend-box color-returns"></span> Cumulative Patrons</span>
            </div>
            <div class="bar-chart-container" *ngIf="members()?.membershipGrowth?.length">
              <div class="bar-group" *ngFor="let point of members()!.membershipGrowth">
                <div class="bars-wrapper">
                  <div class="bar bar-primary" [style.height.%]="getBarHeight(point.primaryValue, maxSeriesValue(members()!.membershipGrowth))" [title]="'New: ' + point.primaryValue">
                    <span class="bar-tooltip">{{ point.primaryValue }}</span>
                  </div>
                  <div class="bar bar-secondary" [style.height.%]="getBarHeight(point.secondaryValue, maxSeriesValue(members()!.membershipGrowth))" [title]="'Total: ' + point.secondaryValue">
                    <span class="bar-tooltip">{{ point.secondaryValue }}</span>
                  </div>
                </div>
                <div class="bar-label">{{ point.period }}</div>
              </div>
            </div>
          </div>

          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Member Status Distribution</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of members()?.statusBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} patrons ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-amber" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Patron Membership Tier Breakdown</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of members()?.membershipTypeBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} patrons ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-emerald" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div class="chart-card">
            <h3>Patrons Registered by Branch</h3>
            <div class="distribution-list">
              <div class="dist-item" *ngFor="let item of members()?.membersByBranch">
                <div class="dist-header">
                  <span class="dist-name">{{ item.label }}</span>
                  <span class="dist-nums">{{ item.count }} patrons ({{ item.percentage }}%)</span>
                </div>
                <div class="progress-track">
                  <div class="progress-fill fill-blue" [style.width.%]="item.percentage"></div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- TAB 4: FINANCIAL INSIGHTS -->
        <div *ngIf="activeTab() === 'financial'" class="tab-pane">
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-label">Total Assessed Fines</div>
              <div class="kpi-val">{{ financial()?.totalAssessedAmount | lmsCurrency }}</div>
              <div class="kpi-desc">Avg charge: {{ financial()?.averageFineAmount ?? 0 | lmsCurrency }}</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Collected Revenue</div>
              <div class="kpi-val text-green">{{ financial()?.totalCollectedAmount | lmsCurrency }}</div>
              <div class="kpi-desc">Recovery rate: {{ financial()?.collectionRatePercentage ?? 0 | number:'1.1-1' }}% ({{ financial()?.totalTransactionsCount ?? 0 }} txns)</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Administrative Waivers</div>
              <div class="kpi-val text-amber">{{ financial()?.totalWaivedAmount | lmsCurrency }}</div>
              <div class="kpi-desc">Waiver ratio: {{ financial()?.waiverRatePercentage ?? 0 | number:'1.1-1' }}% of assessed</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Outstanding Arrears</div>
              <div class="kpi-val text-red">{{ financial()?.totalOutstandingAmount | lmsCurrency }}</div>
              <div class="kpi-desc">Across {{ financial()?.unpaidAccountsCount ?? 0 }} patron account(s)</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Acquisition Spend (POs)</div>
              <div class="kpi-val">{{ financial()?.totalProcurementSpend ?? 0 | lmsCurrency }}</div>
              <div class="kpi-desc">{{ financial()?.purchaseOrdersCount ?? 0 }} purchase order(s) in period</div>
            </div>
          </div>

          <!-- Monthly Assessed vs Collected Chart -->
          <div class="chart-card">
            <h3>Monthly Fine Assessment vs Realized Collection (Last 6 Months)</h3>
            <div class="chart-legend">
              <span class="legend-item"><span class="legend-box color-assessed"></span> Assessed (BDT)</span>
              <span class="legend-item"><span class="legend-box color-collected"></span> Collected (BDT)</span>
            </div>
            <div class="bar-chart-container" *ngIf="financial()?.monthlyAssessedVsCollected?.length">
              <div class="bar-group" *ngFor="let point of financial()!.monthlyAssessedVsCollected">
                <div class="bars-wrapper">
                  <div class="bar bar-assessed" [style.height.%]="getBarHeight(point.primaryValue, maxSeriesValue(financial()!.monthlyAssessedVsCollected))" [title]="'Assessed: ' + (point.primaryValue | lmsCurrency)">
                    <span class="bar-tooltip">{{ point.primaryValue | number:'1.0-0' }}</span>
                  </div>
                  <div class="bar bar-collected" [style.height.%]="getBarHeight(point.secondaryValue, maxSeriesValue(financial()!.monthlyAssessedVsCollected))" [title]="'Collected: ' + (point.secondaryValue | lmsCurrency)">
                    <span class="bar-tooltip">{{ point.secondaryValue | number:'1.0-0' }}</span>
                  </div>
                </div>
                <div class="bar-label">{{ point.period }}</div>
              </div>
            </div>
            <div class="empty-chart" *ngIf="!financial()?.monthlyAssessedVsCollected?.length">
              No financial ledger entries found for the selected period.
            </div>
          </div>

          <!-- Fine Reason, Aging & Payment Methods -->
          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Fines by Charge Reason</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of financial()?.fineTypeBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ (item.amount ?? item.count) | lmsCurrency }} · {{ item.count }} charges ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-red" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!financial()?.fineTypeBreakdown?.length">
                  No fines assessed in selected period.
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Outstanding Arrears Aging Buckets</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of financial()?.agingBreakdown">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ (item.amount ?? 0) | lmsCurrency }} · {{ item.count }} fines ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-amber" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div class="chart-card">
            <h3>Collections by Payment Method</h3>
            <div class="distribution-list">
              <div class="dist-item" *ngFor="let item of financial()?.paymentMethodBreakdown">
                <div class="dist-header">
                  <span class="dist-name">{{ item.label }}</span>
                  <span class="dist-nums">{{ (item.amount ?? 0) | lmsCurrency }} · {{ item.count }} payments ({{ item.percentage }}%)</span>
                </div>
                <div class="progress-track">
                  <div class="progress-fill fill-emerald" [style.width.%]="item.percentage"></div>
                </div>
              </div>
              <div class="empty-state-sm" *ngIf="!financial()?.paymentMethodBreakdown?.length">
                No completed payment transactions in selected period.
              </div>
            </div>
          </div>
        </div>

        <!-- TAB 5: DIGITAL RESOURCES & EVENTS -->
        <div *ngIf="activeTab() === 'digital-events'" class="tab-pane">
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-label">Digital Repository Titles</div>
              <div class="kpi-val">{{ digitalEvents()?.totalDigitalTitles ?? 0 | number }}</div>
              <div class="kpi-desc">E-books, journals & media</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Digital Views & Streams</div>
              <div class="kpi-val">{{ digitalEvents()?.totalDigitalViews ?? 0 | number }}</div>
              <div class="kpi-desc">Online reader & media plays</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Digital Downloads</div>
              <div class="kpi-val text-green">{{ digitalEvents()?.totalDigitalDownloads | number }}</div>
              <div class="kpi-desc">Offline asset downloads</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Events & Registrations</div>
              <div class="kpi-val">{{ digitalEvents()?.totalEventRegistrations | number }}</div>
              <div class="kpi-desc">{{ digitalEvents()?.totalEventsCount ?? 0 }} events ({{ digitalEvents()?.upcomingEventsCount ?? 0 }} upcoming)</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Event Turnout Rate</div>
              <div class="kpi-val">{{ digitalEvents()?.eventAttendanceRate | number:'1.1-1' }}%</div>
              <div class="kpi-desc">{{ digitalEvents()?.totalEventAttendees | number }} actual attendees</div>
            </div>
            <div class="kpi-card">
              <div class="kpi-label">Reading Challenge Goal</div>
              <div class="kpi-val">{{ digitalEvents()?.readingProgramCompletions | number }} <small>/ {{ digitalEvents()?.readingProgramEnrollments | number }}</small></div>
              <div class="kpi-desc">{{ digitalEvents()?.readingProgramCompletionRate ?? 0 | number:'1.1-1' }}% completion rate</div>
            </div>
          </div>

          <!-- Monthly Digital Engagement -->
          <div class="chart-card">
            <h3>Monthly Digital Repository Engagement (Last 6 Months)</h3>
            <div class="chart-legend">
              <span class="legend-item"><span class="legend-box color-loans"></span> Views & Streams</span>
              <span class="legend-item"><span class="legend-box color-returns"></span> Downloads</span>
            </div>
            <div class="bar-chart-container" *ngIf="digitalEvents()?.monthlyDigitalUsage?.length">
              <div class="bar-group" *ngFor="let point of digitalEvents()!.monthlyDigitalUsage!">
                <div class="bars-wrapper">
                  <div class="bar bar-primary" [style.height.%]="getBarHeight(point.primaryValue, maxSeriesValue(digitalEvents()!.monthlyDigitalUsage!))" [title]="'Views: ' + point.primaryValue">
                    <span class="bar-tooltip">{{ point.primaryValue }}</span>
                  </div>
                  <div class="bar bar-secondary" [style.height.%]="getBarHeight(point.secondaryValue, maxSeriesValue(digitalEvents()!.monthlyDigitalUsage!))" [title]="'Downloads: ' + point.secondaryValue">
                    <span class="bar-tooltip">{{ point.secondaryValue }}</span>
                  </div>
                </div>
                <div class="bar-label">{{ point.period }}</div>
              </div>
            </div>
          </div>

          <div class="two-col-grid">
            <div class="chart-card">
              <h3>Digital Repository by Format</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of digitalEvents()?.digitalAccessByFormat">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} titles ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-cyan" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!digitalEvents()?.digitalAccessByFormat?.length">
                  No digital media assets recorded.
                </div>
              </div>
            </div>

            <div class="chart-card">
              <h3>Event Attendance by Category</h3>
              <div class="distribution-list">
                <div class="dist-item" *ngFor="let item of digitalEvents()?.eventAttendanceByCategory">
                  <div class="dist-header">
                    <span class="dist-name">{{ item.label }}</span>
                    <span class="dist-nums">{{ item.count }} attendees ({{ item.percentage }}%)</span>
                  </div>
                  <div class="progress-track">
                    <div class="progress-fill fill-indigo" [style.width.%]="item.percentage"></div>
                  </div>
                </div>
                <div class="empty-state-sm" *ngIf="!digitalEvents()?.eventAttendanceByCategory?.length">
                  No event attendance records found.
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .analytics-container {
      padding: 1.5rem;
      max-width: 1400px;
      margin: 0 auto;
    }

    .analytics-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-end;
      margin-bottom: 1.25rem;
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

    .header-filters {
      display: flex;
      gap: 0.75rem;
      align-items: flex-end;
      flex-wrap: wrap;
    }

    .preset-pills {
      display: inline-flex;
      background: #f1f5f9;
      padding: 0.2rem;
      border-radius: 0.45rem;
      border: 1px solid #e2e8f0;
      gap: 0.15rem;
    }

    .preset-btn {
      border: none;
      background: transparent;
      color: #475569;
      font-size: 0.78rem;
      font-weight: 600;
      padding: 0.4rem 0.65rem;
      border-radius: 0.35rem;
      cursor: pointer;
      transition: all 0.15s ease;
    }

    .preset-btn:hover {
      color: #0f172a;
      background: rgba(255, 255, 255, 0.7);
    }

    .preset-btn.active {
      background: #2563eb;
      color: #ffffff;
      box-shadow: 0 1px 2px rgba(37, 99, 235, 0.25);
    }

    .date-input-group {
      display: flex;
      flex-direction: column;
    }

    .date-input-group label {
      font-size: 0.75rem;
      font-weight: 600;
      color: #475569;
      margin-bottom: 0.25rem;
    }

    .date-input-group input {
      padding: 0.45rem 0.65rem;
      border: 1px solid #cbd5e1;
      border-radius: 0.375rem;
      font-size: 0.85rem;
      color: #1e293b;
      background: #ffffff;
    }

    .btn {
      padding: 0.55rem 1.15rem;
      border-radius: 0.375rem;
      font-weight: 600;
      font-size: 0.85rem;
      border: 1px solid transparent;
      cursor: pointer;
      display: inline-flex;
      align-items: center;
      gap: 0.4rem;
    }

    .btn-primary {
      background-color: #2563eb;
      color: #ffffff;
    }
    .btn-primary:hover:not(:disabled) {
      background-color: #1d4ed8;
    }

    .executive-pulse {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
      gap: 0.85rem;
      margin-bottom: 1.25rem;
    }

    .pulse-tile {
      display: flex;
      flex-direction: column;
      align-items: flex-start;
      text-align: left;
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      border: 1px solid #e2e8f0;
      border-left: 3px solid #2563eb;
      border-radius: 0.5rem;
      padding: 0.85rem 1rem;
      cursor: pointer;
      transition: transform 0.15s ease, box-shadow 0.15s ease, border-color 0.15s ease;
    }

    .pulse-tile:hover {
      transform: translateY(-1px);
      box-shadow: 0 4px 10px rgba(15, 23, 42, 0.06);
      border-color: #93c5fd;
    }

    .pulse-kicker {
      font-size: 0.7rem;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: #64748b;
      margin-bottom: 0.25rem;
    }

    .pulse-value {
      font-size: 1.35rem;
      font-weight: 800;
      color: #0f172a;
      line-height: 1.2;
    }

    .pulse-value small {
      font-size: 0.8rem;
      font-weight: 600;
      color: #64748b;
    }

    .pulse-sub {
      font-size: 0.75rem;
      color: #64748b;
      margin-top: 0.2rem;
    }

    .tabs-bar {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
      margin-bottom: 1.5rem;
      overflow-x: auto;
    }

    .tab-btn {
      padding: 0.75rem 1.25rem;
      border: none;
      background: none;
      font-size: 0.9rem;
      font-weight: 600;
      color: #64748b;
      cursor: pointer;
      border-bottom: 3px solid transparent;
      margin-bottom: -2px;
      transition: color 0.15s, border-color 0.15s;
      white-space: nowrap;
    }

    .tab-btn:hover {
      color: #1e293b;
    }

    .tab-btn.active {
      color: #2563eb;
      border-bottom-color: #2563eb;
    }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }

    .kpi-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 0.5rem;
      padding: 1.15rem 1.25rem;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }

    .kpi-label {
      font-size: 0.73rem;
      font-weight: 600;
      color: #64748b;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      margin-bottom: 0.35rem;
    }

    .kpi-val {
      font-size: 1.65rem;
      font-weight: 700;
      color: #0f172a;
      line-height: 1.2;
    }

    .kpi-val .unit, .kpi-val small {
      font-size: 0.95rem;
      font-weight: 500;
      color: #64748b;
    }

    .text-green { color: #16a34a !important; }
    .text-red { color: #dc2626 !important; }
    .text-amber { color: #d97706 !important; }

    .kpi-desc {
      font-size: 0.78rem;
      color: #64748b;
      margin-top: 0.35rem;
    }

    .chart-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 0.5rem;
      padding: 1.25rem;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      margin-bottom: 1.5rem;
    }

    .chart-card h3 {
      font-size: 1.05rem;
      font-weight: 700;
      color: #1e293b;
      margin: 0 0 1rem 0;
    }

    .chart-legend {
      display: flex;
      gap: 1.25rem;
      margin-bottom: 1rem;
      font-size: 0.825rem;
      color: #475569;
    }

    .legend-item {
      display: flex;
      align-items: center;
      gap: 0.4rem;
    }

    .legend-box {
      width: 12px;
      height: 12px;
      border-radius: 2px;
    }

    .color-loans { background-color: #2563eb; }
    .color-returns { background-color: #10b981; }
    .color-assessed { background-color: #ef4444; }
    .color-collected { background-color: #10b981; }

    .bar-chart-container {
      display: flex;
      align-items: flex-end;
      height: 225px;
      gap: 1rem;
      padding: 1.5rem 0.5rem 0 0.5rem;
      border-bottom: 1px solid #cbd5e1;
      overflow-x: auto;
    }

    .bar-group {
      display: flex;
      flex-direction: column;
      align-items: center;
      flex: 1;
      min-width: 52px;
      height: 100%;
    }

    .bars-wrapper {
      display: flex;
      align-items: flex-end;
      gap: 4px;
      height: 180px;
      width: 100%;
      justify-content: center;
    }

    .bar {
      width: 18px;
      border-radius: 3px 3px 0 0;
      position: relative;
      transition: height 0.3s ease;
      min-height: 4px;
    }

    .bar-primary { background-color: #2563eb; }
    .bar-secondary { background-color: #10b981; }
    .bar-assessed { background-color: #ef4444; }
    .bar-collected { background-color: #10b981; }

    .bar-tooltip {
      position: absolute;
      top: -20px;
      left: 50%;
      transform: translateX(-50%);
      font-size: 0.65rem;
      font-weight: 700;
      color: #475569;
      opacity: 0.9;
      white-space: nowrap;
    }

    .bar-label {
      font-size: 0.72rem;
      color: #64748b;
      margin-top: 0.5rem;
      white-space: nowrap;
    }

    .two-col-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
      gap: 1.5rem;
    }

    .distribution-list {
      display: flex;
      flex-direction: column;
      gap: 0.95rem;
    }

    .dist-item {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }

    .dist-header {
      display: flex;
      justify-content: space-between;
      font-size: 0.85rem;
      gap: 0.75rem;
    }

    .dist-name {
      font-weight: 600;
      color: #334155;
    }

    .dist-nums {
      color: #64748b;
      font-size: 0.8rem;
      white-space: nowrap;
    }

    .progress-track {
      height: 8px;
      background-color: #f1f5f9;
      border-radius: 9999px;
      overflow: hidden;
    }

    .progress-fill {
      height: 100%;
      border-radius: 9999px;
      transition: width 0.4s ease;
    }

    .fill-blue { background-color: #2563eb; }
    .fill-teal { background-color: #0d9488; }
    .fill-indigo { background-color: #6366f1; }
    .fill-purple { background-color: #9333ea; }
    .fill-amber { background-color: #d97706; }
    .fill-emerald { background-color: #059669; }
    .fill-red { background-color: #dc2626; }
    .fill-cyan { background-color: #0891b2; }

    .ranking-table-responsive {
      overflow-x: auto;
    }

    .ranking-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.85rem;
    }

    .ranking-table th {
      padding: 0.5rem 0.75rem;
      text-align: left;
      border-bottom: 1px solid #cbd5e1;
      color: #64748b;
      font-size: 0.75rem;
      text-transform: uppercase;
    }

    .ranking-table td {
      padding: 0.5rem 0.75rem;
      border-bottom: 1px solid #f1f5f9;
      color: #334155;
    }

    .sub-meta {
      font-size: 0.72rem;
      color: #94a3b8;
    }

    .rank-badge {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 22px;
      height: 22px;
      border-radius: 50%;
      font-size: 0.75rem;
      font-weight: 700;
      background: #e2e8f0;
      color: #475569;
    }

    .rank-gold { background: #fef08a; color: #854d0e; }
    .rank-silver { background: #e2e8f0; color: #334155; }
    .rank-bronze { background: #fed7aa; color: #9a3412; }

    .text-right { text-align: right; }
    .text-center { text-align: center; }
    .text-muted { color: #94a3b8; }
    .font-bold { font-weight: 700; }

    .loading-state {
      padding: 4rem;
      text-align: center;
      color: #64748b;
    }

    .spinner {
      width: 40px;
      height: 40px;
      border: 3px solid #cbd5e1;
      border-top-color: #2563eb;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
      margin: 0 auto 1rem auto;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    .empty-chart {
      padding: 2.5rem;
      text-align: center;
      color: #94a3b8;
      font-size: 0.875rem;
    }

    .empty-state-sm {
      padding: 1rem;
      text-align: center;
      color: #94a3b8;
      font-size: 0.825rem;
    }

    .alert {
      padding: 0.75rem 1rem;
      border-radius: 0.375rem;
      margin-bottom: 1.25rem;
      font-size: 0.875rem;
    }

    .alert-error {
      background: #fee2e2;
      border: 1px solid #fca5a5;
      color: #991b1b;
    }
  `]
})
export class AnalyticsDashboardComponent implements OnInit {
  private readonly analyticsService = inject(AnalyticsService);

  readonly activeTab = signal<AnalyticsTab>('circulation');
  readonly selectedPreset = signal<DatePreset>('30d');
  readonly analyticsData = signal<ComprehensiveAnalyticsDto | null>(null);
  readonly isLoading = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);

  fromDate = new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
  toDate = new Date().toISOString().slice(0, 10);

  ngOnInit(): void {
    this.loadAnalytics();
  }

  applyPreset(preset: Exclude<DatePreset, 'custom'>): void {
    const daysMap: Record<Exclude<DatePreset, 'custom'>, number> = {
      '7d': 7,
      '30d': 30,
      '90d': 90,
      '180d': 180,
      '365d': 365
    };
    const days = daysMap[preset];
    this.selectedPreset.set(preset);
    this.toDate = new Date().toISOString().slice(0, 10);
    this.fromDate = new Date(Date.now() - days * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
    this.loadAnalytics();
  }

  loadAnalytics(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const fromIso = this.fromDate ? new Date(this.fromDate).toISOString() : undefined;
    const toIso = this.toDate ? new Date(this.toDate + 'T23:59:59.999Z').toISOString() : undefined;

    this.analyticsService.getComprehensiveAnalytics(fromIso, toIso).subscribe({
      next: (data) => {
        this.analyticsData.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set('Failed to load analytics: ' + (err.error?.message || err.message));
        this.isLoading.set(false);
      }
    });
  }

  circulation(): CirculationAnalyticsDto | null {
    return this.analyticsData()?.circulation || null;
  }

  catalog(): CatalogAnalyticsDto | null {
    return this.analyticsData()?.catalog || null;
  }

  members(): MemberAnalyticsDto | null {
    return this.analyticsData()?.members || null;
  }

  financial(): FinancialAnalyticsDto | null {
    return this.analyticsData()?.financial || null;
  }

  digitalEvents(): DigitalAndEventsAnalyticsDto | null {
    return this.analyticsData()?.digitalAndEvents || null;
  }

  maxSeriesValue(points: TimeSeriesPointDto[]): number {
    let max = 1;
    for (const p of points) {
      if (p.primaryValue > max) max = p.primaryValue;
      if (p.secondaryValue > max) max = p.secondaryValue;
    }
    return max;
  }

  getBarHeight(value: number, max: number): number {
    if (!max || max <= 0 || value <= 0) return 4;
    const pct = Math.round((value / max) * 100);
    return Math.max(pct, 4);
  }

  getLoanStatusClass(status: string): string {
    const normalized = status.toLowerCase();
    if (normalized === 'returned') return 'fill-emerald';
    if (normalized === 'overdue' || normalized === 'lost') return 'fill-red';
    if (normalized === 'active') return 'fill-blue';
    return 'fill-amber';
  }

  getTitleCopyRatio(): string {
    const cat = this.catalog();
    if (!cat || !cat.totalUniqueTitles || cat.totalUniqueTitles === 0) return '1.0';
    return (cat.totalCopies / cat.totalUniqueTitles).toFixed(1);
  }
}
