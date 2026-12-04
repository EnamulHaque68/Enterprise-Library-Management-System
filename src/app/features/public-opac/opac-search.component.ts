import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PublicOpacService } from '../../core/services/public-opac.service';
import { OpacSeoService } from '../../core/services/opac-seo.service';
import {
  PublicBookSummary,
  PublicCategorySummary,
  PublicLibrarySummary,
  PublicCatalogSearchRequest
} from '../../core/models/public-opac.models';
import { PagedList } from '../../core/models/catalog.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';

@Component({
  selector: 'app-opac-search',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    LoadingSpinnerComponent,
    EmptyStateComponent
  ],
  template: `
    <div class="search-page">
      <!-- Top Search Controls -->
      <div class="search-header-panel">
        <div class="search-bar-row">
          <div class="search-input-wrapper">
            <span class="search-icon">🔍</span>
            <input
              type="text"
              [(ngModel)]="searchTerm"
              (keyup.enter)="executeSearch(1)"
              placeholder="Search books, authors, ISBN, or subjects..."
              class="main-search-input"
            />
            <button *ngIf="searchTerm" (click)="clearSearchTerm()" class="btn-clear" type="button">✕</button>
          </div>
          <button (click)="executeSearch(1)" class="btn-search-action">
            Search
          </button>
        </div>

        <div class="search-meta-row">
          <div class="results-count">
            <span *ngIf="!loading() && pagedResult()">
              Found <strong>{{ pagedResult()!.totalCount | number }}</strong> results
              <span *ngIf="searchTerm"> for "<strong>{{ searchTerm }}</strong>"</span>
            </span>
          </div>

          <div class="sort-selector">
            <label for="sortBySelect">Sort by:</label>
            <select id="sortBySelect" [(ngModel)]="sortBy" (change)="executeSearch(1)" class="sort-select">
              <option value="Relevance">Relevance</option>
              <option value="TitleAsc">Title (A - Z)</option>
              <option value="TitleDesc">Title (Z - A)</option>
              <option value="YearDesc">Year (Newest First)</option>
              <option value="YearAsc">Year (Oldest First)</option>
              <option value="AuthorAsc">Author (A - Z)</option>
            </select>
          </div>
        </div>
      </div>

      <!-- Main Layout: Filters Sidebar + Results -->
      <div class="search-layout">
        <!-- Sidebar Filters -->
        <aside class="filters-sidebar">
          <div class="sidebar-header">
            <h3>Filters</h3>
            <button (click)="resetFilters()" class="btn-reset-filters">Reset All</button>
          </div>

          <!-- Availability Filter -->
          <div class="filter-group">
            <h4 class="filter-title">Availability</h4>
            <label class="checkbox-label">
              <input
                type="checkbox"
                [(ngModel)]="availableOnly"
                (change)="executeSearch(1)"
              />
              <span>Available Copies Only</span>
            </label>
          </div>

          <!-- Category Filter -->
          <div class="filter-group" *ngIf="categories().length > 0">
            <h4 class="filter-title">Category</h4>
            <select [(ngModel)]="selectedCategoryId" (change)="executeSearch(1)" class="filter-select">
              <option [ngValue]="null">All Categories</option>
              <option *ngFor="let cat of categories()" [ngValue]="cat.id">
                {{ cat.name }} ({{ cat.bookCount }})
              </option>
            </select>
          </div>

          <!-- Language Filter -->
          <div class="filter-group">
            <h4 class="filter-title">Language</h4>
            <select [(ngModel)]="selectedLanguage" (change)="executeSearch(1)" class="filter-select">
              <option value="">All Languages</option>
              <option value="English">English</option>
              <option value="Spanish">Spanish</option>
              <option value="French">French</option>
              <option value="German">German</option>
              <option value="Bengali">Bengali</option>
              <option value="Arabic">Arabic</option>
            </select>
          </div>

          <!-- Publication Year Range -->
          <div class="filter-group">
            <h4 class="filter-title">Publication Year</h4>
            <div class="year-inputs">
              <input
                type="number"
                [(ngModel)]="yearFrom"
                (change)="executeSearch(1)"
                placeholder="From"
                class="year-input"
              />
              <span>—</span>
              <input
                type="number"
                [(ngModel)]="yearTo"
                (change)="executeSearch(1)"
                placeholder="To"
                class="year-input"
              />
            </div>
          </div>
        </aside>

        <!-- Results Content -->
        <main class="results-main">
          <!-- Loading State -->
          <div *ngIf="loading()" class="loading-box">
            <app-loading-spinner size="lg"></app-loading-spinner>
            <p class="text-muted mt-2">Searching the catalog...</p>
          </div>

          <!-- Results List -->
          <div *ngIf="!loading() && pagedResult() && pagedResult()!.items.length > 0" class="results-list">
            <article *ngFor="let book of pagedResult()!.items" class="book-result-card">
              <div class="result-cover" [routerLink]="['/opac/books', book.id]">
                <img *ngIf="book.coverImageUrl" [src]="book.coverImageUrl" [alt]="book.title" loading="lazy" />
                <div *ngIf="!book.coverImageUrl" class="cover-fallback">
                  <span>📖</span>
                </div>
              </div>

              <div class="result-details">
                <div class="result-top">
                  <div class="category-pill">{{ book.categoryName || 'General Collection' }}</div>
                  <span
                    class="availability-badge"
                    [ngClass]="book.availableCopies > 0 ? 'badge-available' : 'badge-onloan'"
                  >
                    {{ book.availableCopies > 0 ? (book.availableCopies + ' of ' + book.totalCopies + ' Available') : 'All ' + book.totalCopies + ' On Loan' }}
                  </span>
                </div>

                <h3 class="result-title">
                  <a [routerLink]="['/opac/books', book.id]">{{ book.title }}</a>
                </h3>

                <p class="result-subtitle" *ngIf="book.subtitle">{{ book.subtitle }}</p>

                <p class="result-authors" *ngIf="book.authors.length > 0">
                  <span class="meta-label">Authors:</span>
                  <span *ngFor="let a of book.authors; let last = last">
                    <a [routerLink]="['/opac/authors', a.authorId]" class="author-link">{{ a.authorName }}</a>
                    <span *ngIf="!last">, </span>
                  </span>
                </p>

                <div class="result-metadata-grid">
                  <div class="meta-col" *ngIf="book.publisherName">
                    <span class="meta-label">Publisher:</span>
                    <span>{{ book.publisherName }}</span>
                  </div>
                  <div class="meta-col" *ngIf="book.publicationYear">
                    <span class="meta-label">Year:</span>
                    <span>{{ book.publicationYear }}</span>
                  </div>
                  <div class="meta-col" *ngIf="book.isbn13 || book.isbn10">
                    <span class="meta-label">ISBN:</span>
                    <span>{{ book.isbn13 || book.isbn10 }}</span>
                  </div>
                  <div class="meta-col" *ngIf="book.classificationCode || book.classificationNumber">
                    <span class="meta-label">Call No:</span>
                    <span>{{ book.classificationCode }} {{ book.classificationNumber }}</span>
                  </div>
                </div>

                <div class="result-actions">
                  <a [routerLink]="['/opac/books', book.id]" class="btn-view-details">
                    View Details & Branch Copies →
                  </a>
                </div>
              </div>
            </article>

            <!-- Pagination -->
            <div class="pagination-bar" *ngIf="pagedResult()!.totalPages > 1">
              <button
                [disabled]="!pagedResult()!.hasPreviousPage"
                (click)="goToPage(currentPage - 1)"
                class="btn-page"
              >
                ← Previous
              </button>

              <span class="page-info">
                Page {{ pagedResult()!.pageNumber }} of {{ pagedResult()!.totalPages }}
              </span>

              <button
                [disabled]="!pagedResult()!.hasNextPage"
                (click)="goToPage(currentPage + 1)"
                class="btn-page"
              >
                Next →
              </button>
            </div>
          </div>

          <!-- Empty State -->
          <div *ngIf="!loading() && (!pagedResult() || pagedResult()!.items.length === 0)" class="empty-results">
            <app-empty-state
              title="No Books Found"
              description="We couldn't find any catalog entries matching your search criteria. Try using broader keywords or clearing filters."
            ></app-empty-state>
            <div class="empty-suggestions">
              <strong>Tips for better search results:</strong>
              <ul>
                <li>Check for spelling errors in book titles or author names.</li>
                <li>Try searching by a single keyword instead of a complete phrase.</li>
                <li>Uncheck "Available Copies Only" to view items that may currently be checked out.</li>
                <li>Clear category or year filters to broaden your discovery.</li>
              </ul>
              <button (click)="resetFilters()" class="btn-clear-filters">Clear All Filters</button>
            </div>
          </div>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .search-page {
      display: flex;
      flex-direction: column;
      gap: var(--space-6);
    }
    .search-header-panel {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-6);
    }
    .search-bar-row {
      display: flex;
      gap: var(--space-3);
      margin-bottom: var(--space-4);
    }
    .search-input-wrapper {
      position: relative;
      flex: 1;
      display: flex;
      align-items: center;
    }
    .search-icon {
      position: absolute;
      left: var(--space-3);
      font-size: 1.1rem;
      color: #94a3b8;
    }
    .main-search-input {
      width: 100%;
      padding: var(--space-3) var(--space-8) var(--space-3) var(--space-8);
      font-size: var(--font-size-md);
      border: 1px solid var(--color-border, #cbd5e1);
      border-radius: var(--radius-md);
      outline: none;
      transition: border-color 0.2s;
    }
    .main-search-input:focus {
      border-color: var(--color-primary, #2563eb);
      box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.1);
    }
    .btn-clear {
      position: absolute;
      right: var(--space-3);
      background: none;
      border: none;
      color: #94a3b8;
      cursor: pointer;
      font-size: 1rem;
    }
    .btn-search-action {
      background: var(--color-primary, #2563eb);
      color: #ffffff;
      border: none;
      padding: 0 var(--space-6);
      border-radius: var(--radius-md);
      font-weight: 600;
      cursor: pointer;
      font-size: var(--font-size-sm);
    }
    .btn-search-action:hover {
      background: var(--color-primary-hover, #1d4ed8);
    }
    .search-meta-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
      border-top: 1px solid var(--color-border, #e2e8f0);
      padding-top: var(--space-3);
    }
    .sort-selector {
      display: flex;
      align-items: center;
      gap: var(--space-2);
    }
    .sort-select {
      border: 1px solid var(--color-border, #cbd5e1);
      border-radius: var(--radius-sm);
      padding: var(--space-1) var(--space-3);
      font-size: var(--font-size-sm);
      color: var(--color-text-main, #0f172a);
    }
    .search-layout {
      display: grid;
      grid-template-columns: 260px 1fr;
      gap: var(--space-6);
    }
    @media (max-width: 768px) {
      .search-layout {
        grid-template-columns: 1fr;
      }
    }
    .filters-sidebar {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-5);
      height: fit-content;
      display: flex;
      flex-direction: column;
      gap: var(--space-5);
    }
    .sidebar-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 1px solid var(--color-border, #e2e8f0);
      padding-bottom: var(--space-3);
    }
    .sidebar-header h3 {
      font-size: var(--font-size-md);
      font-weight: 700;
      margin: 0;
    }
    .btn-reset-filters {
      background: none;
      border: none;
      color: var(--color-primary, #2563eb);
      font-size: var(--font-size-xs);
      cursor: pointer;
      font-weight: 600;
    }
    .btn-reset-filters:hover {
      text-decoration: underline;
    }
    .filter-group {
      display: flex;
      flex-direction: column;
      gap: var(--space-2);
    }
    .filter-title {
      font-size: var(--font-size-xs);
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: var(--color-text-muted, #64748b);
      margin: 0;
    }
    .checkbox-label {
      display: flex;
      align-items: center;
      gap: var(--space-2);
      font-size: var(--font-size-sm);
      color: var(--color-text-main, #0f172a);
      cursor: pointer;
    }
    .filter-select {
      width: 100%;
      border: 1px solid var(--color-border, #cbd5e1);
      border-radius: var(--radius-sm);
      padding: var(--space-2);
      font-size: var(--font-size-sm);
    }
    .year-inputs {
      display: flex;
      align-items: center;
      gap: var(--space-2);
    }
    .year-input {
      width: 100%;
      border: 1px solid var(--color-border, #cbd5e1);
      border-radius: var(--radius-sm);
      padding: var(--space-2);
      font-size: var(--font-size-sm);
    }
    .results-main {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .loading-box {
      text-align: center;
      padding: var(--space-12) 0;
      background: var(--color-bg-surface, #ffffff);
      border-radius: var(--radius-lg);
      border: 1px solid var(--color-border, #e2e8f0);
    }
    .results-list {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .book-result-card {
      display: flex;
      gap: var(--space-5);
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-5);
      transition: border-color 0.2s, box-shadow 0.2s;
    }
    .book-result-card:hover {
      border-color: var(--color-primary, #2563eb);
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
    }
    .result-cover {
      width: 120px;
      height: 160px;
      flex-shrink: 0;
      background: #f1f5f9;
      border-radius: var(--radius-md);
      overflow: hidden;
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .result-cover img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    .cover-fallback {
      font-size: 2.5rem;
      color: #94a3b8;
    }
    .result-details {
      flex: 1;
      display: flex;
      flex-direction: column;
    }
    .result-top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: var(--space-2);
    }
    .category-pill {
      font-size: 11px;
      font-weight: 700;
      color: var(--color-primary, #2563eb);
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }
    .availability-badge {
      font-size: 11px;
      font-weight: 700;
      padding: 2px 8px;
      border-radius: var(--radius-full);
    }
    .badge-available {
      background: #dcfce7;
      color: #166534;
    }
    .badge-onloan {
      background: #fee2e2;
      color: #991b1b;
    }
    .result-title {
      font-size: 1.15rem;
      font-weight: 700;
      margin: 0 0 var(--space-1);
    }
    .result-title a {
      color: var(--color-text-main, #0f172a);
      text-decoration: none;
    }
    .result-title a:hover {
      color: var(--color-primary, #2563eb);
    }
    .result-subtitle {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
      margin: 0 0 var(--space-2);
    }
    .result-authors {
      font-size: var(--font-size-sm);
      margin: 0 0 var(--space-3);
    }
    .author-link {
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .author-link:hover {
      text-decoration: underline;
    }
    .result-metadata-grid {
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-4);
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
      margin-bottom: var(--space-4);
    }
    .meta-col {
      display: flex;
      gap: var(--space-1);
    }
    .meta-label {
      font-weight: 600;
      color: #475569;
    }
    .result-actions {
      margin-top: auto;
    }
    .btn-view-details {
      display: inline-block;
      font-size: var(--font-size-sm);
      font-weight: 600;
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .btn-view-details:hover {
      text-decoration: underline;
    }
    .pagination-bar {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: var(--space-4);
      margin-top: var(--space-6);
      padding: var(--space-4) 0;
    }
    .btn-page {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #cbd5e1);
      padding: var(--space-2) var(--space-4);
      border-radius: var(--radius-md);
      font-size: var(--font-size-sm);
      font-weight: 600;
      cursor: pointer;
    }
    .btn-page:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }
    .page-info {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
    }
    .empty-results {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-8);
      text-align: center;
    }
    .empty-suggestions {
      max-width: 500px;
      margin: var(--space-6) auto 0;
      text-align: left;
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
    }
    .empty-suggestions ul {
      margin-top: var(--space-2);
      padding-left: var(--space-4);
    }
    .empty-suggestions li {
      margin-bottom: var(--space-1);
    }
    .btn-clear-filters {
      margin-top: var(--space-4);
      background: var(--color-primary, #2563eb);
      color: #ffffff;
      border: none;
      padding: var(--space-2) var(--space-4);
      border-radius: var(--radius-md);
      font-size: var(--font-size-sm);
      cursor: pointer;
    }
  `]
})
export class OpacSearchComponent implements OnInit {
  searchTerm = '';
  sortBy = 'Relevance';
  availableOnly: boolean | null = null;
  selectedCategoryId: string | null = null;
  selectedLanguage = '';
  yearFrom: number | null = null;
  yearTo: number | null = null;
  currentPage = 1;
  pageSize = 20;

  loading = signal<boolean>(false);
  pagedResult = signal<PagedList<PublicBookSummary> | null>(null);
  categories = signal<PublicCategorySummary[]>([]);

  constructor(
    private opacService: PublicOpacService,
    private seoService: OpacSeoService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Load categories for filter facet
    this.opacService.getCategories().subscribe({
      next: cats => this.categories.set(cats),
      error: () => {}
    });

    // Parse initial query params from URL
    this.route.queryParams.subscribe(params => {
      this.searchTerm = params['searchTerm'] || '';
      this.selectedCategoryId = params['categoryId'] || null;
      this.availableOnly = params['availableOnly'] === 'true' ? true : null;
      this.sortBy = params['sortBy'] || 'Relevance';
      this.selectedLanguage = params['language'] || '';
      this.yearFrom = params['yearFrom'] ? +params['yearFrom'] : null;
      this.yearTo = params['yearTo'] ? +params['yearTo'] : null;
      this.currentPage = params['pageNumber'] ? +params['pageNumber'] : 1;

      this.fetchResults();
    });
  }

  fetchResults(): void {
    this.loading.set(true);

    const titleText = this.searchTerm ? `Search: "${this.searchTerm}"` : 'Catalog Search';
    this.seoService.updateSeo({
      title: titleText,
      description: `Explore catalog search results for "${this.searchTerm}". Filter by category, language, and real-time availability.`
    });

    const req: PublicCatalogSearchRequest = {
      searchTerm: this.searchTerm || undefined,
      categoryId: this.selectedCategoryId || undefined,
      availableOnly: this.availableOnly ?? undefined,
      language: this.selectedLanguage || undefined,
      yearFrom: this.yearFrom ?? undefined,
      yearTo: this.yearTo ?? undefined,
      sortBy: this.sortBy,
      pageNumber: this.currentPage,
      pageSize: this.pageSize
    };

    this.opacService.search(req).subscribe({
      next: res => {
        this.pagedResult.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  executeSearch(page = 1): void {
    this.currentPage = page;
    const qp: Record<string, string | number | boolean | null> = {
      searchTerm: this.searchTerm || null,
      categoryId: this.selectedCategoryId,
      availableOnly: this.availableOnly ? true : null,
      language: this.selectedLanguage || null,
      yearFrom: this.yearFrom,
      yearTo: this.yearTo,
      sortBy: this.sortBy,
      pageNumber: this.currentPage > 1 ? this.currentPage : null
    };

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: qp,
      queryParamsHandling: 'merge'
    });
  }

  goToPage(page: number): void {
    this.executeSearch(page);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  clearSearchTerm(): void {
    this.searchTerm = '';
    this.executeSearch(1);
  }

  resetFilters(): void {
    this.searchTerm = '';
    this.selectedCategoryId = null;
    this.availableOnly = null;
    this.selectedLanguage = '';
    this.yearFrom = null;
    this.yearTo = null;
    this.sortBy = 'Relevance';
    this.executeSearch(1);
  }
}
