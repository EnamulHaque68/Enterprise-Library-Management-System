import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { DigitalLibraryService } from '../../core/services/digital-library.service';
import {
  DigitalResourceDto,
  DigitalResourceDetailDto,
  CreateDigitalResourceRequest,
  UpdateDigitalResourceRequest,
  DigitalResourceFilterRequest,
  DigitalAccessLogDto,
  DigitalLibraryStatsDto,
  PagedList
} from '../../core/models/digital-library.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-digital-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="digital-dashboard-container">
      <!-- Header -->
      <header class="page-header">
        <div class="header-titles">
          <h1>Digital Library & Resource Management</h1>
          <p class="subtitle">Curate, publish, and secure digital collections, e-books, multimedia assets, and institutional research papers.</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" (click)="loadAllData()">
            <span class="btn-icon">🔄</span> Refresh
          </button>
          <button type="button" class="btn btn-primary" (click)="openCreateModal()">
            <span class="btn-icon">➕</span> New Digital Resource
          </button>
        </div>
      </header>

      <!-- KPI Metrics Strip -->
      <section class="kpi-grid">
        <div class="kpi-card info">
          <div class="kpi-icon">📚</div>
          <div class="kpi-content">
            <span class="kpi-label">Total Resources</span>
            <span class="kpi-value">{{ stats()?.totalResources ?? 0 }}</span>
            <span class="kpi-meta">{{ stats()?.publishedResources ?? 0 }} published, {{ stats()?.draftResources ?? 0 }} draft</span>
          </div>
        </div>

        <div class="kpi-card success">
          <div class="kpi-icon">👁️</div>
          <div class="kpi-content">
            <span class="kpi-label">Total Views</span>
            <span class="kpi-value">{{ stats()?.totalViews ?? 0 }}</span>
            <span class="kpi-meta">Across all collections</span>
          </div>
        </div>

        <div class="kpi-card accent">
          <div class="kpi-icon">⬇️</div>
          <div class="kpi-content">
            <span class="kpi-label">Total Downloads</span>
            <span class="kpi-value">{{ stats()?.totalDownloads ?? 0 }}</span>
            <span class="kpi-meta">Controlled distribution</span>
          </div>
        </div>

        <div class="kpi-card warning">
          <div class="kpi-icon">💾</div>
          <div class="kpi-content">
            <span class="kpi-label">Storage Used</span>
            <span class="kpi-value">{{ formatBytes(stats()?.totalStorageBytes ?? 0) }}</span>
            <span class="kpi-meta">{{ stats()?.totalEBooks ?? 0 }} e-books, {{ stats()?.totalDocuments ?? 0 }} docs</span>
          </div>
        </div>
      </section>

      <!-- Navigation Tabs -->
      <nav class="nav-tabs">
        <button type="button" class="tab-link" [class.active]="activeTab === 'resources'" (click)="setTab('resources')">
          📂 Digital Resources ({{ totalResourcesCount() }})
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'logs'" (click)="setTab('logs')">
          🛡️ Access & Audit Logs
        </button>
      </nav>

      <!-- TAB 1: RESOURCES -->
      @if (activeTab === 'resources') {
        <!-- Filters Bar -->
        <section class="filters-card">
          <div class="filter-group flex-1">
            <label>Search Collection</label>
            <input
              type="text"
              class="form-control"
              [(ngModel)]="filterSearch"
              (keyup.enter)="applyFilters()"
              placeholder="Search by title, author, category, ISBN, keywords..."
            />
          </div>

          <div class="filter-group">
            <label>Resource Type</label>
            <select class="form-control" [(ngModel)]="filterType" (change)="applyFilters()">
              <option value="">All Types</option>
              <option value="EBook">E-Book</option>
              <option value="Document">Document</option>
              <option value="Journal">Journal</option>
              <option value="ResearchPaper">Research Paper</option>
              <option value="Audio">Audio</option>
              <option value="Video">Video</option>
              <option value="Image">Image</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Format</label>
            <select class="form-control" [(ngModel)]="filterFormat" (change)="applyFilters()">
              <option value="">All Formats</option>
              <option value="PDF">PDF</option>
              <option value="EPUB">EPUB</option>
              <option value="DOCX">DOCX</option>
              <option value="TXT">TXT</option>
              <option value="MP3">MP3</option>
              <option value="MP4">MP4</option>
              <option value="JPG">JPG</option>
              <option value="PNG">PNG</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Policy</label>
            <select class="form-control" [(ngModel)]="filterPolicy" (change)="applyFilters()">
              <option value="">All Policies</option>
              <option value="Public">Public</option>
              <option value="Authenticated">Authenticated</option>
              <option value="MemberOnly">Member Only</option>
              <option value="Restricted">Restricted Tier</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Status</label>
            <select class="form-control" [(ngModel)]="filterStatus" (change)="applyFilters()">
              <option value="">All Statuses</option>
              <option value="Draft">Draft</option>
              <option value="Published">Published</option>
              <option value="Archived">Archived</option>
            </select>
          </div>

          <div class="filter-actions">
            <button class="btn btn-secondary" (click)="resetFilters()">Reset</button>
            <button class="btn btn-primary" (click)="applyFilters()">Filter</button>
          </div>
        </section>

        <!-- Resources Table -->
        <section class="table-card">
          <div class="table-responsive">
            <table class="table">
              <thead>
                <tr>
                  <th>Title & Format</th>
                  <th>Author / Publisher</th>
                  <th>Type & Category</th>
                  <th>Access Policy</th>
                  <th>Status</th>
                  <th>Metrics</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                @for (resource of resources(); track resource.id) {
                  <tr>
                    <td>
                      <div class="resource-title-cell">
                        <span class="format-badge" [ngClass]="getFormatBadgeClass(resource.fileFormat)">
                          {{ resource.fileFormat || 'FILE' }}
                        </span>
                        <div>
                          <strong class="resource-title">{{ resource.title }}</strong>
                          <span *ngIf="resource.subtitle" class="text-muted block text-xs">{{ resource.subtitle }}</span>
                          <span class="text-xs text-muted">Size: {{ formatBytes(resource.fileSizeBytes) }}</span>
                        </div>
                      </div>
                    </td>
                    <td>
                      <div>{{ resource.authorName || '—' }}</div>
                      <small class="text-muted">{{ resource.publisherName || '' }} {{ resource.publicationYear ? '(' + resource.publicationYear + ')' : '' }}</small>
                    </td>
                    <td>
                      <span class="badge badge-outline">{{ resource.resourceType }}</span>
                      <small *ngIf="resource.category" class="text-muted block">{{ resource.category }}</small>
                    </td>
                    <td>
                      <span class="policy-badge" [ngClass]="getPolicyBadgeClass(resource.accessPolicy)">
                        {{ resource.accessPolicy }}
                      </span>
                      <small *ngIf="!resource.isDownloadAllowed" class="text-muted block text-xs">🔒 No download</small>
                    </td>
                    <td>
                      <span class="status-badge" [ngClass]="getStatusBadgeClass(resource.status)">
                        {{ resource.status }}
                      </span>
                    </td>
                    <td>
                      <div class="metrics-cell">
                        <span>👁️ {{ resource.viewCount }}</span>
                        <span>⬇️ {{ resource.downloadCount }}</span>
                      </div>
                    </td>
                    <td>
                      <div class="action-buttons">
                        <!-- View Inline -->
                        <button
                          type="button"
                          class="btn-icon-action"
                          title="View / Stream"
                          [disabled]="!resource.storageKey"
                          (click)="openViewer(resource)"
                        >
                          👁️
                        </button>

                        <!-- Download -->
                        <a
                          *ngIf="resource.storageKey && resource.isDownloadAllowed"
                          [href]="service.getDownloadUrl(resource.id)"
                          target="_blank"
                          class="btn-icon-action"
                          title="Download File"
                        >
                          ⬇️
                        </a>

                        <!-- Upload / Replace File -->
                        <button
                          type="button"
                          class="btn-icon-action"
                          title="Upload File"
                          (click)="openUploadModal(resource)"
                        >
                          📤
                        </button>

                        <!-- Publish / Unpublish -->
                        @if (resource.status === 'Draft') {
                          <button
                            type="button"
                            class="btn-icon-action success"
                            title="Publish"
                            [disabled]="!resource.storageKey"
                            (click)="publishResource(resource)"
                          >
                            🚀
                          </button>
                        } @else if (resource.status === 'Published') {
                          <button
                            type="button"
                            class="btn-icon-action warning"
                            title="Unpublish (Return to Draft)"
                            (click)="unpublishResource(resource)"
                          >
                            ⏸️
                          </button>
                        }

                        <!-- Edit -->
                        <button
                          type="button"
                          class="btn-icon-action"
                          title="Edit Metadata"
                          (click)="openEditModal(resource)"
                        >
                          ✏️
                        </button>

                        <!-- Archive -->
                        @if (resource.status !== 'Archived') {
                          <button
                            type="button"
                            class="btn-icon-action danger"
                            title="Archive"
                            (click)="archiveResource(resource)"
                          >
                            📦
                          </button>
                        }

                        <!-- Delete -->
                        <button
                          type="button"
                          class="btn-icon-action danger"
                          title="Delete"
                          (click)="deleteResource(resource)"
                        >
                          🗑️
                        </button>
                      </div>
                    </td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="7" class="text-center py-6 text-muted">
                      No digital resources found matching the specified criteria.
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <div class="pagination-bar" *ngIf="totalPages() > 1">
            <span class="page-info">Showing page {{ currentPage() }} of {{ totalPages() }}</span>
            <div class="page-buttons">
              <button class="btn btn-sm btn-outline" [disabled]="currentPage() === 1" (click)="goToPage(currentPage() - 1)">Previous</button>
              <button class="btn btn-sm btn-outline" [disabled]="currentPage() === totalPages()" (click)="goToPage(currentPage() + 1)">Next</button>
            </div>
          </div>
        </section>
      }

      <!-- TAB 2: AUDIT LOGS -->
      @if (activeTab === 'logs') {
        <section class="table-card">
          <div class="table-responsive">
            <table class="table">
              <thead>
                <tr>
                  <th>Timestamp</th>
                  <th>Resource</th>
                  <th>Action</th>
                  <th>Outcome</th>
                  <th>User / Member</th>
                  <th>IP & User Agent</th>
                </tr>
              </thead>
              <tbody>
                @for (log of accessLogs(); track log.id) {
                  <tr>
                    <td class="font-mono text-xs">{{ log.accessTimeUtc | date:'yyyy-MM-dd HH:mm:ss' }}</td>
                    <td><strong>{{ log.resourceTitle }}</strong></td>
                    <td>
                      <span class="badge" [ngClass]="log.action === 'Download' ? 'badge-accent' : 'badge-info'">
                        {{ log.action }}
                      </span>
                    </td>
                    <td>
                      <span class="badge" [ngClass]="log.outcome === 'Success' ? 'badge-success' : 'badge-danger'">
                        {{ log.outcome }}
                      </span>
                      <small *ngIf="log.denialReason" class="text-danger block text-xs">{{ log.denialReason }}</small>
                    </td>
                    <td>
                      <div>{{ log.userEmail || 'Anonymous' }}</div>
                      <small *ngIf="log.memberName" class="text-muted block">Member: {{ log.memberName }}</small>
                    </td>
                    <td class="font-mono text-xs">
                      <div>{{ log.ipAddress || '—' }}</div>
                      <span class="text-muted text-xs truncate max-w-xs block" [title]="log.userAgent || ''">{{ log.userAgent || '' }}</span>
                    </td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="6" class="text-center py-6 text-muted">No digital access logs recorded yet.</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      <!-- MODAL: CREATE / EDIT RESOURCE -->
      @if (showResourceModal) {
        <div class="modal-backdrop" (click)="closeResourceModal()">
          <div class="modal-box modal-lg" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ isEditing ? 'Edit Digital Resource' : 'Create New Digital Resource' }}</h3>
              <button type="button" class="close-btn" (click)="closeResourceModal()">✕</button>
            </div>
            <div class="modal-body">
              <form (ngSubmit)="saveResource()">
                <div class="form-grid">
                  <div class="form-group full-width">
                    <label>Title <span class="required">*</span></label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.title" name="title" required placeholder="Resource title..." />
                  </div>

                  <div class="form-group">
                    <label>Subtitle</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.subtitle" name="subtitle" placeholder="Optional subtitle..." />
                  </div>

                  <div class="form-group">
                    <label>Author Name</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.authorName" name="authorName" placeholder="Primary author..." />
                  </div>

                  <div class="form-group">
                    <label>Publisher</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.publisherName" name="publisherName" placeholder="Publishing house..." />
                  </div>

                  <div class="form-group">
                    <label>Publication Year</label>
                    <input type="number" class="form-control" [(ngModel)]="resourceForm.publicationYear" name="publicationYear" placeholder="e.g. 2024" />
                  </div>

                  <div class="form-group">
                    <label>Resource Type</label>
                    <select class="form-control" [(ngModel)]="resourceForm.resourceType" name="resourceType">
                      <option value="EBook">E-Book</option>
                      <option value="Document">Document</option>
                      <option value="Journal">Journal</option>
                      <option value="ResearchPaper">Research Paper</option>
                      <option value="Audio">Audio</option>
                      <option value="Video">Video</option>
                      <option value="Image">Image</option>
                      <option value="Other">Other</option>
                    </select>
                  </div>

                  <div class="form-group">
                    <label>Category</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.category" name="category" placeholder="e.g. Computer Science" />
                  </div>

                  <div class="form-group">
                    <label>Subject</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.subject" name="subject" placeholder="Subject keywords..." />
                  </div>

                  <div class="form-group">
                    <label>ISBN</label>
                    <input type="text" class="form-control" [(ngModel)]="resourceForm.isbn" name="isbn" placeholder="ISBN-10 or ISBN-13" />
                  </div>

                  <div class="form-group">
                    <label>Access Policy <span class="required">*</span></label>
                    <select class="form-control" [(ngModel)]="resourceForm.accessPolicy" name="accessPolicy">
                      <option value="Public">Public (Open OPAC Access)</option>
                      <option value="Authenticated">Authenticated Users Only</option>
                      <option value="MemberOnly">Active Library Members Only</option>
                      <option value="Restricted">Restricted Membership Tier</option>
                    </select>
                  </div>

                  <div class="form-group">
                    <label>Max Concurrent Users</label>
                    <input type="number" class="form-control" [(ngModel)]="resourceForm.maxConcurrentUsers" name="maxConcurrentUsers" min="1" />
                  </div>

                  <div class="form-group full-width">
                    <label>Description</label>
                    <textarea class="form-control" rows="3" [(ngModel)]="resourceForm.description" name="description" placeholder="Summary or abstract..."></textarea>
                  </div>

                  <div class="form-group checkbox-group full-width">
                    <label class="checkbox-label">
                      <input type="checkbox" [(ngModel)]="resourceForm.isDownloadAllowed" name="isDownloadAllowed" />
                      Allow patrons to download this resource (if disabled, online reading only)
                    </label>
                  </div>
                </div>

                <div class="modal-footer">
                  <button type="button" class="btn btn-secondary" (click)="closeResourceModal()">Cancel</button>
                  <button type="submit" class="btn btn-primary" [disabled]="!resourceForm.title">
                    {{ isEditing ? 'Save Changes' : 'Create Resource' }}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: UPLOAD FILE -->
      @if (showUploadModal) {
        <div class="modal-backdrop" (click)="closeUploadModal()">
          <div class="modal-box" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>Upload File for: {{ selectedResource?.title }}</h3>
              <button type="button" class="close-btn" (click)="closeUploadModal()">✕</button>
            </div>
            <div class="modal-body">
              <p class="text-sm text-muted mb-4">
                Supported formats: <strong>PDF, EPUB, DOCX, TXT, MP3, MP4, JPG, PNG</strong> (Max size: 50 MB).
                File signatures and MIME types will be cryptographically validated.
              </p>

              <div class="file-upload-zone">
                <input type="file" (change)="onFileSelected($event)" accept=".pdf,.epub,.docx,.txt,.mp3,.mp4,.jpg,.jpeg,.png" />
                <div *ngIf="selectedFile" class="file-info mt-2">
                  <span>Selected: <strong>{{ selectedFile.name }}</strong> ({{ formatBytes(selectedFile.size) }})</span>
                </div>
              </div>

              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" (click)="closeUploadModal()">Cancel</button>
                <button type="button" class="btn btn-primary" [disabled]="!selectedFile || isUploading" (click)="submitFileUpload()">
                  {{ isUploading ? 'Uploading...' : 'Upload & Save' }}
                </button>
              </div>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: ONLINE VIEWER / STREAMER -->
      @if (showViewerModal) {
        <div class="modal-backdrop viewer-backdrop" (click)="closeViewerModal()">
          <div class="viewer-window" (click)="$event.stopPropagation()">
            <div class="viewer-header">
              <div class="viewer-title">
                <span class="format-badge" [ngClass]="getFormatBadgeClass(viewingResource?.fileFormat)">{{ viewingResource?.fileFormat }}</span>
                <h4>{{ viewingResource?.title }}</h4>
              </div>
              <div class="viewer-actions">
                <a
                  *ngIf="viewingResource?.isDownloadAllowed"
                  [href]="service.getDownloadUrl(viewingResource!.id)"
                  target="_blank"
                  class="btn btn-sm btn-outline"
                >
                  ⬇️ Download
                </a>
                <button type="button" class="close-btn" (click)="closeViewerModal()">✕</button>
              </div>
            </div>

            <div class="viewer-body">
              <!-- PDF or Document viewer -->
              <iframe
                *ngIf="viewingResource?.fileFormat === 'PDF' || viewingResource?.fileFormat === 'TXT'"
                [src]="safeViewUrl"
                class="content-frame"
                title="Document Viewer"
              ></iframe>

              <!-- Audio Player -->
              <div *ngIf="viewingResource?.fileFormat === 'MP3'" class="media-container audio-player-box">
                <audio controls autoplay [src]="safeViewUrl" class="w-full"></audio>
              </div>

              <!-- Video Player -->
              <div *ngIf="viewingResource?.fileFormat === 'MP4'" class="media-container video-player-box">
                <video controls autoplay [src]="safeViewUrl" class="w-full"></video>
              </div>

              <!-- Image Viewer -->
              <div *ngIf="viewingResource?.fileFormat === 'JPG' || viewingResource?.fileFormat === 'PNG'" class="media-container image-box">
                <img [src]="safeViewUrl" alt="Resource Image" class="max-h-full mx-auto" />
              </div>

              <!-- EPUB / DOCX hint -->
              <div *ngIf="viewingResource?.fileFormat === 'EPUB' || viewingResource?.fileFormat === 'DOCX'" class="media-container text-center py-8">
                <p>This resource format ({{ viewingResource?.fileFormat }}) is ready for download or external e-reader client.</p>
                <a [href]="service.getDownloadUrl(viewingResource!.id)" class="btn btn-primary mt-4">Download {{ viewingResource?.fileFormat }}</a>
              </div>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .digital-dashboard-container {
      padding: 1.5rem;
      max-width: 1400px;
      margin: 0 auto;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
    }

    .page-header h1 {
      font-size: 1.75rem;
      font-weight: 700;
      color: #1e293b;
      margin: 0 0 0.25rem 0;
    }

    .subtitle {
      color: #64748b;
      font-size: 0.925rem;
      margin: 0;
    }

    .header-actions {
      display: flex;
      gap: 0.75rem;
    }

    .btn {
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.5rem 1rem;
      border-radius: 0.375rem;
      font-weight: 500;
      font-size: 0.875rem;
      cursor: pointer;
      border: 1px solid transparent;
      transition: background 0.15s, border-color 0.15s;
    }

    .btn-primary { background: #2563eb; color: #fff; }
    .btn-primary:hover { background: #1d4ed8; }
    .btn-secondary { background: #f1f5f9; color: #334155; border-color: #cbd5e1; }
    .btn-secondary:hover { background: #e2e8f0; }
    .btn-outline { background: transparent; border-color: #cbd5e1; color: #475569; }
    .btn-outline:hover { background: #f8fafc; }
    .btn-sm { padding: 0.25rem 0.5rem; font-size: 0.8rem; }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }

    .kpi-card {
      display: flex;
      align-items: center;
      gap: 1rem;
      background: #fff;
      padding: 1.25rem;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }

    .kpi-icon {
      font-size: 2rem;
      padding: 0.75rem;
      border-radius: 0.5rem;
      background: #f8fafc;
    }

    .kpi-label { font-size: 0.8rem; color: #64748b; text-transform: uppercase; font-weight: 600; display: block; }
    .kpi-value { font-size: 1.5rem; font-weight: 700; color: #0f172a; line-height: 1.2; }
    .kpi-meta { font-size: 0.775rem; color: #94a3b8; display: block; }

    .nav-tabs {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
      margin-bottom: 1.25rem;
    }

    .tab-link {
      padding: 0.625rem 1.25rem;
      background: none;
      border: none;
      border-bottom: 2px solid transparent;
      margin-bottom: -2px;
      font-weight: 600;
      color: #64748b;
      cursor: pointer;
      font-size: 0.925rem;
    }

    .tab-link.active {
      color: #2563eb;
      border-bottom-color: #2563eb;
    }

    .filters-card {
      background: #fff;
      padding: 1rem;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      margin-bottom: 1rem;
      display: flex;
      flex-wrap: wrap;
      gap: 0.75rem;
      align-items: flex-end;
    }

    .filter-group {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }

    .filter-group label {
      font-size: 0.75rem;
      font-weight: 600;
      color: #475569;
    }

    .flex-1 { flex: 1; min-width: 240px; }

    .form-control {
      padding: 0.45rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 0.375rem;
      font-size: 0.875rem;
    }

    .table-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      overflow: hidden;
    }

    .table-responsive { overflow-x: auto; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .table th { background: #f8fafc; padding: 0.75rem 1rem; text-align: left; font-weight: 600; color: #475569; border-bottom: 1px solid #e2e8f0; }
    .table td { padding: 0.75rem 1rem; border-bottom: 1px solid #f1f5f9; vertical-align: middle; }

    .resource-title-cell { display: flex; align-items: center; gap: 0.75rem; }
    .resource-title { color: #0f172a; font-size: 0.925rem; }
    .format-badge {
      padding: 0.2rem 0.45rem;
      border-radius: 0.25rem;
      font-weight: 700;
      font-size: 0.7rem;
      letter-spacing: 0.5px;
    }
    .format-pdf { background: #fee2e2; color: #b91c1c; }
    .format-epub { background: #fef3c7; color: #b45309; }
    .format-docx { background: #dbeafe; color: #1d4ed8; }
    .format-media { background: #ede9fe; color: #6d28d9; }
    .format-misc { background: #f1f5f9; color: #475569; }

    .policy-badge {
      display: inline-block;
      padding: 0.2rem 0.5rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .policy-public { background: #dcfce7; color: #15803d; }
    .policy-auth { background: #e0f2fe; color: #0369a1; }
    .policy-member { background: #fef9c3; color: #854d0e; }
    .policy-restricted { background: #fee2e2; color: #991b1b; }

    .status-badge {
      display: inline-block;
      padding: 0.2rem 0.5rem;
      border-radius: 0.25rem;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .status-published { background: #dcfce7; color: #166534; }
    .status-draft { background: #f1f5f9; color: #475569; }
    .status-archived { background: #f3f4f6; color: #6b7280; }

    .action-buttons { display: flex; gap: 0.35rem; align-items: center; }
    .btn-icon-action {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 0.375rem;
      padding: 0.3rem 0.45rem;
      cursor: pointer;
      font-size: 0.9rem;
      transition: background 0.15s;
    }
    .btn-icon-action:hover:not(:disabled) { background: #e2e8f0; }
    .btn-icon-action:disabled { opacity: 0.4; cursor: not-allowed; }

    .pagination-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1rem;
      background: #f8fafc;
      border-top: 1px solid #e2e8f0;
    }

    /* Modal styles */
    .modal-backdrop {
      position: fixed;
      top: 0; left: 0; right: 0; bottom: 0;
      background: rgba(15, 23, 42, 0.6);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1000;
      padding: 1rem;
    }
    .modal-box {
      background: #fff;
      border-radius: 0.5rem;
      width: 100%;
      max-width: 520px;
      max-height: 90vh;
      overflow-y: auto;
      box-shadow: 0 20px 25px -5px rgba(0,0,0,0.1);
    }
    .modal-lg { max-width: 720px; }
    .modal-header {
      padding: 1rem 1.25rem;
      border-bottom: 1px solid #e2e8f0;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .modal-header h3 { margin: 0; font-size: 1.15rem; color: #0f172a; }
    .close-btn { background: none; border: none; font-size: 1.25rem; cursor: pointer; color: #64748b; }
    .modal-body { padding: 1.25rem; }
    .modal-footer {
      display: flex;
      justify-content: flex-end;
      gap: 0.75rem;
      margin-top: 1.5rem;
      padding-top: 1rem;
      border-top: 1px solid #e2e8f0;
    }

    .form-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0.875rem;
    }
    .full-width { grid-column: 1 / -1; }
    .required { color: #dc2626; }

    /* Viewer modal */
    .viewer-window {
      background: #fff;
      width: 90vw;
      height: 90vh;
      border-radius: 0.5rem;
      display: flex;
      flex-direction: column;
      overflow: hidden;
    }
    .viewer-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1.25rem;
      background: #0f172a;
      color: #fff;
    }
    .viewer-title { display: flex; align-items: center; gap: 0.75rem; }
    .viewer-title h4 { margin: 0; font-size: 1rem; color: #fff; }
    .viewer-actions { display: flex; align-items: center; gap: 0.75rem; }
    .viewer-body { flex: 1; background: #334155; display: flex; align-items: center; justify-content: center; overflow: auto; }
    .content-frame { width: 100%; height: 100%; border: none; }
    .media-container { width: 100%; height: 100%; display: flex; align-items: center; justify-content: center; padding: 2rem; }
  `]
})
export class DigitalDashboardComponent implements OnInit {
  readonly service = inject(DigitalLibraryService);
  private readonly toast = inject(ToastService);
  private readonly sanitizer = inject(DomSanitizer);

  activeTab: 'resources' | 'logs' = 'resources';

  // KPI & Data Signals
  stats = signal<DigitalLibraryStatsDto | null>(null);
  resources = signal<DigitalResourceDto[]>([]);
  accessLogs = signal<DigitalAccessLogDto[]>([]);
  totalResourcesCount = signal<number>(0);
  currentPage = signal<number>(1);
  totalPages = signal<number>(1);
  pageSize = 10;

  // Filters
  filterSearch = '';
  filterType = '';
  filterFormat = '';
  filterPolicy = '';
  filterStatus = '';

  // Modal states
  showResourceModal = false;
  isEditing = false;
  editingResourceId: string | null = null;
  resourceForm: CreateDigitalResourceRequest = this.getEmptyForm();

  showUploadModal = false;
  selectedResource: DigitalResourceDto | null = null;
  selectedFile: File | null = null;
  isUploading = false;

  showViewerModal = false;
  viewingResource: DigitalResourceDto | null = null;
  safeViewUrl: SafeResourceUrl | null = null;

  ngOnInit(): void {
    this.loadAllData();
  }

  setTab(tab: 'resources' | 'logs'): void {
    this.activeTab = tab;
    if (tab === 'logs') {
      this.loadAccessLogs();
    }
  }

  loadAllData(): void {
    this.loadStats();
    this.loadResources();
  }

  loadStats(): void {
    this.service.getStats().subscribe({
      next: (res) => this.stats.set(res),
      error: () => this.toast.error('Failed to load digital library statistics.')
    });
  }

  loadResources(): void {
    const filter: Partial<DigitalResourceFilterRequest> = {
      searchTerm: this.filterSearch || undefined,
      resourceType: this.filterType || undefined,
      fileFormat: this.filterFormat || undefined,
      accessPolicy: this.filterPolicy || undefined,
      status: this.filterStatus || undefined,
      pageNumber: this.currentPage(),
      pageSize: this.pageSize
    };

    this.service.getResources(filter).subscribe({
      next: (res: PagedList<DigitalResourceDto>) => {
        this.resources.set(res.items);
        this.totalResourcesCount.set(res.totalCount);
        this.totalPages.set(res.totalPages);
      },
      error: () => this.toast.error('Failed to load digital resources.')
    });
  }

  loadAccessLogs(): void {
    this.service.getAccessLogs().subscribe({
      next: (res: PagedList<DigitalAccessLogDto>) => {
        this.accessLogs.set(res.items);
      },
      error: () => this.toast.error('Failed to load digital access logs.')
    });
  }

  applyFilters(): void {
    this.currentPage.set(1);
    this.loadResources();
  }

  resetFilters(): void {
    this.filterSearch = '';
    this.filterType = '';
    this.filterFormat = '';
    this.filterPolicy = '';
    this.filterStatus = '';
    this.currentPage.set(1);
    this.loadResources();
  }

  goToPage(page: number): void {
    this.currentPage.set(page);
    this.loadResources();
  }

  // Modals & Actions
  openCreateModal(): void {
    this.isEditing = false;
    this.editingResourceId = null;
    this.resourceForm = this.getEmptyForm();
    this.showResourceModal = true;
  }

  openEditModal(resource: DigitalResourceDto): void {
    this.isEditing = true;
    this.editingResourceId = resource.id;
    this.resourceForm = {
      title: resource.title,
      subtitle: resource.subtitle,
      authorName: resource.authorName,
      publisherName: resource.publisherName,
      publicationYear: resource.publicationYear,
      isbn: resource.isbn,
      language: resource.language,
      description: resource.description,
      resourceType: resource.resourceType,
      category: resource.category,
      subject: resource.subject,
      keywords: resource.keywords,
      coverImageUrl: resource.coverImageUrl,
      accessPolicy: resource.accessPolicy,
      allowedMembershipTypeIds: resource.allowedMembershipTypeIds,
      isDownloadAllowed: resource.isDownloadAllowed,
      maxDownloadCount: resource.maxDownloadCount,
      accessExpiryDateUtc: resource.accessExpiryDateUtc,
      isDrmProtected: resource.isDrmProtected,
      maxConcurrentUsers: resource.maxConcurrentUsers
    };
    this.showResourceModal = true;
  }

  closeResourceModal(): void {
    this.showResourceModal = false;
  }

  saveResource(): void {
    if (this.isEditing && this.editingResourceId) {
      this.service.updateResource(this.editingResourceId, this.resourceForm).subscribe({
        next: () => {
          this.toast.success('Resource updated successfully.');
          this.closeResourceModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to update resource.')
      });
    } else {
      this.service.createResource(this.resourceForm).subscribe({
        next: () => {
          this.toast.success('Resource created successfully.');
          this.closeResourceModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to create resource.')
      });
    }
  }

  openUploadModal(resource: DigitalResourceDto): void {
    this.selectedResource = resource;
    this.selectedFile = null;
    this.showUploadModal = true;
  }

  closeUploadModal(): void {
    this.showUploadModal = false;
    this.selectedResource = null;
    this.selectedFile = null;
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  submitFileUpload(): void {
    if (!this.selectedResource || !this.selectedFile) return;

    this.isUploading = true;
    this.service.uploadFile(this.selectedResource.id, this.selectedFile).subscribe({
      next: () => {
        this.toast.success('File uploaded and verified successfully.');
        this.isUploading = false;
        this.closeUploadModal();
        this.loadAllData();
      },
      error: (err) => {
        this.isUploading = false;
        this.toast.error(err.error?.detail || 'File upload failed. Ensure signature matches format.');
      }
    });
  }

  publishResource(resource: DigitalResourceDto): void {
    this.service.publish(resource.id).subscribe({
      next: () => {
        this.toast.success(`Published "${resource.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to publish resource.')
    });
  }

  unpublishResource(resource: DigitalResourceDto): void {
    this.service.unpublish(resource.id).subscribe({
      next: () => {
        this.toast.success(`Unpublished "${resource.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to unpublish resource.')
    });
  }

  archiveResource(resource: DigitalResourceDto): void {
    if (!confirm(`Are you sure you want to archive "${resource.title}"?`)) return;
    this.service.archive(resource.id).subscribe({
      next: () => {
        this.toast.success(`Archived "${resource.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to archive resource.')
    });
  }

  deleteResource(resource: DigitalResourceDto): void {
    if (!confirm(`Permanently delete "${resource.title}" and its storage files?`)) return;
    this.service.deleteResource(resource.id).subscribe({
      next: () => {
        this.toast.success(`Deleted "${resource.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to delete resource.')
    });
  }

  openViewer(resource: DigitalResourceDto): void {
    this.viewingResource = resource;
    const rawUrl = this.service.getViewUrl(resource.id);
    this.safeViewUrl = this.sanitizer.bypassSecurityTrustResourceUrl(rawUrl);
    this.showViewerModal = true;
  }

  closeViewerModal(): void {
    this.showViewerModal = false;
    this.viewingResource = null;
    this.safeViewUrl = null;
  }

  // Helpers
  private getEmptyForm(): CreateDigitalResourceRequest {
    return {
      title: '',
      subtitle: '',
      authorName: '',
      publisherName: '',
      publicationYear: new Date().getFullYear(),
      language: 'English',
      description: '',
      resourceType: 'EBook',
      category: '',
      subject: '',
      keywords: '',
      accessPolicy: 'Public',
      isDownloadAllowed: true,
      isDrmProtected: false,
      maxConcurrentUsers: 1
    };
  }

  formatBytes(bytes: number): string {
    if (!bytes || bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  getFormatBadgeClass(format?: string): string {
    switch (format?.toUpperCase()) {
      case 'PDF': return 'format-pdf';
      case 'EPUB': return 'format-epub';
      case 'DOCX': case 'TXT': return 'format-docx';
      case 'MP3': case 'MP4': return 'format-media';
      default: return 'format-misc';
    }
  }

  getPolicyBadgeClass(policy?: string): string {
    switch (policy?.toUpperCase()) {
      case 'PUBLIC': return 'policy-public';
      case 'AUTHENTICATED': return 'policy-auth';
      case 'MEMBERONLY': return 'policy-member';
      case 'RESTRICTED': return 'policy-restricted';
      default: return '';
    }
  }

  getStatusBadgeClass(status?: string): string {
    switch (status?.toUpperCase()) {
      case 'PUBLISHED': return 'status-published';
      case 'ARCHIVED': return 'status-archived';
      default: return 'status-draft';
    }
  }
}
