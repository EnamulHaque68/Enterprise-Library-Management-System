import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EventsService } from '../../core/services/events.service';
import {
  ReadingProgramDto,
  ReadingProgramEnrollmentDto,
  LogReadingProgressRequest,
  PagedList
} from '../../core/models/events.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-reading-programs',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="member-programs-container">
      <header class="section-header">
        <div class="header-titles">
          <h1>Reading Programs & Challenges</h1>
          <p class="subtitle">Set personal reading goals, join community reading circles, and track books read throughout the semester.</p>
        </div>
      </header>

      <!-- Navigation Tabs -->
      <nav class="nav-tabs">
        <button type="button" class="tab-link" [class.active]="activeTab === 'my'" (click)="setTab('my')">
          🏆 My Challenges ({{ myEnrollments().length }})
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'available'" (click)="setTab('available')">
          📖 Available Programs
        </button>
      </nav>

      <!-- TAB 1: MY ACTIVE CHALLENGES -->
      @if (activeTab === 'my') {
        <section class="challenges-grid">
          @for (enrollment of myEnrollments(); track enrollment.id) {
            <div class="challenge-card">
              <div class="card-header">
                <div>
                  <h3 class="program-title">{{ enrollment.programTitle }}</h3>
                  <span class="badge" [ngClass]="enrollment.status === 'Completed' ? 'badge-success' : 'badge-primary'">
                    {{ enrollment.status }}
                  </span>
                </div>

                <button
                  *ngIf="enrollment.status === 'Active'"
                  type="button"
                  class="btn btn-sm btn-primary"
                  (click)="openLogModal(enrollment)"
                >
                  ➕ Log Book
                </button>
              </div>

              <!-- Progress Bar -->
              <div class="progress-box">
                <div class="progress-labels">
                  <span class="progress-units">
                    <strong>{{ enrollment.currentProgress }}</strong> of {{ enrollment.targetGoal }} {{ enrollment.goalType }}
                  </span>
                  <span class="progress-pct font-bold">{{ enrollment.progressPercentage }}%</span>
                </div>
                <div class="progress-bar-bg">
                  <div class="progress-bar-fill" [style.width.%]="enrollment.progressPercentage"></div>
                </div>
              </div>

              <!-- Progress History -->
              <div class="logs-section">
                <h4>Recent Reading Logs</h4>
                <div class="logs-list">
                  @for (log of enrollment.progressLogs; track log.id) {
                    <div class="log-item">
                      <div class="log-info">
                        <strong>{{ log.bookTitle }}</strong>
                        <span class="text-xs text-muted block">{{ log.authorName || 'Various' }} • {{ log.logDateUtc | date:'mediumDate' }}</span>
                        <p *ngIf="log.notes" class="log-notes text-xs">{{ log.notes }}</p>
                      </div>
                      <span class="log-badge">+{{ log.progressUnits }}</span>
                    </div>
                  } @empty {
                    <p class="text-xs text-muted py-2">No books logged yet. Click "Log Book" to start tracking!</p>
                  }
                </div>
              </div>
            </div>
          } @empty {
            <div class="empty-state">
              <span class="empty-icon">🏆</span>
              <h3>No Enrolled Reading Programs</h3>
              <p>Explore available challenges and join one to start tracking your reading journey.</p>
              <button class="btn btn-primary mt-3" (click)="setTab('available')">Browse Available Programs</button>
            </div>
          }
        </section>
      }

      <!-- TAB 2: AVAILABLE PROGRAMS -->
      @if (activeTab === 'available') {
        <section class="available-grid">
          @for (prog of availablePrograms(); track prog.id) {
            <div class="available-card">
              <div class="card-top">
                <h3 class="program-title">{{ prog.title }}</h3>
                <span class="goal-pill">🎯 Goal: {{ prog.targetGoal }} {{ prog.goalType }}</span>
              </div>

              <p class="program-desc">{{ prog.description || 'Join fellow patrons in this reading challenge.' }}</p>

              <div class="program-meta">
                <span>🗓️ Runs: {{ prog.startDateUtc | date:'mediumDate' }} – {{ prog.endDateUtc | date:'mediumDate' }}</span>
                <span>👥 {{ prog.enrolledMembersCount }} patrons enrolled</span>
              </div>

              <button
                type="button"
                class="btn btn-primary w-full"
                [disabled]="isEnrolled(prog.id)"
                (click)="enrollInProgram(prog)"
              >
                {{ isEnrolled(prog.id) ? '✓ Currently Enrolled' : 'Join Challenge' }}
              </button>
            </div>
          } @empty {
            <div class="empty-state">
              <span class="empty-icon">📖</span>
              <h3>No Active Reading Programs</h3>
              <p>There are currently no active reading challenges open for enrollment.</p>
            </div>
          }
        </section>
      }

      <!-- MODAL: LOG READING PROGRESS -->
      @if (showLogModal) {
        <div class="modal-backdrop" (click)="closeLogModal()">
          <div class="modal-box" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>Log Reading Progress</h3>
              <button type="button" class="close-btn" (click)="closeLogModal()">✕</button>
            </div>
            <div class="modal-body">
              <form (ngSubmit)="submitLog()">
                <div class="form-group mb-3">
                  <label>Book Title <span class="required">*</span></label>
                  <input type="text" class="form-control" [(ngModel)]="logForm.bookTitle" name="bookTitle" required placeholder="Book title read..." />
                </div>

                <div class="form-group mb-3">
                  <label>Author</label>
                  <input type="text" class="form-control" [(ngModel)]="logForm.authorName" name="authorName" placeholder="Author name..." />
                </div>

                <div class="form-group mb-3">
                  <label>Progress Units (Books or Pages) <span class="required">*</span></label>
                  <input type="number" class="form-control" [(ngModel)]="logForm.progressUnits" name="progressUnits" min="1" required />
                </div>

                <div class="form-group mb-3">
                  <label>Notes / Reflection</label>
                  <textarea class="form-control" rows="2" [(ngModel)]="logForm.notes" name="notes" placeholder="Key takeaways, review, or thoughts..."></textarea>
                </div>

                <div class="modal-footer">
                  <button type="button" class="btn btn-secondary" (click)="closeLogModal()">Cancel</button>
                  <button type="submit" class="btn btn-primary" [disabled]="!logForm.bookTitle">
                    Save Progress
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .member-programs-container {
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
    .subtitle { color: #64748b; font-size: 0.9rem; margin: 0 0 1.25rem 0; }

    .nav-tabs {
      display: flex;
      gap: 0.5rem;
      border-bottom: 2px solid #e2e8f0;
      margin-bottom: 1.5rem;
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
    .tab-link.active { color: #2563eb; border-bottom-color: #2563eb; }

    .challenges-grid, .available-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
      gap: 1.25rem;
    }

    .challenge-card, .available-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }

    .card-header, .card-top {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 0.75rem;
    }
    .program-title { font-size: 1.1rem; font-weight: 700; color: #0f172a; margin: 0 0 0.25rem 0; }
    .goal-pill { background: #fef3c7; color: #92400e; padding: 0.2rem 0.5rem; border-radius: 0.25rem; font-size: 0.75rem; font-weight: 600; }

    .progress-box { margin-bottom: 1.25rem; }
    .progress-labels { display: flex; justify-content: space-between; font-size: 0.85rem; margin-bottom: 0.35rem; }
    .progress-bar-bg { height: 10px; background: #e2e8f0; border-radius: 5px; overflow: hidden; }
    .progress-bar-fill { height: 100%; background: #16a34a; transition: width 0.3s ease; }

    .logs-section { border-top: 1px solid #f1f5f9; padding-top: 0.75rem; flex: 1; }
    .logs-section h4 { font-size: 0.85rem; font-weight: 600; color: #475569; margin: 0 0 0.5rem 0; }
    .logs-list { display: flex; flex-direction: column; gap: 0.5rem; max-height: 180px; overflow-y: auto; }
    .log-item { display: flex; justify-content: space-between; align-items: flex-start; background: #f8fafc; padding: 0.5rem 0.75rem; border-radius: 0.375rem; }
    .log-badge { background: #dbeafe; color: #1e40af; font-size: 0.75rem; font-weight: 700; padding: 0.15rem 0.4rem; border-radius: 0.25rem; }
    .log-notes { color: #64748b; margin: 0.25rem 0 0 0; }

    .program-desc { font-size: 0.85rem; color: #64748b; margin-bottom: 1rem; flex: 1; }
    .program-meta { font-size: 0.8rem; color: #64748b; display: flex; flex-direction: column; gap: 0.25rem; margin-bottom: 1rem; background: #f8fafc; padding: 0.625rem; border-radius: 0.375rem; }

    .btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 0.35rem;
      padding: 0.45rem 0.85rem;
      border-radius: 0.375rem;
      font-weight: 500;
      font-size: 0.825rem;
      cursor: pointer;
      border: 1px solid transparent;
    }
    .btn-primary { background: #2563eb; color: #fff; }
    .btn-secondary { background: #f1f5f9; color: #334155; }
    .btn-sm { padding: 0.3rem 0.6rem; font-size: 0.8rem; }
    .w-full { width: 100%; }

    .badge-success { background: #dcfce7; color: #166534; padding: 0.2rem 0.5rem; border-radius: 0.25rem; font-size: 0.75rem; }
    .badge-primary { background: #dbeafe; color: #1e40af; padding: 0.2rem 0.5rem; border-radius: 0.25rem; font-size: 0.75rem; }

    .empty-state {
      grid-column: 1 / -1;
      text-align: center;
      padding: 4rem 1rem;
      color: #64748b;
    }
    .empty-icon { font-size: 3rem; display: block; margin-bottom: 0.5rem; }

    /* Modal */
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
      max-width: 480px;
      box-shadow: 0 20px 25px -5px rgba(0,0,0,0.1);
    }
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
    .form-control {
      width: 100%;
      padding: 0.45rem 0.75rem;
      border: 1px solid #cbd5e1;
      border-radius: 0.375rem;
      font-size: 0.875rem;
    }
    .required { color: #dc2626; }
  `]
})
export class MemberReadingProgramsComponent implements OnInit {
  private readonly service = inject(EventsService);
  private readonly toast = inject(ToastService);

  activeTab: 'my' | 'available' = 'my';
  myEnrollments = signal<ReadingProgramEnrollmentDto[]>([]);
  availablePrograms = signal<ReadingProgramDto[]>([]);

  showLogModal = false;
  selectedEnrollment: ReadingProgramEnrollmentDto | null = null;
  logForm: LogReadingProgressRequest = {
    bookTitle: '',
    authorName: '',
    progressUnits: 1,
    notes: ''
  };

  ngOnInit(): void {
    this.loadData();
  }

  setTab(tab: 'my' | 'available'): void {
    this.activeTab = tab;
  }

  loadData(): void {
    this.service.getMyEnrollments().subscribe({
      next: (res) => this.myEnrollments.set(res),
      error: () => this.toast.error('Failed to load your enrolled reading programs.')
    });

    this.service.getReadingPrograms({ status: 'Active', activeOnly: true, pageSize: 30 }).subscribe({
      next: (res: PagedList<ReadingProgramDto>) => this.availablePrograms.set(res.items),
      error: () => this.toast.error('Failed to load available reading programs.')
    });
  }

  isEnrolled(programId: string): boolean {
    return this.myEnrollments().some(e => e.readingProgramId === programId && e.status === 'Active');
  }

  enrollInProgram(prog: ReadingProgramDto): void {
    this.service.enrollInReadingProgram(prog.id, { readingProgramId: prog.id }).subscribe({
      next: () => {
        this.toast.success(`Enrolled in "${prog.title}"!`);
        this.loadData();
        this.setTab('my');
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to enroll in program.')
    });
  }

  openLogModal(enrollment: ReadingProgramEnrollmentDto): void {
    this.selectedEnrollment = enrollment;
    this.logForm = {
      readingProgramEnrollmentId: enrollment.id,
      readingProgramId: enrollment.readingProgramId,
      bookTitle: '',
      authorName: '',
      progressUnits: 1,
      notes: ''
    };
    this.showLogModal = true;
  }

  closeLogModal(): void {
    this.showLogModal = false;
    this.selectedEnrollment = null;
  }

  submitLog(): void {
    if (!this.logForm.bookTitle) return;

    this.service.logReadingProgress(this.logForm).subscribe({
      next: () => {
        this.toast.success(`Logged "${this.logForm.bookTitle}"!`);
        this.closeLogModal();
        this.loadData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to log reading progress.')
    });
  }
}
