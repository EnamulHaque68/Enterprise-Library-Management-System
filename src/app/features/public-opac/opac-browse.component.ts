import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { PublicOpacService } from '../../core/services/public-opac.service';
import { OpacSeoService } from '../../core/services/opac-seo.service';
import { PublicAuthorDetail, PublicPublisherDetail, PublicBookSummary } from '../../core/models/public-opac.models';
import { LoadingSpinnerComponent } from '../../shared/components/loading-spinner/loading-spinner.component';
import { ErrorStateComponent } from '../../shared/components/error-state/error-state.component';

@Component({
  selector: 'app-opac-browse',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LoadingSpinnerComponent,
    ErrorStateComponent
  ],
  template: `
    <div class="browse-page">
      <nav class="breadcrumb-nav">
        <a routerLink="/opac">Home</a>
        <span class="sep">/</span>
        <a routerLink="/opac/search">Catalog</a>
        <span class="sep">/</span>
        <span class="current">{{ pageTitle() }}</span>
      </nav>

      <!-- Loading State -->
      <div *ngIf="loading()" class="loading-box">
        <app-loading-spinner size="lg"></app-loading-spinner>
        <p class="text-muted mt-2">Loading profile details...</p>
      </div>

      <!-- Error State -->
      <div *ngIf="error()" class="error-box">
        <app-error-state
          title="Item Not Found"
          message="The requested entity profile does not exist or has no published catalog entries."
        ></app-error-state>
      </div>

      <!-- Author View -->
      <article *ngIf="!loading() && author()" class="profile-container">
        <header class="profile-header">
          <div class="profile-avatar">✍️</div>
          <div class="profile-info">
            <span class="profile-badge">Author Profile</span>
            <h1 class="profile-name">{{ author()!.fullName }}</h1>
            <div class="profile-meta">
              <span *ngIf="author()!.nationality">🌍 {{ author()!.nationality }}</span>
              <span *ngIf="author()!.birthYear">📅 {{ author()!.birthYear }} — {{ author()!.deathYear || 'Present' }}</span>
              <a *ngIf="author()!.website" [href]="author()!.website" target="_blank" rel="noopener" class="profile-link">
                🔗 Official Website
              </a>
            </div>
            <p *ngIf="author()!.biography" class="profile-bio">{{ author()!.biography }}</p>
          </div>
        </header>

        <section class="published-books-section">
          <h2>Published Works in Library ({{ author()!.books.length }})</h2>
          <div class="books-grid">
            <div *ngFor="let book of author()!.books" class="book-card" [routerLink]="['/opac/books', book.id]">
              <div class="book-cover">
                <img *ngIf="book.coverImageUrl" [src]="book.coverImageUrl" [alt]="book.title" loading="lazy" />
                <div *ngIf="!book.coverImageUrl" class="cover-placeholder">
                  <span>📖</span>
                </div>
              </div>
              <div class="book-meta">
                <h4 class="book-title">{{ book.title }}</h4>
                <p class="book-cat">{{ book.categoryName || 'General' }}</p>
                <span class="book-avail" [ngClass]="book.availableCopies > 0 ? 'text-green' : 'text-red'">
                  {{ book.availableCopies > 0 ? (book.availableCopies + ' Available') : 'All on Loan' }}
                </span>
              </div>
            </div>
          </div>
        </section>
      </article>

      <!-- Publisher View -->
      <article *ngIf="!loading() && publisher()" class="profile-container">
        <header class="profile-header">
          <div class="profile-avatar">🏢</div>
          <div class="profile-info">
            <span class="profile-badge">Publisher Profile</span>
            <h1 class="profile-name">{{ publisher()!.name }}</h1>
            <div class="profile-meta">
              <span *ngIf="publisher()!.city || publisher()!.country">
                📍 {{ getPublisherLocation() }}
              </span>
              <a *ngIf="publisher()!.website" [href]="publisher()!.website" target="_blank" rel="noopener" class="profile-link">
                🔗 Official Website
              </a>
            </div>
          </div>
        </header>

        <section class="published-books-section">
          <h2>Publications in Library ({{ publisher()!.books.length }})</h2>
          <div class="books-grid">
            <div *ngFor="let book of publisher()!.books" class="book-card" [routerLink]="['/opac/books', book.id]">
              <div class="book-cover">
                <img *ngIf="book.coverImageUrl" [src]="book.coverImageUrl" [alt]="book.title" loading="lazy" />
                <div *ngIf="!book.coverImageUrl" class="cover-placeholder">
                  <span>📖</span>
                </div>
              </div>
              <div class="book-meta">
                <h4 class="book-title">{{ book.title }}</h4>
                <p class="book-cat">{{ book.categoryName || 'General' }}</p>
                <span class="book-avail" [ngClass]="book.availableCopies > 0 ? 'text-green' : 'text-red'">
                  {{ book.availableCopies > 0 ? (book.availableCopies + ' Available') : 'All on Loan' }}
                </span>
              </div>
            </div>
          </div>
        </section>
      </article>
    </div>
  `,
  styles: [`
    .browse-page {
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
    .profile-container {
      display: flex;
      flex-direction: column;
      gap: var(--space-8);
    }
    .profile-header {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-xl);
      padding: var(--space-8);
      display: flex;
      gap: var(--space-6);
      align-items: flex-start;
    }
    .profile-avatar {
      font-size: 3.5rem;
      background: #f1f5f9;
      width: 90px;
      height: 90px;
      border-radius: var(--radius-full);
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }
    .profile-info {
      flex: 1;
    }
    .profile-badge {
      font-size: 11px;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: var(--color-primary, #2563eb);
    }
    .profile-name {
      font-size: 2rem;
      font-weight: 800;
      color: var(--color-text-main, #0f172a);
      margin: var(--space-1) 0 var(--space-2);
    }
    .profile-meta {
      display: flex;
      flex-wrap: wrap;
      gap: var(--space-4);
      font-size: var(--font-size-sm);
      color: var(--color-text-muted, #64748b);
      margin-bottom: var(--space-3);
    }
    .profile-link {
      color: var(--color-primary, #2563eb);
      text-decoration: none;
    }
    .profile-bio {
      font-size: var(--font-size-sm);
      line-height: 1.6;
      color: #334155;
    }
    .published-books-section h2 {
      font-size: 1.35rem;
      font-weight: 700;
      margin-bottom: var(--space-4);
    }
    .books-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
      gap: var(--space-5);
    }
    .book-card {
      background: var(--color-bg-surface, #ffffff);
      border: 1px solid var(--color-border, #e2e8f0);
      border-radius: var(--radius-lg);
      overflow: hidden;
      cursor: pointer;
      transition: transform 0.2s, box-shadow 0.2s;
    }
    .book-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
    }
    .book-cover {
      height: 200px;
      background: #f1f5f9;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .book-cover img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    .cover-placeholder {
      font-size: 2.5rem;
      color: #94a3b8;
    }
    .book-meta {
      padding: var(--space-3);
    }
    .book-title {
      font-size: var(--font-size-sm);
      font-weight: 700;
      margin: 0 0 var(--space-1);
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      overflow: hidden;
    }
    .book-cat {
      font-size: 11px;
      color: var(--color-text-muted, #64748b);
      margin: 0 0 var(--space-2);
    }
    .book-avail {
      font-size: 11px;
      font-weight: 700;
    }
    .text-green { color: #166534; }
    .text-red { color: #991b1b; }
  `]
})
export class OpacBrowseComponent implements OnInit {
  pageTitle = signal<string>('Browse');
  author = signal<PublicAuthorDetail | null>(null);
  publisher = signal<PublicPublisherDetail | null>(null);
  loading = signal<boolean>(true);
  error = signal<boolean>(false);

  constructor(
    private opacService: PublicOpacService,
    private seoService: OpacSeoService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      const path = this.route.snapshot.routeConfig?.path || '';

      if (!id) {
        this.error.set(true);
        this.loading.set(false);
        return;
      }

      if (path.startsWith('authors')) {
        this.loadAuthor(id);
      } else if (path.startsWith('publishers')) {
        this.loadPublisher(id);
      }
    });
  }

  getPublisherLocation(): string {
    const pub = this.publisher();
    if (!pub) return '';
    return [pub.city, pub.country].filter(x => !!x).join(', ');
  }

  private loadAuthor(id: string): void {
    this.loading.set(true);
    this.opacService.getAuthorDetails(id).subscribe({
      next: data => {
        this.author.set(data);
        this.pageTitle.set(data.fullName);
        this.loading.set(false);

        this.seoService.updateSeo({
          title: `Author: ${data.fullName}`,
          description: data.biography || `Explore books written by ${data.fullName} in the library catalog.`
        });
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      }
    });
  }

  private loadPublisher(id: string): void {
    this.loading.set(true);
    this.opacService.getPublisherDetails(id).subscribe({
      next: data => {
        this.publisher.set(data);
        this.pageTitle.set(data.name);
        this.loading.set(false);

        this.seoService.updateSeo({
          title: `Publisher: ${data.name}`,
          description: `Explore publications from ${data.name} available in the library collection.`
        });
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      }
    });
  }
}
