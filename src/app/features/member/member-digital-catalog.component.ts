import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { DigitalLibraryService } from '../../core/services/digital-library.service';
import { DigitalResourceDto, DigitalResourceFilterRequest, PagedList } from '../../core/models/digital-library.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-digital-catalog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="member-digital-container">
      <header class="section-header">
        <div class="header-titles">
          <h1>Digital Library & E-Resources</h1>
          <p class="subtitle">Access digital books, audio materials, research documents, and media permitted for your membership.</p>
        </div>
      </header>

      <!-- Filter Controls -->
      <section class="search-section">
        <div class="search-bar">
          <input
            type="text"
            class="search-input"
            [(ngModel)]="searchTerm"
            (keyup.enter)="search()"
            placeholder="Search e-books, authors, categories, subjects..."
          />
          <button type="button" class="btn btn-primary" (click)="search()">Search</button>
        </div>

        <div class="filter-pills">
          <button type="button" class="pill" [class.active]="selectedType === ''" (click)="filterByType('')">All</button>
          <button type="button" class="pill" [class.active]="selectedType === 'EBook'" (click)="filterByType('EBook')">📖 E-Books</button>
          <button type="button" class="pill" [class.active]="selectedType === 'Document'" (click)="filterByType('Document')">📄 Documents</button>
          <button type="button" class="pill" [class.active]="selectedType === 'Audio'" (click)="filterByType('Audio')">🎧 Audio</button>
          <button type="button" class="pill" [class.active]="selectedType === 'Video'" (click)="filterByType('Video')">🎬 Video</button>
        </div>
      </section>

      <!-- Resources Grid -->
      <section class="resources-grid">
        @for (item of resources(); track item.id) {
          <div class="resource-card">
            <div class="card-cover">
              <span class="format-tag" [ngClass]="getFormatBadgeClass(item.fileFormat)">{{ item.fileFormat }}</span>
              <div class="cover-icon">
                {{ getResourceIcon(item.resourceType) }}
              </div>
            </div>

            <div class="card-content">
              <h3 class="resource-title" [title]="item.title">{{ item.title }}</h3>
              <p class="resource-author">{{ item.authorName || 'Various Authors' }}</p>
              <p class="resource-desc">{{ item.description || 'No description provided.' }}</p>

              <div class="resource-meta">
                <span>{{ item.category || 'General' }}</span>
                <span>•</span>
                <span>{{ formatBytes(item.fileSizeBytes) }}</span>
              </div>

              <div class="card-actions">
                <button
                  type="button"
                  class="btn btn-sm btn-primary"
                  [disabled]="!item.storageKey"
                  (click)="openReader(item)"
                >
                  👁️ Read / View
                </button>

                <a
                  *ngIf="item.isDownloadAllowed && item.storageKey"
                  [href]="service.getDownloadUrl(item.id)"
                  target="_blank"
                  class="btn btn-sm btn-outline"
                >
                  ⬇️ Download
                </a>
              </div>
            </div>
          </div>
        } @empty {
          <div class="empty-state">
            <span class="empty-icon">📂</span>
            <h3>No Digital Resources Found</h3>
            <p>Try searching for a different keyword or resetting your filters.</p>
          </div>
        }
      </section>

      <!-- Inline Reader Modal -->
      @if (showReaderModal) {
        <div class="modal-backdrop" (click)="closeReader()">
          <div class="reader-window" (click)="$event.stopPropagation()">
            <div class="reader-header">
              <h4>{{ currentItem?.title }}</h4>
              <button type="button" class="close-btn" (click)="closeReader()">✕</button>
            </div>
            <div class="reader-body">
              <iframe
                *ngIf="currentItem?.fileFormat === 'PDF' || currentItem?.fileFormat === 'TXT'"
                [src]="safeViewUrl"
                class="reader-frame"
                title="Reader"
              ></iframe>

              <div *ngIf="currentItem?.fileFormat === 'MP3'" class="media-box">
                <audio controls autoplay [src]="safeViewUrl" class="w-full"></audio>
              </div>

              <div *ngIf="currentItem?.fileFormat === 'MP4'" class="media-box">
                <video controls autoplay [src]="safeViewUrl" class="w-full"></video>
              </div>

              <div *ngIf="currentItem?.fileFormat === 'JPG' || currentItem?.fileFormat === 'PNG'" class="media-box">
                <img [src]="safeViewUrl" alt="Media" class="max-h-full mx-auto" />
              </div>

              <div *ngIf="currentItem?.fileFormat === 'EPUB' || currentItem?.fileFormat === 'DOCX'" class="media-box text-center">
                <p>Format {{ currentItem?.fileFormat }} can be downloaded for offline reading.</p>
                <a [href]="service.getDownloadUrl(currentItem!.id)" class="btn btn-primary mt-3">Download {{ currentItem?.fileFormat }}</a>
              </div>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .member-digital-container {
      padding: 1.5rem;
      max-width: 1200px;
      margin: 0 auto;
    }

    .section-header h1 {
      font-size: 1.5rem;
      font-weight: 700;
      color: #0f172a;
      margin: 0 0 0.25rem 0;
    }

    .subtitle { color: #64748b; font-size: 0.9rem; margin: 0; }

    .search-section {
      margin: 1.5rem 0;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }

    .search-bar { display: flex; gap: 0.5rem; }
    .search-input {
      flex: 1;
      padding: 0.625rem 1rem;
      border: 1px solid #cbd5e1;
      border-radius: 0.5rem;
      font-size: 0.925rem;
    }

    .filter-pills { display: flex; gap: 0.5rem; flex-wrap: wrap; }
    .pill {
      padding: 0.35rem 0.75rem;
      border-radius: 9999px;
      border: 1px solid #cbd5e1;
      background: #fff;
      font-size: 0.825rem;
      cursor: pointer;
      font-weight: 500;
      color: #475569;
    }
    .pill.active {
      background: #2563eb;
      color: #fff;
      border-color: #2563eb;
    }

    .resources-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
      gap: 1.25rem;
      margin-top: 1rem;
    }

    .resource-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      overflow: hidden;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      display: flex;
      flex-direction: column;
      transition: transform 0.15s, box-shadow 0.15s;
    }
    .resource-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1);
    }

    .card-cover {
      height: 120px;
      background: #f1f5f9;
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .cover-icon { font-size: 3rem; }
    .format-tag {
      position: absolute;
      top: 0.5rem;
      right: 0.5rem;
      padding: 0.15rem 0.4rem;
      border-radius: 0.25rem;
      font-size: 0.7rem;
      font-weight: 700;
    }
    .format-pdf { background: #fee2e2; color: #b91c1c; }
    .format-epub { background: #fef3c7; color: #b45309; }
    .format-media { background: #ede9fe; color: #6d28d9; }
    .format-misc { background: #e2e8f0; color: #475569; }

    .card-content {
      padding: 1rem;
      display: flex;
      flex-direction: column;
      flex: 1;
    }

    .resource-title {
      font-size: 1rem;
      font-weight: 600;
      color: #0f172a;
      margin: 0 0 0.25rem 0;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }

    .resource-author { font-size: 0.825rem; color: #475569; margin: 0 0 0.5rem 0; }
    .resource-desc {
      font-size: 0.8rem;
      color: #64748b;
      margin: 0 0 0.75rem 0;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      overflow: hidden;
      flex: 1;
    }

    .resource-meta {
      font-size: 0.75rem;
      color: #94a3b8;
      display: flex;
      gap: 0.5rem;
      margin-bottom: 0.75rem;
    }

    .card-actions { display: flex; gap: 0.5rem; }

    .btn {
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
      padding: 0.45rem 0.85rem;
      border-radius: 0.375rem;
      font-weight: 500;
      font-size: 0.825rem;
      cursor: pointer;
      border: 1px solid transparent;
      text-decoration: none;
    }
    .btn-primary { background: #2563eb; color: #fff; }
    .btn-outline { background: transparent; border-color: #cbd5e1; color: #334155; }
    .btn-sm { padding: 0.3rem 0.6rem; font-size: 0.8rem; }

    .empty-state {
      grid-column: 1 / -1;
      text-align: center;
      padding: 4rem 1rem;
      color: #64748b;
    }
    .empty-icon { font-size: 3rem; display: block; margin-bottom: 0.5rem; }

    /* Reader modal */
    .modal-backdrop {
      position: fixed;
      top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(15, 23, 42, 0.7);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1000;
      padding: 1rem;
    }
    .reader-window {
      background: #fff;
      width: 90vw;
      height: 90vh;
      border-radius: 0.5rem;
      display: flex;
      flex-direction: column;
      overflow: hidden;
    }
    .reader-header {
      padding: 0.75rem 1.25rem;
      background: #0f172a;
      color: #fff;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .reader-header h4 { margin: 0; font-size: 1rem; color: #fff; }
    .close-btn { background: none; border: none; font-size: 1.25rem; color: #94a3b8; cursor: pointer; }
    .reader-body { flex: 1; background: #334155; display: flex; align-items: center; justify-content: center; }
    .reader-frame { width: 100%; height: 100%; border: none; }
    .media-box { width: 100%; height: 100%; display: flex; align-items: center; justify-content: center; padding: 2rem; }
  `]
})
export class MemberDigitalCatalogComponent implements OnInit {
  readonly service = inject(DigitalLibraryService);
  private readonly toast = inject(ToastService);
  private readonly sanitizer = inject(DomSanitizer);

  resources = signal<DigitalResourceDto[]>([]);
  searchTerm = '';
  selectedType = '';

  showReaderModal = false;
  currentItem: DigitalResourceDto | null = null;
  safeViewUrl: SafeResourceUrl | null = null;

  ngOnInit(): void {
    this.loadCatalog();
  }

  loadCatalog(): void {
    const filter: Partial<DigitalResourceFilterRequest> = {
      searchTerm: this.searchTerm || undefined,
      resourceType: this.selectedType || undefined,
      pageNumber: 1,
      pageSize: 30
    };

    this.service.getMemberCatalog(filter).subscribe({
      next: (res: PagedList<DigitalResourceDto>) => {
        this.resources.set(res.items);
      },
      error: () => this.toast.error('Failed to load digital library catalog.')
    });
  }

  search(): void {
    this.loadCatalog();
  }

  filterByType(type: string): void {
    this.selectedType = type;
    this.loadCatalog();
  }

  openReader(item: DigitalResourceDto): void {
    this.currentItem = item;
    const url = this.service.getViewUrl(item.id);
    this.safeViewUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
    this.showReaderModal = true;
  }

  closeReader(): void {
    this.showReaderModal = false;
    this.currentItem = null;
    this.safeViewUrl = null;
  }

  formatBytes(bytes: number): string {
    if (!bytes || bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(1)) + ' ' + sizes[i];
  }

  getFormatBadgeClass(format?: string): string {
    switch (format?.toUpperCase()) {
      case 'PDF': return 'format-pdf';
      case 'EPUB': return 'format-epub';
      case 'MP3': case 'MP4': return 'format-media';
      default: return 'format-misc';
    }
  }

  getResourceIcon(type?: string): string {
    switch (type) {
      case 'EBook': return '📖';
      case 'Document': return '📄';
      case 'Audio': return '🎧';
      case 'Video': return '🎬';
      case 'Image': return '🖼️';
      default: return '📁';
    }
  }
}
