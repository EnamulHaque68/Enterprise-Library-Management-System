import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PublicOpacService } from '../../core/services/public-opac.service';
import { OpacSeoService } from '../../core/services/opac-seo.service';
import { PublicCatalogHome, PublicBookSummary, PublicCategorySummary, PublicLibrarySummary } from '../../core/models/public-opac.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-opac-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    LoadingSpinnerComponent
  ],
  template: `
    <div class="opac-home">
      <!-- Hero Section -->
      <section class="hero-banner">
        <div class="hero-content">
          <div class="hero-badge">🏛️ {{ homeData()?.tenantName || 'Public Library OPAC' }}</div>
          <h1 class="hero-title">Discover Books, Research & Media</h1>
          <p class="hero-subtitle">
            Explore thousands of physical and digital resources. Check real-time branch availability and find your next read.
          </p>

          <!-- Search Box -->
          <div class="hero-search-wrapper">
            <form (ngSubmit)="onSearch()" class="search-form">
              <div class="search-input-group">
                <span class="search-icon">🔍</span>
                <input
                  type="text"
                  [(ngModel)]="searchQuery"
                  name="searchQuery"
                  placeholder="Search by title, author, ISBN, publisher, or subject..."
                  class="search-input"
                  autofocus
                />
                <button type="submit" class="btn-search">
                  Search Catalog
                </button>
              </div>
            </form>
            <div class="quick-links">
              <span class="quick-links-label">Popular Searches:</span>
              <a routerLink="/opac/search" [queryParams]="{searchTerm: 'Computer Science'}">Computer Science</a>
              <a routerLink="/opac/search" [queryParams]="{searchTerm: 'Algorithms'}">Algorithms</a>
              <a routerLink="/opac/search" [queryParams]="{searchTerm: 'Architecture'}">Architecture</a>
              <a routerLink="/opac/search" [queryParams]="{availableOnly: true}">Available Now</a>
            </div>
          </div>

          <!-- Stats Bar -->
          <div class="hero-stats" *ngIf="homeData()">
            <div class="stat-item">
              <span class="stat-number">{{ homeData()!.totalPublishedBooks | number }}</span>
              <span class="stat-label">Published Books</span>
            </div>
            <div class="stat-divider"></div>
            <div class="stat-item">
              <span class="stat-number">{{ homeData()!.totalAvailableCopies | number }}</span>
              <span class="stat-label">Copies Available</span>
            </div>
            <div class="stat-divider"></div>
            <div class="stat-item">
              <span class="stat-number">{{ homeData()!.libraries.length }}</span>
              <span class="stat-label">Partner Libraries</span>
            </div>
          </div>
        </div>
      </section>

      <!-- Loading State -->
      <div *ngIf="loading()" class="loading-container">
        <app-loading-spinner size="lg"></app-loading-spinner>
        <p class="text-muted mt-2">Loading catalog discovery...</p>
      </div>

      <div *ngIf="!loading() && homeData()" class="catalog-sections">
        <!-- Featured Books -->
        <section class="section" *ngIf="homeData()!.featuredBooks.length > 0">
          <div class="section-header">
            <div>
              <h2 class="section-title">⭐ Featured Books</h2>
              <p class="section-subtitle">Recommended by librarians and widely read across branches</p>
            </div>
            <a routerLink="/opac/search" class="view-all-link">View All Catalog →</a>
          </div>

          <div class="book-grid">
            <div *ngFor="let book of homeData()!.featuredBooks" class="book-card" [routerLink]="['/opac/books', book.id]">
              <div class="book-cover">
                <img *ngIf="book.coverImageUrl" [src]="book.coverImageUrl" [alt]="book.title" loading="lazy" />
                <div *ngIf="!book.coverImageUrl" class="cover-placeholder">
                  <span class="book-icon">📖</span>
                  <span class="placeholder-cat">{{ book.categoryName || 'Book' }}</span>
                </div>
                <span class="badge" [ngClass]="book.availableCopies > 0 ? 'badge-available' : 'badge-onloan'">
                  {{ book.availableCopies > 0 ? (book.availableCopies + ' Available') : 'All On Loan' }}
                </span>
              </div>
              <div class="book-meta">
                <div class="book-category">{{ book.categoryName || 'General' }}</div>
                <h3 class="book-title" [title]="book.title">{{ book.title }}</h3>
                <p class="book-author" *ngIf="book.authors.length > 0">
                  by {{ getAuthorNames(book) }}
                </p>
                <div class="book-footer">
                  <span class="book-year" *ngIf="book.publicationYear">{{ book.publicationYear }}</span>
                  <span class="book-copies-info">{{ book.totalCopies }} Total Copies</span>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- Popular Categories -->
        <section class="section" *ngIf="homeData()!.popularCategories.length > 0">
          <div class="section-header">
            <div>
              <h2 class="section-title">📂 Explore by Category</h2>
              <p class="section-subtitle">Browse collections curated across disciplines and subjects</p>
            </div>
          </div>

          <div class="category-grid">
            <div
              *ngFor="let cat of homeData()!.popularCategories"
              class="category-card"
              [routerLink]="['/opac/search']"
              [queryParams]="{categoryId: cat.id}"
            >
              <div class="cat-icon-box">📚</div>
              <div class="cat-details">
                <h4 class="cat-name">{{ cat.name }}</h4>
                <p class="cat-count">{{ cat.bookCount }} titles</p>
              </div>
            </div>
          </div>
        </section>

        <!-- Recent Arrivals -->
        <section class="section" *ngIf="homeData()!.recentArrivals.length > 0">
          <div class="section-header">
            <div>
              <h2 class="section-title">✨ Recent Arrivals</h2>
              <p class="section-subtitle">Fresh additions to our branch library collections</p>
            </div>
          </div>

          <div class="book-grid">
            <div *ngFor="let book of homeData()!.recentArrivals" class="book-card" [routerLink]="['/opac/books', book.id]">
              <div class="book-cover">
                <img *ngIf="book.coverImageUrl" [src]="book.coverImageUrl" [alt]="book.title" loading="lazy" />
                <div *ngIf="!book.coverImageUrl" class="cover-placeholder">
                  <span class="book-icon">📘</span>
                  <span class="placeholder-cat">{{ book.categoryName || 'Recent' }}</span>
                </div>
                <span class="badge" [ngClass]="book.availableCopies > 0 ? 'badge-available' : 'badge-onloan'">
                  {{ book.availableCopies > 0 ? 'In Stock' : 'On Loan' }}
                </span>
              </div>
              <div class="book-meta">
                <div class="book-category">{{ book.categoryName || 'General' }}</div>
                <h3 class="book-title" [title]="book.title">{{ book.title }}</h3>
                <p class="book-author" *ngIf="book.authors.length > 0">
                  by {{ getAuthorNames(book) }}
                </p>
              </div>
            </div>
          </div>
        </section>

        <!-- Libraries and Branch Hours -->
        <section class="section" *ngIf="homeData()!.libraries.length > 0">
          <div class="section-header">
            <div>
              <h2 class="section-title">🏢 Libraries & Branch Locations</h2>
              <p class="section-subtitle">Visit our branches, read in quiet zones, or collect reserved physical copies</p>
            </div>
          </div>

          <div class="libraries-grid">
            <div *ngFor="let lib of homeData()!.libraries" class="library-card">
              <div class="lib-header">
                <h3>{{ lib.name }}</h3>
                <span class="lib-type">{{ lib.type }}</span>
              </div>
              <p class="lib-address" *ngIf="lib.address">📍 {{ lib.address }}</p>

              <div class="branches-list" *ngIf="lib.branches.length > 0">
                <h4 class="branches-title">Branches ({{ lib.branches.length }}):</h4>
                <div *ngFor="let branch of lib.branches" class="branch-item">
                  <div class="branch-info">
                    <strong>{{ branch.name }}</strong>
                    <span *ngIf="branch.address" class="branch-addr">{{ branch.address }}</span>
                    <span *ngIf="branch.phoneNumber" class="branch-phone">📞 {{ branch.phoneNumber }}</span>
                  </div>
                  <div class="branch-hours" *ngIf="branch.operatingHours.length > 0">
                    <span class="hours-tag">🕒 Open Mon-Fri</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .opac-home {
      display: flex;
      flex-direction: column;
      gap: var(--space-8);
    }
    .hero-banner {
      background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%);
      color: #ffffff;
      border-radius: var(--radius-xl);
      padding: var(--space-12) var(--space-6);
      text-align: center;
      position: relative;
      overflow: hidden;
    }
    .hero-content {
      max-width: 800px;
      margin: 0 auto;
    }
    .hero-badge {
      display: inline-block;
      background: rgba(255, 255, 255, 0.1);
      border: 1px solid rgba(255, 255, 255, 0.2);
      padding: var(--space-1) var(--space-3);
      border-radius: var(--radius-full);
      font-size: var(--font-size-xs);
      font-weight: 600;
      letter-spacing: 0.05em;
      margin-bottom: var(--space-4);
      text-transform: uppercase;
    }
    .hero-title {
      font-size: 2.5rem;
      font-weight: 800;
      line-height: 1.2;
      margin-bottom: var(--space-3);
    }
    .hero-subtitle {
      font-size: var(--font-size-md);
      color: #94a3b8;
      margin-bottom: var(--space-8);
      line-height: 1.6;
    }
    .hero-search-wrapper {
      max-width: 680px;
      margin: 0 auto;
    }
    .search-form {
      margin-bottom: var(--space-3);
    }
    .search-input-group {
      display: flex;
      align-items: center;
      background: #ffffff;
      border-radius: var(--radius-full);
      padding: var(--space-2) var(--space-2) var(--space-2) var(--space-4);
      box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.3);
    }
    .search-icon {
      font-size: 1.2rem;
      margin-right: var(--space-2);
      color: #64748b;
    }
    .search-input {
      flex: 1;
      border: none;
      outline: none;
      font-size: var(--font-size-md);
      color: #1e293b;
      padding: var(--space-2) 0;
      background: transparent;
    }
    .search-input::placeholder {
      color: #94a3b8;
    }
    .btn-search {
      background: var(--color-primary, #2563eb);
      color: #ffffff;
      border: none;
      padding: var(--space-3) var(--space-6);
      border-radius: var(--radius-full);
      font-weight: 600;
      cursor: pointer;
      transition: background 0.2s ease;
    }
    .btn-search:hover {
      background: var(--color-primary-hover, #1d4ed8);
    }
    .quick-links {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      justify-content: center;
      gap: var(--space-2);
      font-size: var(--font-size-xs);
      color: #94a3b8;
    }
    .quick-links a {
      color: #38bdf8;
      text-decoration: none;
      background: rgba(56, 189, 248, 0.1);
      padding: 2px 8px;
      border-radius: var(--radius-sm);
    }
    .quick-links a:hover {
      text-decoration: underline;
    }
    .hero-stats {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: var(--space-6);
      margin-top: var(--space-10);
      padding-top: var(--space-6);
      border-top: 1px solid rgba(255, 255, 255, 0.1);
    }
    .stat-item {
      display: flex;
      flex-direction: column;
      align-items: center;
    }
    .stat-number {
      font-size: 1.75rem;
      font-weight: 700;
      color: #ffffff;
    }
    .stat-label {
      font-size: var(--font-size-xs);
      color: #94a3b8;
    }
    .stat-divider {
      width: 1px;
      height: 36px;
      background: rgba(255, 255, 255, 0.15);
    }
    .loading-container {
      text-align: center;
      padding: var(--space-12) 0;
    }
    .catalog-sections {
      display: flex;
      flex-direction: column;
      gap: var(--space-12);
    }
    .section-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-end;
      margin-bottom: var(--space-6);
    }
    .section-title {
      font-size: 1.5rem;
      font-weight: 700;
      color: var(--color-text-main, #0f172a);
      margin-bottom: var(--space-1);
    }
    .section-subtitle {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
    }
    .view-all-link {
      font-size: var(--font-size-sm);
      font-weight: 600;
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .view-all-link:hover {
      text-decoration: underline;
    }
    .book-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
      gap: var(--space-6);
    }
    .book-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      overflow: hidden;
      cursor: pointer;
      display: flex;
      flex-direction: column;
      transition: transform 0.2s ease, box-shadow 0.2s ease;
    }
    .book-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
    }
    .book-cover {
      height: 240px;
      position: relative;
      background: #f1f5f9;
      display: flex;
      align-items: center;
      justify-content: center;
      overflow: hidden;
    }
    .book-cover img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    .cover-placeholder {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: var(--space-2);
      color: #94a3b8;
    }
    .book-icon {
      font-size: 3rem;
    }
    .placeholder-cat {
      font-size: var(--font-size-xs);
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }
    .badge {
      position: absolute;
      top: var(--space-2);
      right: var(--space-2);
      padding: 3px 8px;
      border-radius: var(--radius-full);
      font-size: 11px;
      font-weight: 700;
    }
    .badge-available {
      background: #dcfce7;
      color: #166534;
    }
    .badge-onloan {
      background: #fee2e2;
      color: #991b1b;
    }
    .book-meta {
      padding: var(--space-4);
      display: flex;
      flex-direction: column;
      flex: 1;
    }
    .book-category {
      font-size: 11px;
      font-weight: 600;
      color: var(--color-primary, #2563eb);
      text-transform: uppercase;
      letter-spacing: 0.04em;
      margin-bottom: var(--space-1);
    }
    .book-title {
      font-size: var(--font-size-sm);
      font-weight: 700;
      line-height: 1.4;
      margin-bottom: var(--space-1);
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      overflow: hidden;
      color: var(--color-text-main, #0f172a);
    }
    .book-author {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
      margin-bottom: var(--space-3);
    }
    .book-footer {
      margin-top: auto;
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 11px;
      color: #94a3b8;
      border-top: 1px solid var(--color-border, #e2e8f0);
      padding-top: var(--space-2);
    }
    .category-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
      gap: var(--space-4);
    }
    .category-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-md);
      padding: var(--space-4);
      display: flex;
      align-items: center;
      gap: var(--space-3);
      cursor: pointer;
      transition: all 0.2s ease;
    }
    .category-card:hover {
      border-color: var(--color-primary, #2563eb);
      background: #f8fafc;
      transform: translateY(-2px);
    }
    .cat-icon-box {
      font-size: 1.5rem;
    }
    .cat-name {
      font-size: var(--font-size-sm);
      font-weight: 600;
      color: var(--color-text-main, #0f172a);
      margin: 0;
    }
    .cat-count {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
      margin: 0;
    }
    .libraries-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
      gap: var(--space-6);
    }
    .library-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-6);
    }
    .lib-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: var(--space-2);
    }
    .lib-header h3 {
      font-size: var(--font-size-md);
      font-weight: 700;
      margin: 0;
    }
    .lib-type {
      background: #f1f5f9;
      color: #475569;
      padding: 2px 8px;
      border-radius: var(--radius-sm);
      font-size: 11px;
      font-weight: 600;
    }
    .lib-address {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
      margin-bottom: var(--space-4);
    }
    .branches-list {
      border-top: 1px solid var(--color-border, #e2e8f0);
      padding-top: var(--space-3);
    }
    .branches-title {
      font-size: var(--font-size-xs);
      font-weight: 700;
      color: var(--color-text-muted, #64748b);
      text-transform: uppercase;
      letter-spacing: 0.05em;
      margin-bottom: var(--space-2);
    }
    .branch-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: var(--space-2) 0;
      border-bottom: 1px dashed var(--color-border, #e2e8f0);
      font-size: var(--font-size-xs);
    }
    .branch-item:last-child {
      border-bottom: none;
    }
    .branch-info {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }
    .branch-addr {
      color: #64748b;
    }
    .branch-phone {
      color: #64748b;
    }
    .hours-tag {
      background: #e0f2fe;
      color: #0369a1;
      padding: 2px 6px;
      border-radius: var(--radius-sm);
      font-size: 10px;
      font-weight: 600;
    }
  `]
})
export class OpacHomeComponent implements OnInit {
  homeData = signal<PublicCatalogHome | null>(null);
  loading = signal<boolean>(true);
  searchQuery = '';

  constructor(
    private opacService: PublicOpacService,
    private seoService: OpacSeoService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.seoService.updateSeo({
      title: 'Catalog Discovery',
      description: 'Search books, explore collections, and check physical copy availability across campus and public branches.'
    });

    this.opacService.getHome().subscribe({
      next: data => {
        this.homeData.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    if (this.searchQuery.trim()) {
      this.router.navigate(['/opac/search'], {
        queryParams: { searchTerm: this.searchQuery.trim() }
      });
    } else {
      this.router.navigate(['/opac/search']);
    }
  }

  getAuthorNames(book: PublicBookSummary): string {
    return book.authors.map(a => a.authorName).join(', ');
  }
}
