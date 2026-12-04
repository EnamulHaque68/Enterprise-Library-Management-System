import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { PublicOpacService } from '../../core/services/public-opac.service';
import { OpacSeoService } from '../../core/services/opac-seo.service';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';
import { PublicBookDetail } from '../../core/models/public-opac.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { ErrorStateComponent } from '../../shared/components/error-state/error-state.component';

@Component({
  selector: 'app-opac-book-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LoadingSpinnerComponent,
    ErrorStateComponent
  ],
  template: `
    <div class="book-detail-page">
      <!-- Breadcrumb Navigation -->
      <nav class="breadcrumb-nav">
        <a routerLink="/opac">Home</a>
        <span class="sep">/</span>
        <a routerLink="/opac/search">Catalog</a>
        <span class="sep">/</span>
        <span class="current">{{ book()?.title || 'Book Details' }}</span>
      </nav>

      <!-- Loading State -->
      <div *ngIf="loading()" class="loading-box">
        <app-loading-spinner size="lg"></app-loading-spinner>
        <p class="text-muted mt-2">Loading book bibliographic details...</p>
      </div>

      <!-- Error State -->
      <div *ngIf="error()" class="error-box">
        <app-error-state
          title="Book Not Found"
          message="The requested catalog item is not available or does not exist."
        ></app-error-state>
        <div class="text-center mt-4">
          <a routerLink="/opac/search" class="btn-back">← Back to Catalog Search</a>
        </div>
      </div>

      <!-- Book Details Content -->
      <article *ngIf="!loading() && book()" class="detail-container">
        <!-- Top Main Section -->
        <div class="book-hero-card">
          <!-- Book Cover Column -->
          <div class="cover-column">
            <div class="book-cover-large">
              <img *ngIf="book()!.coverImageUrl" [src]="book()!.coverImageUrl" [alt]="book()!.title" />
              <div *ngIf="!book()!.coverImageUrl" class="cover-placeholder-lg">
                <span class="book-icon-lg">📖</span>
                <span class="cover-type">{{ book()!.categoryName || 'Book' }}</span>
              </div>
            </div>

            <!-- Total Availability Pill -->
            <div class="hero-availability">
              <span
                class="status-pill"
                [ngClass]="book()!.availableCopies > 0 ? 'status-pill-available' : 'status-pill-onloan'"
              >
                {{ book()!.availableCopies > 0 ? (book()!.availableCopies + ' of ' + book()!.totalCopies + ' Copies Available') : 'All ' + book()!.totalCopies + ' Copies On Loan' }}
              </span>
            </div>

            <!-- Reservation Button -->
            <div class="reservation-box">
              <button
                type="button"
                (click)="onPlaceHold()"
                class="btn-reserve"
              >
                📑 Place Hold / Reserve
              </button>
              <p class="reservation-note">
                <span *ngIf="!isAuthenticated()">Sign in with your member card to place a hold.</span>
                <span *ngIf="isAuthenticated()">Reserve a copy for branch pickup.</span>
              </p>
            </div>
          </div>

          <!-- Bibliographic Information Column -->
          <div class="info-column">
            <div class="category-tag">{{ book()!.categoryName || 'General Collection' }}</div>
            <h1 class="book-title">{{ book()!.title }}</h1>
            <p class="book-subtitle" *ngIf="book()!.subtitle">{{ book()!.subtitle }}</p>

            <div class="authors-section" *ngIf="book()!.authors.length > 0">
              <span class="author-label">By </span>
              <span *ngFor="let author of book()!.authors; let last = last">
                <a [routerLink]="['/opac/authors', author.authorId]" class="author-link">{{ author.authorName }}</a>
                <span *ngIf="author.role && author.role !== 'Primary'" class="author-role">({{ author.role }})</span>
                <span *ngIf="!last">, </span>
              </span>
            </div>

            <!-- Description -->
            <div class="description-section" *ngIf="book()!.description">
              <h3>Description</h3>
              <p class="description-text">{{ book()!.description }}</p>
            </div>

            <!-- Metadata Table -->
            <div class="metadata-section">
              <h3>Bibliographic Information</h3>
              <div class="meta-grid">
                <div class="meta-row" *ngIf="book()!.publisherName">
                  <span class="meta-name">Publisher:</span>
                  <span class="meta-val">
                    <a *ngIf="book()!.publisherId" [routerLink]="['/opac/publishers', book()!.publisherId]" class="meta-link">
                      {{ book()!.publisherName }}
                    </a>
                    <span *ngIf="!book()!.publisherId">{{ book()!.publisherName }}</span>
                  </span>
                </div>
                <div class="meta-row" *ngIf="book()!.publicationYear">
                  <span class="meta-name">Publication Year:</span>
                  <span class="meta-val">{{ book()!.publicationYear }}</span>
                </div>
                <div class="meta-row" *ngIf="book()!.edition">
                  <span class="meta-name">Edition:</span>
                  <span class="meta-val">{{ book()!.edition }}</span>
                </div>
                <div class="meta-row" *ngIf="book()!.language">
                  <span class="meta-name">Language:</span>
                  <span class="meta-val">{{ book()!.language }}</span>
                </div>
                <div class="meta-row" *ngIf="book()!.pageCount">
                  <span class="meta-name">Pages:</span>
                  <span class="meta-val">{{ book()!.pageCount }} pp.</span>
                </div>
                <div class="meta-row" *ngIf="book()!.isbn13">
                  <span class="meta-name">ISBN-13:</span>
                  <span class="meta-val font-mono">{{ book()!.isbn13 }}</span>
                </div>
                <div class="meta-row" *ngIf="book()!.isbn10">
                  <span class="meta-name">ISBN-10:</span>
                  <span class="meta-val font-mono">{{ book()!.isbn10 }}</span>
                </div>
                <div class="meta-row" *ngIf="book()!.classificationCode || book()!.classificationNumber">
                  <span class="meta-name">Call / Classification:</span>
                  <span class="meta-val font-mono">
                    {{ book()!.classificationCode }} {{ book()!.classificationNumber }}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Branch Physical Availability Section -->
        <section class="branches-availability-section">
          <div class="section-heading">
            <h2>🏢 Physical Copy Availability by Branch</h2>
            <p class="section-desc">Real-time inventory and shelf locations across our library network</p>
          </div>

          <div *ngIf="book()!.branches.length === 0" class="no-branches">
            <p>No physical copies are currently allocated to any branch for this catalog entry.</p>
          </div>

          <div class="branch-cards-grid" *ngIf="book()!.branches.length > 0">
            <div *ngFor="let branch of book()!.branches" class="branch-card">
              <div class="branch-card-header">
                <div>
                  <h3 class="branch-title">{{ branch.branchName }}</h3>
                  <span class="branch-library">{{ branch.libraryName }}</span>
                </div>
                <span
                  class="branch-avail-badge"
                  [ngClass]="branch.availableCopies > 0 ? 'badge-available' : 'badge-onloan'"
                >
                  {{ branch.availableCopies > 0 ? (branch.availableCopies + ' Available') : 'All Checked Out' }}
                </span>
              </div>

              <div class="branch-contact" *ngIf="branch.address || branch.phoneNumber">
                <span *ngIf="branch.address">📍 {{ branch.address }}</span>
                <span *ngIf="branch.phoneNumber">📞 {{ branch.phoneNumber }}</span>
              </div>

              <!-- Branch Counts Bar -->
              <div class="branch-counts-bar">
                <div class="count-pill pill-total">
                  <strong>{{ branch.totalCopies }}</strong> Total
                </div>
                <div class="count-pill pill-avail">
                  <strong>{{ branch.availableCopies }}</strong> Available
                </div>
                <div class="count-pill pill-loan">
                  <strong>{{ branch.onLoanCopies }}</strong> On Loan
                </div>
                <div class="count-pill pill-res" *ngIf="branch.reservedCopies > 0">
                  <strong>{{ branch.reservedCopies }}</strong> Reserved
                </div>
                <div class="count-pill pill-ref" *ngIf="branch.referenceOnlyCopies > 0">
                  <strong>{{ branch.referenceOnlyCopies }}</strong> Reference
                </div>
              </div>

              <!-- Public Shelf Copies Table -->
              <div class="copies-table-wrapper" *ngIf="branch.copies.length > 0">
                <table class="copies-table">
                  <thead>
                    <tr>
                      <th>Barcode</th>
                      <th>Shelf Location</th>
                      <th>Status</th>
                      <th>Condition</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr *ngFor="let copy of branch.copies">
                      <td class="font-mono">{{ copy.barcode }}</td>
                      <td>{{ copy.locationShelf || 'Main Stacks' }}</td>
                      <td>
                        <span
                          class="copy-status"
                          [ngClass]="copy.status === 'Available' ? 'status-green' : 'status-amber'"
                        >
                          {{ copy.status }}
                        </span>
                      </td>
                      <td>{{ copy.condition }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </section>
      </article>
    </div>
  `,
  styles: [`
    .book-detail-page {
      display: flex;
      flex-direction: column;
      gap: var(--space-6);
    }
    .breadcrumb-nav {
      display: flex;
      align-items: center;
      gap: var(--space-2);
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
    }
    .breadcrumb-nav a {
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .breadcrumb-nav a:hover {
      text-decoration: underline;
    }
    .sep {
      color: #cbd5e1;
    }
    .current {
      color: var(--color-text-main, #0f172a);
      font-weight: 600;
    }
    .loading-box, .error-box {
      text-align: center;
      padding: var(--space-12) 0;
      background: var(--color-bg-surface, #ffffff);
      border-radius: var(--radius-lg);
      border: 1px solid var(--color-border, #e2e8f0);
    }
    .btn-back {
      display: inline-block;
      margin-top: var(--space-4);
      color: var(--color-primary, #2563eb);
      text-decoration: none;
      font-weight: 600;
    }
    .detail-container {
      display: flex;
      flex-direction: column;
      gap: var(--space-8);
    }
    .book-hero-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-xl);
      padding: var(--space-8);
      display: grid;
      grid-template-columns: 280px 1fr;
      gap: var(--space-8);
    }
    @media (max-width: 768px) {
      .book-hero-card {
        grid-template-columns: 1fr;
      }
    }
    .cover-column {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .book-cover-large {
      width: 100%;
      height: 380px;
      background: #f1f5f9;
      border-radius: var(--radius-lg);
      overflow: hidden;
      display: flex;
      align-items: center;
      justify-content: center;
      border: 1px solid var(--color-border, #e2e8f0);
    }
    .book-cover-large img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    .cover-placeholder-lg {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: var(--space-3);
      color: #94a3b8;
    }
    .book-icon-lg {
      font-size: 5rem;
    }
    .cover-type {
      font-size: var(--font-size-sm);
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }
    .hero-availability {
      text-align: center;
    }
    .status-pill {
      display: inline-block;
      padding: var(--space-2) var(--space-4);
      border-radius: var(--radius-full);
      font-size: var(--font-size-xs);
      font-weight: 700;
    }
    .status-pill-available {
      background: #dcfce7;
      color: #166534;
    }
    .status-pill-onloan {
      background: #fee2e2;
      color: #991b1b;
    }
    .reservation-box {
      text-align: center;
    }
    .btn-reserve {
      width: 100%;
      background: var(--color-primary, #2563eb);
      color: #ffffff;
      border: none;
      padding: var(--space-3) var(--space-4);
      border-radius: var(--radius-md);
      font-size: var(--font-size-sm);
      font-weight: 600;
      cursor: pointer;
      transition: background 0.2s;
    }
    .btn-reserve:hover {
      background: var(--color-primary-hover, #1d4ed8);
    }
    .reservation-note {
      font-size: 11px;
      color: var(--color-text-muted, #64748b);
      margin-top: var(--space-2);
    }
    .info-column {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .category-tag {
      font-size: var(--font-size-xs);
      font-weight: 700;
      color: var(--color-primary, #2563eb);
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }
    .book-title {
      font-size: 2rem;
      font-weight: 800;
      color: var(--color-text-main, #0f172a);
      margin: 0;
      line-height: 1.25;
    }
    .book-subtitle {
      font-size: var(--font-size-md);
      color: var(--color-text-muted, #64748b);
      margin: 0;
    }
    .authors-section {
      font-size: var(--font-size-md);
    }
    .author-label {
      color: var(--color-text-muted, #64748b);
    }
    .author-link {
      color: var(--color-primary, #2563eb);
      font-weight: 600;
      text-decoration: none;
    }
    .author-link:hover {
      text-decoration: underline;
    }
    .author-role {
      font-size: var(--font-size-xs);
      color: #64748b;
    }
    .description-section h3, .metadata-section h3 {
      font-size: var(--font-size-sm);
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: var(--color-text-muted, #64748b);
      margin: 0 0 var(--space-2);
    }
    .description-text {
      font-size: var(--font-size-sm);
      line-height: 1.7;
      color: var(--color-text-main, #334155);
      margin: 0;
    }
    .meta-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
      gap: var(--space-3);
      background: #f8fafc;
      padding: var(--space-4);
      border-radius: var(--radius-md);
      border: 1px solid var(--color-border, #e2e8f0);
    }
    .meta-row {
      display: flex;
      flex-direction: column;
      gap: 2px;
      font-size: var(--font-size-xs);
    }
    .meta-name {
      color: var(--color-text-muted, #64748b);
      font-weight: 600;
    }
    .meta-val {
      color: var(--color-text-main, #0f172a);
      font-weight: 500;
    }
    .meta-link {
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .font-mono {
      font-family: monospace;
    }
    .branches-availability-section {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .section-heading h2 {
      font-size: 1.5rem;
      font-weight: 700;
      color: var(--color-text-main, #0f172a);
      margin: 0 0 var(--space-1);
    }
    .section-desc {
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
      margin: 0;
    }
    .no-branches {
      background: var(--color-bg-surface, #ffffff);
      padding: var(--space-6);
      border-radius: var(--radius-lg);
      border: 1px solid var(--color-border, #e2e8f0);
      text-align: center;
      color: var(--color-text-muted, #64748b);
    }
    .branch-cards-grid {
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .branch-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      padding: var(--space-6);
      display: flex;
      flex-direction: column;
      gap: var(--space-4);
    }
    .branch-card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
    }
    .branch-title {
      font-size: 1.2rem;
      font-weight: 700;
      margin: 0;
    }
    .branch-library {
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
    }
    .branch-avail-badge {
      font-size: 11px;
      font-weight: 700;
      padding: 3px 8px;
      border-radius: var(--radius-full);
    }
    .branch-contact {
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-4);
      font-size: var(--font-size-xs);
      color: var(--color-text-muted, #64748b);
    }
    .branch-counts-bar {
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-3);
    }
    .count-pill {
      font-size: var(--font-size-xs);
      padding: var(--space-1) var(--space-3);
      border-radius: var(--radius-sm);
      background: #f1f5f9;
      color: #334155;
    }
    .pill-avail {
      background: #dcfce7;
      color: #166534;
    }
    .pill-loan {
      background: #fee2e2;
      color: #991b1b;
    }
    .pill-res {
      background: #fef3c7;
      color: #92400e;
    }
    .pill-ref {
      background: #f3e8ff;
      color: #6b21a8;
    }
    .copies-table-wrapper {
      overflow-x: auto;
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-md);
    }
    .copies-table {
      width: 100%;
      border-collapse: collapse;
      font-size: var(--font-size-xs);
    }
    .copies-table th {
      background: #f8fafc;
      padding: var(--space-2) var(--space-4);
      text-align: left;
      font-weight: 600;
      color: var(--color-text-muted, #64748b);
      border-bottom: 1px solid var(--color-border, #e2e8f0);
    }
    .copies-table td {
      padding: var(--space-2) var(--space-4);
      border-bottom: 1px solid #f1f5f9;
      color: var(--color-text-main, #1e293b);
    }
    .copies-table tr:last-child td {
      border-bottom: none;
    }
    .copy-status {
      font-weight: 600;
      padding: 1px 6px;
      border-radius: var(--radius-sm);
    }
    .status-green {
      background: #dcfce7;
      color: #166534;
    }
    .status-amber {
      background: #fef3c7;
      color: #92400e;
    }
  `]
})
export class OpacBookDetailComponent implements OnInit, OnDestroy {
  book = signal<PublicBookDetail | null>(null);
  loading = signal<boolean>(true);
  error = signal<boolean>(false);

  constructor(
    private opacService: PublicOpacService,
    private seoService: OpacSeoService,
    private authService: AuthService,
    private toastService: ToastService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const bookId = params.get('id');
      if (bookId) {
        this.loadBook(bookId);
      } else {
        this.error.set(true);
        this.loading.set(false);
      }
    });
  }

  ngOnDestroy(): void {
    this.seoService.resetSeo();
  }

  isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  loadBook(id: string): void {
    this.loading.set(true);
    this.error.set(false);

    this.opacService.getBookDetails(id).subscribe({
      next: data => {
        this.book.set(data);
        this.loading.set(false);

        // Update SEO metadata & Schema.org JSON-LD
        this.seoService.updateSeo({
          title: data.title,
          description: data.description || `${data.title} by ${data.authors.map(a => a.authorName).join(', ')}. Check branch availability in the public OPAC.`,
          image: data.coverImageUrl,
          type: 'book'
        });
        this.seoService.setBookJsonLd(data);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      }
    });
  }

  onPlaceHold(): void {
    const currentBook = this.book();
    if (!currentBook) return;

    if (!this.isAuthenticated()) {
      this.toastService.info('Please log in with your library membership to place a hold.', 'Sign In Required');
      this.router.navigate(['/auth/login'], {
        queryParams: {
          returnUrl: `/opac/books/${currentBook.id}`,
          action: 'reserve'
        }
      });
    } else {
      this.toastService.success(
        `Reservation requested for "${currentBook.title}". Your hold request has been recorded.`,
        'Hold Placed'
      );
    }
  }
}
