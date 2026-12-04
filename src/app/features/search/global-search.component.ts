import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { SearchService } from '../../core/services/search.service';
import {
  GlobalSearchRequest,
  AdvancedSearchRequest,
  GlobalSearchResultDto,
  SearchResultItemDto
} from '../../core/models/search.models';

@Component({
  selector: 'app-global-search',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="search-container">
      <!-- Search Header -->
      <div class="search-header">
        <h1>Global System Search</h1>
        <p>Discover books, authors, copies, barcodes, members, events, and digital media across your library catalog.</p>

        <!-- Search Omnibox -->
        <div class="search-box">
          <span class="search-icon">🔍</span>
          <input
            type="text"
            [(ngModel)]="query"
            (keyup.enter)="onSearch()"
            placeholder="Search by title, author, ISBN, barcode, accession number, member name..."
            autofocus />
          <button class="btn btn-primary" (click)="onSearch()" [disabled]="isLoading()">
            {{ isLoading() ? 'Searching...' : 'Search' }}
          </button>
          <button class="btn btn-secondary" (click)="toggleAdvanced()">
            {{ showAdvanced() ? 'Hide Filters' : 'Advanced Filters' }}
          </button>
        </div>

        <!-- Entity Category Filter Pills -->
        <div class="category-pills">
          <button
            class="pill"
            [class.active]="selectedType() === 'All'"
            (click)="selectCategory('All')">
            All
            <span class="badge" *ngIf="result()?.totalMatches !== undefined">{{ result()?.totalMatches }}</span>
          </button>
          <button
            *ngFor="let cat of availableCategories"
            class="pill"
            [class.active]="selectedType() === cat"
            (click)="selectCategory(cat)">
            {{ cat }}
            <span class="badge" *ngIf="getFacetCount(cat) > 0">{{ getFacetCount(cat) }}</span>
          </button>
        </div>
      </div>

      <!-- Advanced Filters Drawer -->
      <div class="advanced-panel" *ngIf="showAdvanced()">
        <h3>Advanced Catalog Filters</h3>
        <div class="filter-grid">
          <div class="form-group">
            <label>Book Title</label>
            <input type="text" [(ngModel)]="advTitle" placeholder="e.g. Clean Architecture" />
          </div>
          <div class="form-group">
            <label>Author Name</label>
            <input type="text" [(ngModel)]="advAuthor" placeholder="e.g. Robert Martin" />
          </div>
          <div class="form-group">
            <label>ISBN (10 or 13)</label>
            <input type="text" [(ngModel)]="advIsbn" placeholder="e.g. 978-0132350884" />
          </div>
          <div class="form-group">
            <label>Category</label>
            <input type="text" [(ngModel)]="advCategory" placeholder="e.g. Computer Science" />
          </div>
          <div class="form-group">
            <label>Publisher</label>
            <input type="text" [(ngModel)]="advPublisher" placeholder="e.g. Pearson" />
          </div>
          <div class="form-group">
            <label>Publication Year From</label>
            <input type="number" [(ngModel)]="advYearFrom" placeholder="2000" />
          </div>
          <div class="form-group">
            <label>Publication Year To</label>
            <input type="number" [(ngModel)]="advYearTo" placeholder="2026" />
          </div>
        </div>
        <div class="panel-actions">
          <button class="btn btn-primary" (click)="onAdvancedSearch()">Apply Filters</button>
          <button class="btn btn-outline" (click)="resetFilters()">Reset</button>
        </div>
      </div>

      <!-- Loading State -->
      <div class="loading-state" *ngIf="isLoading()">
        <div class="spinner"></div>
        <p>Scanning index across library records...</p>
      </div>

      <!-- Empty State -->
      <div class="empty-state" *ngIf="!isLoading() && hasSearched() && (result()?.results?.length ?? 0) === 0">
        <div class="empty-icon">📂</div>
        <h3>No matching library records found</h3>
        <p>Try searching with broader terms or check spelling for "{{ query }}".</p>
      </div>

      <!-- Initial State (Before searching) -->
      <div class="initial-state" *ngIf="!isLoading() && !hasSearched()">
        <div class="hint-card">
          <h4>Search Tips:</h4>
          <ul>
            <li><strong>Books:</strong> Enter full or partial titles, descriptions, or standard ISBN-10/13 formats.</li>
            <li><strong>Barcodes & Copies:</strong> Scan physical barcode labels or type accession identifiers directly.</li>
            <li><strong>Members:</strong> Search authorized staff accounts by patron name, membership number, or email.</li>
            <li><strong>Digital Library:</strong> Find electronic manuscripts, audiobooks, and PDF research papers.</li>
          </ul>
        </div>
      </div>

      <!-- Search Results Grid -->
      <div class="results-container" *ngIf="!isLoading() && (result()?.results?.length ?? 0) > 0">
        <div class="results-stats">
          <span>Found <strong>{{ result()?.totalMatches }}</strong> match(es) for "<em>{{ result()?.query }}</em>"</span>
          <span class="page-info">Page {{ result()?.pageNumber }} of {{ result()?.totalPages }}</span>
        </div>

        <div class="results-list">
          <div class="result-card" *ngFor="let item of result()?.results">
            <div class="card-header">
              <span class="type-tag" [ngClass]="item.entityType.toLowerCase()">{{ item.entityType }}</span>
              <span class="status-pill" *ngIf="item.badge">{{ item.badge }}</span>
            </div>

            <h3 class="card-title">{{ item.title }}</h3>
            <p class="card-subtitle" *ngIf="item.subtitle">{{ item.subtitle }}</p>
            <p class="card-description" *ngIf="item.description">{{ item.description }}</p>

            <div class="metadata-tags" *ngIf="item.metadata">
              <span class="meta-tag" *ngFor="let entry of item.metadata | keyvalue">
                <strong>{{ entry.key }}:</strong> {{ entry.value }}
              </span>
            </div>

            <div class="card-footer">
              <a [routerLink]="item.targetUrl" class="btn btn-sm btn-outline">View Details →</a>
            </div>
          </div>
        </div>

        <!-- Pagination Controls -->
        <div class="pagination" *ngIf="(result()?.totalPages ?? 0) > 1">
          <button
            class="btn btn-sm"
            [disabled]="!result()?.hasPreviousPage"
            (click)="goToPage(currentPage - 1)">
            Previous
          </button>
          <span>Page {{ result()?.pageNumber }} of {{ result()?.totalPages }}</span>
          <button
            class="btn btn-sm"
            [disabled]="!result()?.hasNextPage"
            (click)="goToPage(currentPage + 1)">
            Next
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .search-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 1.5rem;
    }
    .search-header {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 12px;
      padding: 2rem;
      margin-bottom: 1.5rem;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }
    .search-header h1 {
      margin: 0 0 0.5rem 0;
      font-size: 1.75rem;
      color: #1e293b;
    }
    .search-header p {
      color: #64748b;
      margin: 0 0 1.5rem 0;
    }
    .search-box {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      background: #f8fafc;
      border: 2px solid #cbd5e1;
      border-radius: 8px;
      padding: 0.5rem 0.75rem;
      margin-bottom: 1.25rem;
    }
    .search-box:focus-within {
      border-color: #3b82f6;
      background: #ffffff;
    }
    .search-icon {
      font-size: 1.25rem;
    }
    .search-box input {
      flex: 1;
      border: none;
      outline: none;
      font-size: 1rem;
      background: transparent;
    }
    .category-pills {
      display: flex;
      flex-wrap: wrap;
      gap: 0.5rem;
    }
    .pill {
      background: #f1f5f9;
      border: 1px solid #cbd5e1;
      border-radius: 20px;
      padding: 0.35rem 0.85rem;
      font-size: 0.875rem;
      cursor: pointer;
      display: flex;
      align-items: center;
      gap: 0.35rem;
      transition: all 0.2s ease;
    }
    .pill:hover {
      background: #e2e8f0;
    }
    .pill.active {
      background: #2563eb;
      color: #ffffff;
      border-color: #2563eb;
    }
    .pill .badge {
      background: rgba(0,0,0,0.1);
      padding: 0.1rem 0.4rem;
      border-radius: 10px;
      font-size: 0.75rem;
    }
    .pill.active .badge {
      background: rgba(255,255,255,0.25);
      color: #ffffff;
    }
    .advanced-panel {
      background: #ffffff;
      border: 1px solid #cbd5e1;
      border-radius: 8px;
      padding: 1.5rem;
      margin-bottom: 1.5rem;
    }
    .filter-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
      gap: 1rem;
      margin-bottom: 1rem;
    }
    .form-group label {
      display: block;
      font-size: 0.8rem;
      font-weight: 600;
      color: #475569;
      margin-bottom: 0.25rem;
    }
    .form-group input {
      width: 100%;
      padding: 0.45rem 0.65rem;
      border: 1px solid #cbd5e1;
      border-radius: 6px;
      font-size: 0.875rem;
      box-sizing: border-box;
    }
    .panel-actions {
      display: flex;
      gap: 0.5rem;
      justify-content: flex-end;
    }
    .results-stats {
      display: flex;
      justify-content: space-between;
      color: #64748b;
      margin-bottom: 1rem;
      font-size: 0.9rem;
    }
    .results-list {
      display: grid;
      gap: 1rem;
    }
    .result-card {
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      padding: 1.25rem;
      transition: box-shadow 0.2s ease;
    }
    .result-card:hover {
      box-shadow: 0 4px 6px rgba(0,0,0,0.05);
    }
    .card-header {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.5rem;
    }
    .type-tag {
      font-size: 0.75rem;
      font-weight: 700;
      text-transform: uppercase;
      padding: 0.2rem 0.5rem;
      border-radius: 4px;
      background: #e2e8f0;
      color: #475569;
    }
    .type-tag.book { background: #dbeafe; color: #1e40af; }
    .type-tag.author { background: #fef3c7; color: #92400e; }
    .type-tag.member { background: #dcfce7; color: #166534; }
    .type-tag.copy { background: #f3e8ff; color: #6b21a8; }
    .type-tag.event { background: #fee2e2; color: #991b1b; }
    .type-tag.digital { background: #e0f2fe; color: #0369a1; }
    .status-pill {
      font-size: 0.75rem;
      padding: 0.2rem 0.5rem;
      border-radius: 12px;
      background: #f1f5f9;
      color: #64748b;
    }
    .card-title {
      margin: 0 0 0.25rem 0;
      font-size: 1.15rem;
      color: #0f172a;
    }
    .card-subtitle {
      margin: 0 0 0.5rem 0;
      font-size: 0.875rem;
      color: #64748b;
    }
    .card-description {
      margin: 0 0 0.75rem 0;
      font-size: 0.875rem;
      color: #334155;
    }
    .metadata-tags {
      display: flex;
      flex-wrap: wrap;
      gap: 0.5rem;
      margin-bottom: 0.75rem;
    }
    .meta-tag {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      padding: 0.15rem 0.45rem;
      border-radius: 4px;
      font-size: 0.75rem;
      color: #64748b;
    }
    .card-footer {
      display: flex;
      justify-content: flex-end;
    }
    .loading-state, .empty-state, .initial-state {
      text-align: center;
      padding: 3rem 1rem;
      background: #ffffff;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
    }
    .spinner {
      border: 4px solid #f3f3f3;
      border-top: 4px solid #3498db;
      border-radius: 50%;
      width: 40px;
      height: 40px;
      animation: spin 1s linear infinite;
      margin: 0 auto 1rem auto;
    }
    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }
    .hint-card {
      max-width: 600px;
      margin: 0 auto;
      text-align: left;
      background: #f8fafc;
      padding: 1.5rem;
      border-radius: 8px;
      border-left: 4px solid #3b82f6;
    }
    .hint-card h4 { margin-top: 0; }
    .hint-card ul { padding-left: 1.25rem; }
    .btn {
      padding: 0.45rem 1rem;
      border-radius: 6px;
      font-size: 0.875rem;
      font-weight: 500;
      cursor: pointer;
      border: 1px solid transparent;
    }
    .btn-primary { background: #2563eb; color: #ffffff; }
    .btn-secondary { background: #f1f5f9; color: #334155; border-color: #cbd5e1; }
    .btn-outline { background: transparent; border-color: #cbd5e1; color: #2563eb; }
    .btn-sm { padding: 0.25rem 0.65rem; font-size: 0.75rem; }
    .pagination {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: 1rem;
      margin-top: 1.5rem;
    }
  `]
})
export class GlobalSearchComponent implements OnInit {
  private readonly searchService = inject(SearchService);
  private readonly router = inject(Router);

  query = '';
  selectedType = signal<string>('All');
  isLoading = signal<boolean>(false);
  hasSearched = signal<boolean>(false);
  showAdvanced = signal<boolean>(false);
  result = signal<GlobalSearchResultDto | null>(null);
  currentPage = 1;

  availableCategories = ['Books', 'Authors', 'Copies', 'Members', 'Events', 'Digital'];

  // Advanced fields
  advTitle = '';
  advAuthor = '';
  advIsbn = '';
  advCategory = '';
  advPublisher = '';
  advYearFrom: number | undefined;
  advYearTo: number | undefined;

  ngOnInit(): void {}

  onSearch(): void {
    if (!this.query.trim()) return;
    this.currentPage = 1;
    this.executeSearch();
  }

  selectCategory(cat: string): void {
    this.selectedType.set(cat);
    if (this.hasSearched()) {
      this.currentPage = 1;
      this.executeSearch();
    }
  }

  toggleAdvanced(): void {
    this.showAdvanced.update(v => !v);
  }

  onAdvancedSearch(): void {
    this.isLoading.set(true);
    this.hasSearched.set(true);

    const req: AdvancedSearchRequest = {
      title: this.advTitle || undefined,
      author: this.advAuthor || undefined,
      isbn: this.advIsbn || undefined,
      category: this.advCategory || undefined,
      publisher: this.advPublisher || undefined,
      yearFrom: this.advYearFrom,
      yearTo: this.advYearTo,
      pageNumber: this.currentPage,
      pageSize: 20
    };

    this.searchService.advancedSearch(req).subscribe({
      next: (res) => {
        this.result.set(res);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  resetFilters(): void {
    this.advTitle = '';
    this.advAuthor = '';
    this.advIsbn = '';
    this.advCategory = '';
    this.advPublisher = '';
    this.advYearFrom = undefined;
    this.advYearTo = undefined;
  }

  goToPage(page: number): void {
    this.currentPage = page;
    this.executeSearch();
  }

  getFacetCount(cat: string): number {
    return this.result()?.facetCounts?.[cat] ?? 0;
  }

  private executeSearch(): void {
    this.isLoading.set(true);
    this.hasSearched.set(true);

    const req: GlobalSearchRequest = {
      query: this.query,
      entityType: this.selectedType() === 'All' ? undefined : this.selectedType(),
      pageNumber: this.currentPage,
      pageSize: 20
    };

    this.searchService.search(req).subscribe({
      next: (res) => {
        this.result.set(res);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }
}
