import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EventsService } from '../../core/services/events.service';
import {
  LibraryEventDto,
  LibraryEventDetailDto,
  CreateLibraryEventRequest,
  UpdateLibraryEventRequest,
  LibraryEventFilterRequest,
  EventRegistrationDto,
  ReadingProgramDto,
  ReadingProgramDetailDto,
  CreateReadingProgramRequest,
  UpdateReadingProgramRequest,
  EventsDashboardStatsDto,
  PagedList
} from '../../core/models/events.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-events-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="events-dashboard-container">
      <!-- Header -->
      <header class="page-header">
        <div class="header-titles">
          <h1>Events & Reading Programs Management</h1>
          <p class="subtitle">Coordinate library workshops, book clubs, author sessions, literary seminars, and patron reading challenges.</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" (click)="loadAllData()">
            <span class="btn-icon">🔄</span> Refresh
          </button>
          <button type="button" class="btn btn-secondary" (click)="openCreateProgramModal()">
            <span class="btn-icon">📖</span> New Reading Program
          </button>
          <button type="button" class="btn btn-primary" (click)="openCreateEventModal()">
            <span class="btn-icon">➕</span> New Event
          </button>
        </div>
      </header>

      <!-- KPI Metrics Strip -->
      <section class="kpi-grid">
        <div class="kpi-card info">
          <div class="kpi-icon">📅</div>
          <div class="kpi-content">
            <span class="kpi-label">Total Events</span>
            <span class="kpi-value">{{ stats()?.totalEvents ?? 0 }}</span>
            <span class="kpi-meta">{{ stats()?.upcomingEvents ?? 0 }} upcoming, {{ stats()?.completedEvents ?? 0 }} completed</span>
          </div>
        </div>

        <div class="kpi-card success">
          <div class="kpi-icon">🎟️</div>
          <div class="kpi-content">
            <span class="kpi-label">Total Registrations</span>
            <span class="kpi-value">{{ stats()?.totalRegistrations ?? 0 }}</span>
            <span class="kpi-meta">{{ stats()?.totalAttended ?? 0 }} verified attendees</span>
          </div>
        </div>

        <div class="kpi-card accent">
          <div class="kpi-icon">🏆</div>
          <div class="kpi-content">
            <span class="kpi-label">Active Reading Programs</span>
            <span class="kpi-value">{{ stats()?.activeReadingPrograms ?? 0 }}</span>
            <span class="kpi-meta">{{ stats()?.enrolledInPrograms ?? 0 }} enrolled patrons</span>
          </div>
        </div>

        <div class="kpi-card warning">
          <div class="kpi-icon">📚</div>
          <div class="kpi-content">
            <span class="kpi-label">Books Logged</span>
            <span class="kpi-value">{{ stats()?.totalBooksLogged ?? 0 }}</span>
            <span class="kpi-meta">Patron reading logs</span>
          </div>
        </div>
      </section>

      <!-- Navigation Tabs -->
      <nav class="nav-tabs">
        <button type="button" class="tab-link" [class.active]="activeTab === 'events'" (click)="setTab('events')">
          🎟️ Library Events ({{ totalEventsCount() }})
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'programs'" (click)="setTab('programs')">
          📖 Reading Programs ({{ programs().length }})
        </button>
      </nav>

      <!-- TAB 1: EVENTS -->
      @if (activeTab === 'events') {
        <!-- Filters Bar -->
        <section class="filters-card">
          <div class="filter-group flex-1">
            <label>Search Events</label>
            <input
              type="text"
              class="form-control"
              [(ngModel)]="filterSearch"
              (keyup.enter)="applyFilters()"
              placeholder="Search by event title, category, venue, organizer..."
            />
          </div>

          <div class="filter-group">
            <label>Category</label>
            <select class="form-control" [(ngModel)]="filterCategory" (change)="applyFilters()">
              <option value="">All Categories</option>
              <option value="BookClub">Book Club</option>
              <option value="Workshop">Workshop</option>
              <option value="AuthorTalk">Author Talk</option>
              <option value="Storytime">Storytime</option>
              <option value="Lecture">Lecture</option>
              <option value="Seminar">Seminar</option>
              <option value="General">General</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Event Type</label>
            <select class="form-control" [(ngModel)]="filterType" (change)="applyFilters()">
              <option value="">All Types</option>
              <option value="InPerson">In-Person</option>
              <option value="Virtual">Virtual</option>
              <option value="Hybrid">Hybrid</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Status</label>
            <select class="form-control" [(ngModel)]="filterStatus" (change)="applyFilters()">
              <option value="">All Statuses</option>
              <option value="Draft">Draft</option>
              <option value="Published">Published</option>
              <option value="Cancelled">Cancelled</option>
              <option value="Completed">Completed</option>
            </select>
          </div>

          <div class="filter-actions">
            <button class="btn btn-secondary" (click)="resetFilters()">Reset</button>
            <button class="btn btn-primary" (click)="applyFilters()">Filter</button>
          </div>
        </section>

        <!-- Events Table -->
        <section class="table-card">
          <div class="table-responsive">
            <table class="table">
              <thead>
                <tr>
                  <th>Event Details</th>
                  <th>Category & Type</th>
                  <th>Date & Time (UTC)</th>
                  <th>Capacity / Registered</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                @for (evt of events(); track evt.id) {
                  <tr>
                    <td>
                      <div>
                        <strong class="event-title">{{ evt.title }}</strong>
                        <span *ngIf="evt.venue" class="text-xs text-muted block">📍 {{ evt.venue }}</span>
                        <span *ngIf="evt.organizerName" class="text-xs text-muted block">👤 Organizer: {{ evt.organizerName }}</span>
                      </div>
                    </td>
                    <td>
                      <span class="badge badge-outline">{{ evt.category }}</span>
                      <small class="text-muted block text-xs mt-1">{{ evt.eventType }}</small>
                    </td>
                    <td>
                      <div>{{ evt.startDateTimeUtc | date:'mediumDate' }}</div>
                      <small class="text-muted font-mono">{{ evt.startDateTimeUtc | date:'shortTime' }} – {{ evt.endDateTimeUtc | date:'shortTime' }}</small>
                    </td>
                    <td>
                      <div class="capacity-cell">
                        <strong>{{ evt.currentRegisteredCount }} / {{ evt.maxCapacity }}</strong>
                        <div class="progress-bar-bg">
                          <div class="progress-bar-fill" [style.width.%]="(evt.currentRegisteredCount / evt.maxCapacity) * 100"></div>
                        </div>
                        <small class="text-xs text-muted">Spots left: {{ evt.availableSpots }}</small>
                      </div>
                    </td>
                    <td>
                      <span class="status-badge" [ngClass]="getStatusBadgeClass(evt.status)">
                        {{ evt.status }}
                      </span>
                    </td>
                    <td>
                      <div class="action-buttons">
                        <!-- Manage Attendance / Roster -->
                        <button
                          type="button"
                          class="btn-icon-action"
                          title="View Registrations & Attendance"
                          (click)="openAttendanceModal(evt)"
                        >
                          📋
                        </button>

                        <!-- Publish -->
                        @if (evt.status === 'Draft') {
                          <button
                            type="button"
                            class="btn-icon-action success"
                            title="Publish Event"
                            (click)="publishEvent(evt)"
                          >
                            🚀
                          </button>
                        }

                        <!-- Cancel -->
                        @if (evt.status === 'Published') {
                          <button
                            type="button"
                            class="btn-icon-action warning"
                            title="Cancel Event"
                            (click)="cancelEvent(evt)"
                          >
                            🚫
                          </button>
                        }

                        <!-- Edit -->
                        <button
                          type="button"
                          class="btn-icon-action"
                          title="Edit Event"
                          (click)="openEditEventModal(evt)"
                        >
                          ✏️
                        </button>

                        <!-- Delete -->
                        <button
                          type="button"
                          class="btn-icon-action danger"
                          title="Delete Event"
                          (click)="deleteEvent(evt)"
                        >
                          🗑️
                        </button>
                      </div>
                    </td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="6" class="text-center py-6 text-muted">No library events found.</td>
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

      <!-- TAB 2: READING PROGRAMS -->
      @if (activeTab === 'programs') {
        <section class="programs-grid">
          @for (prog of programs(); track prog.id) {
            <div class="program-card">
              <div class="program-header">
                <div>
                  <h3 class="program-title">{{ prog.title }}</h3>
                  <span class="badge" [ngClass]="prog.status === 'Active' ? 'badge-success' : 'badge-outline'">
                    {{ prog.status }}
                  </span>
                </div>
                <div class="program-actions">
                  @if (prog.status === 'Draft') {
                    <button class="btn btn-sm btn-outline success" (click)="activateProgram(prog)">Activate</button>
                  } @else if (prog.status === 'Active') {
                    <button class="btn btn-sm btn-outline warning" (click)="closeProgram(prog)">Close Program</button>
                  }
                  <button class="btn btn-sm btn-outline" (click)="openEditProgramModal(prog)">Edit</button>
                  <button class="btn btn-sm btn-outline danger" (click)="deleteProgram(prog)">Delete</button>
                </div>
              </div>

              <p class="program-desc">{{ prog.description || 'No description provided.' }}</p>

              <div class="program-stats">
                <div class="stat-item">
                  <span class="stat-label">Goal Target</span>
                  <strong class="stat-value">{{ prog.targetGoal }} {{ prog.goalType }}</strong>
                </div>
                <div class="stat-item">
                  <span class="stat-label">Enrolled Patrons</span>
                  <strong class="stat-value">{{ prog.enrolledMembersCount }}</strong>
                </div>
                <div class="stat-item">
                  <span class="stat-label">Completed</span>
                  <strong class="stat-value">{{ prog.completedMembersCount }}</strong>
                </div>
              </div>

              <div class="program-dates">
                <small class="text-muted">Runs: {{ prog.startDateUtc | date:'mediumDate' }} – {{ prog.endDateUtc | date:'mediumDate' }}</small>
              </div>
            </div>
          } @empty {
            <div class="empty-state">
              <span class="empty-icon">📖</span>
              <h3>No Reading Programs Configured</h3>
              <p>Create reading challenges, summer reading programs, or faculty research reading circles.</p>
            </div>
          }
        </section>
      }

      <!-- MODAL: CREATE / EDIT EVENT -->
      @if (showEventModal) {
        <div class="modal-backdrop" (click)="closeEventModal()">
          <div class="modal-box modal-lg" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ isEditingEvent ? 'Edit Library Event' : 'Create New Library Event' }}</h3>
              <button type="button" class="close-btn" (click)="closeEventModal()">✕</button>
            </div>
            <div class="modal-body">
              <form (ngSubmit)="saveEvent()">
                <div class="form-grid">
                  <div class="form-group full-width">
                    <label>Event Title <span class="required">*</span></label>
                    <input type="text" class="form-control" [(ngModel)]="eventForm.title" name="title" required placeholder="Event name..." />
                  </div>

                  <div class="form-group">
                    <label>Category <span class="required">*</span></label>
                    <select class="form-control" [(ngModel)]="eventForm.category" name="category">
                      <option value="General">General</option>
                      <option value="BookClub">Book Club</option>
                      <option value="Workshop">Workshop</option>
                      <option value="AuthorTalk">Author Talk</option>
                      <option value="Storytime">Storytime</option>
                      <option value="Lecture">Lecture</option>
                      <option value="Seminar">Seminar</option>
                    </select>
                  </div>

                  <div class="form-group">
                    <label>Event Type</label>
                    <select class="form-control" [(ngModel)]="eventForm.eventType" name="eventType">
                      <option value="InPerson">In-Person</option>
                      <option value="Virtual">Virtual</option>
                      <option value="Hybrid">Hybrid</option>
                    </select>
                  </div>

                  <div class="form-group">
                    <label>Venue / Location</label>
                    <input type="text" class="form-control" [(ngModel)]="eventForm.venue" name="venue" placeholder="Room 101, Auditorium, or Zoom URL" />
                  </div>

                  <div class="form-group">
                    <label>Organizer Name</label>
                    <input type="text" class="form-control" [(ngModel)]="eventForm.organizerName" name="organizerName" placeholder="Staff or guest speaker" />
                  </div>

                  <div class="form-group">
                    <label>Start Date & Time (UTC) <span class="required">*</span></label>
                    <input type="datetime-local" class="form-control" [(ngModel)]="eventStartLocal" name="startDateTime" required />
                  </div>

                  <div class="form-group">
                    <label>End Date & Time (UTC) <span class="required">*</span></label>
                    <input type="datetime-local" class="form-control" [(ngModel)]="eventEndLocal" name="endDateTime" required />
                  </div>

                  <div class="form-group">
                    <label>Maximum Capacity <span class="required">*</span></label>
                    <input type="number" class="form-control" [(ngModel)]="eventForm.maxCapacity" name="maxCapacity" min="1" />
                  </div>

                  <div class="form-group checkbox-group">
                    <label class="checkbox-label">
                      <input type="checkbox" [(ngModel)]="eventForm.allowWaitlist" name="allowWaitlist" />
                      Allow Waitlist When Full
                    </label>
                  </div>

                  <div class="form-group full-width">
                    <label>Description</label>
                    <textarea class="form-control" rows="3" [(ngModel)]="eventForm.description" name="description" placeholder="Agenda and event summary..."></textarea>
                  </div>
                </div>

                <div class="modal-footer">
                  <button type="button" class="btn btn-secondary" (click)="closeEventModal()">Cancel</button>
                  <button type="submit" class="btn btn-primary" [disabled]="!eventForm.title">
                    {{ isEditingEvent ? 'Save Changes' : 'Create Event' }}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: ATTENDANCE & ROSTER -->
      @if (showAttendanceModal) {
        <div class="modal-backdrop" (click)="closeAttendanceModal()">
          <div class="modal-box modal-lg" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <div>
                <h3>Participant Roster & Attendance</h3>
                <small class="text-muted">{{ selectedEvent?.title }} ({{ selectedEvent?.currentRegisteredCount }} registered)</small>
              </div>
              <button type="button" class="close-btn" (click)="closeAttendanceModal()">✕</button>
            </div>
            <div class="modal-body">
              <div class="table-responsive">
                <table class="table">
                  <thead>
                    <tr>
                      <th>Member</th>
                      <th>Registered At</th>
                      <th>Status</th>
                      <th>Attendance</th>
                    </tr>
                  </thead>
                  <tbody>
                    @for (reg of registrations(); track reg.id) {
                      <tr>
                        <td>
                          <strong>{{ reg.memberName }}</strong>
                          <span class="text-xs text-muted block">{{ reg.membershipNumber }} • {{ reg.memberEmail }}</span>
                        </td>
                        <td class="text-xs">{{ reg.registrationDateUtc | date:'short' }}</td>
                        <td>
                          <span class="badge" [ngClass]="getRegBadgeClass(reg.status)">{{ reg.status }}</span>
                        </td>
                        <td>
                          <div class="attendance-actions">
                            <button
                              type="button"
                              class="btn btn-sm btn-outline success"
                              [disabled]="reg.status === 'Attended'"
                              (click)="markAttendance(reg, true)"
                            >
                              ✓ Present
                            </button>
                            <button
                              type="button"
                              class="btn btn-sm btn-outline danger"
                              [disabled]="reg.status === 'Absent'"
                              (click)="markAttendance(reg, false)"
                            >
                              ✕ Absent
                            </button>
                          </div>
                        </td>
                      </tr>
                    } @empty {
                      <tr><td colspan="4" class="text-center py-4 text-muted">No members registered yet.</td></tr>
                    }
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      }

      <!-- MODAL: CREATE / EDIT READING PROGRAM -->
      @if (showProgramModal) {
        <div class="modal-backdrop" (click)="closeProgramModal()">
          <div class="modal-box" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ isEditingProgram ? 'Edit Reading Program' : 'Create Reading Program' }}</h3>
              <button type="button" class="close-btn" (click)="closeProgramModal()">✕</button>
            </div>
            <div class="modal-body">
              <form (ngSubmit)="saveProgram()">
                <div class="form-group mb-3">
                  <label>Program Title <span class="required">*</span></label>
                  <input type="text" class="form-control" [(ngModel)]="programForm.title" name="pTitle" required placeholder="e.g. Summer Reading Challenge 2026" />
                </div>

                <div class="form-grid mb-3">
                  <div class="form-group">
                    <label>Goal Metric</label>
                    <select class="form-control" [(ngModel)]="programForm.goalType" name="pGoalType">
                      <option value="BooksCount">Books Read</option>
                      <option value="PagesCount">Pages Read</option>
                      <option value="MinutesRead">Minutes Read</option>
                    </select>
                  </div>

                  <div class="form-group">
                    <label>Target Goal <span class="required">*</span></label>
                    <input type="number" class="form-control" [(ngModel)]="programForm.targetGoal" name="pTarget" min="1" required />
                  </div>
                </div>

                <div class="form-grid mb-3">
                  <div class="form-group">
                    <label>Start Date</label>
                    <input type="date" class="form-control" [(ngModel)]="progStartLocal" name="pStart" required />
                  </div>

                  <div class="form-group">
                    <label>End Date</label>
                    <input type="date" class="form-control" [(ngModel)]="progEndLocal" name="pEnd" required />
                  </div>
                </div>

                <div class="form-group mb-3">
                  <label>Description</label>
                  <textarea class="form-control" rows="3" [(ngModel)]="programForm.description" name="pDesc" placeholder="Rules and objectives..."></textarea>
                </div>

                <div class="modal-footer">
                  <button type="button" class="btn btn-secondary" (click)="closeProgramModal()">Cancel</button>
                  <button type="submit" class="btn btn-primary" [disabled]="!programForm.title">
                    {{ isEditingProgram ? 'Save Changes' : 'Create Program' }}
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
    .events-dashboard-container {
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

    .subtitle { color: #64748b; font-size: 0.925rem; margin: 0; }
    .header-actions { display: flex; gap: 0.75rem; }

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
    .btn-outline.success { color: #166534; border-color: #86efac; }
    .btn-outline.warning { color: #854d0e; border-color: #fde047; }
    .btn-outline.danger { color: #991b1b; border-color: #fca5a5; }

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
    .kpi-icon { font-size: 2rem; padding: 0.75rem; border-radius: 0.5rem; background: #f8fafc; }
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
    .tab-link.active { color: #2563eb; border-bottom-color: #2563eb; }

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
    .filter-group { display: flex; flex-direction: column; gap: 0.25rem; }
    .filter-group label { font-size: 0.75rem; font-weight: 600; color: #475569; }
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

    .capacity-cell { width: 140px; }
    .progress-bar-bg { height: 6px; background: #e2e8f0; border-radius: 3px; margin: 0.25rem 0; overflow: hidden; }
    .progress-bar-fill { height: 100%; background: #2563eb; }

    .status-badge { display: inline-block; padding: 0.2rem 0.5rem; border-radius: 0.25rem; font-size: 0.75rem; font-weight: 600; }
    .status-published { background: #dcfce7; color: #166534; }
    .status-draft { background: #f1f5f9; color: #475569; }
    .status-cancelled { background: #fee2e2; color: #991b1b; }
    .status-completed { background: #e0f2fe; color: #075985; }

    .action-buttons { display: flex; gap: 0.35rem; align-items: center; }
    .btn-icon-action {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 0.375rem;
      padding: 0.3rem 0.45rem;
      cursor: pointer;
      font-size: 0.9rem;
    }
    .btn-icon-action:hover { background: #e2e8f0; }

    .pagination-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 1rem;
      background: #f8fafc;
      border-top: 1px solid #e2e8f0;
    }

    /* Reading Programs Grid */
    .programs-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(360px, 1fr));
      gap: 1.25rem;
    }
    .program-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }
    .program-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 0.75rem; }
    .program-title { font-size: 1.1rem; font-weight: 700; color: #0f172a; margin: 0 0 0.25rem 0; }
    .program-actions { display: flex; gap: 0.35rem; flex-wrap: wrap; }
    .program-desc { font-size: 0.85rem; color: #64748b; margin-bottom: 1rem; flex: 1; }
    .program-stats { display: flex; justify-content: space-between; background: #f8fafc; padding: 0.75rem; border-radius: 0.375rem; margin-bottom: 0.75rem; }
    .stat-item { text-align: center; }
    .stat-label { font-size: 0.7rem; color: #64748b; text-transform: uppercase; display: block; }
    .stat-value { font-size: 0.95rem; color: #0f172a; }

    /* Modals */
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
    .modal-lg { max-width: 760px; }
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
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0.875rem; }
    .full-width { grid-column: 1 / -1; }
    .required { color: #dc2626; }
    .attendance-actions { display: flex; gap: 0.35rem; }
  `]
})
export class EventsDashboardComponent implements OnInit {
  readonly service = inject(EventsService);
  private readonly toast = inject(ToastService);

  activeTab: 'events' | 'programs' = 'events';

  // State Signals
  stats = signal<EventsDashboardStatsDto | null>(null);
  events = signal<LibraryEventDto[]>([]);
  programs = signal<ReadingProgramDto[]>([]);
  registrations = signal<EventRegistrationDto[]>([]);

  totalEventsCount = signal<number>(0);
  currentPage = signal<number>(1);
  totalPages = signal<number>(1);
  pageSize = 10;

  // Filters
  filterSearch = '';
  filterCategory = '';
  filterType = '';
  filterStatus = '';

  // Event Modals
  showEventModal = false;
  isEditingEvent = false;
  editingEventId: string | null = null;
  eventForm: CreateLibraryEventRequest = this.getEmptyEventForm();
  eventStartLocal = '';
  eventEndLocal = '';

  // Attendance Roster Modal
  showAttendanceModal = false;
  selectedEvent: LibraryEventDto | null = null;

  // Reading Program Modals
  showProgramModal = false;
  isEditingProgram = false;
  editingProgramId: string | null = null;
  programForm: CreateReadingProgramRequest = this.getEmptyProgramForm();
  progStartLocal = '';
  progEndLocal = '';

  ngOnInit(): void {
    this.loadAllData();
  }

  setTab(tab: 'events' | 'programs'): void {
    this.activeTab = tab;
  }

  loadAllData(): void {
    this.loadStats();
    this.loadEvents();
    this.loadPrograms();
  }

  loadStats(): void {
    this.service.getEventsStats().subscribe({
      next: (res) => this.stats.set(res),
      error: () => this.toast.error('Failed to load events dashboard statistics.')
    });
  }

  loadEvents(): void {
    const filter: Partial<LibraryEventFilterRequest> = {
      searchTerm: this.filterSearch || undefined,
      category: this.filterCategory || undefined,
      eventType: this.filterType || undefined,
      status: this.filterStatus || undefined,
      pageNumber: this.currentPage(),
      pageSize: this.pageSize
    };

    this.service.getEvents(filter).subscribe({
      next: (res: PagedList<LibraryEventDto>) => {
        this.events.set(res.items);
        this.totalEventsCount.set(res.totalCount);
        this.totalPages.set(res.totalPages);
      },
      error: () => this.toast.error('Failed to load library events.')
    });
  }

  loadPrograms(): void {
    this.service.getReadingPrograms().subscribe({
      next: (res: PagedList<ReadingProgramDto>) => {
        this.programs.set(res.items);
      },
      error: () => this.toast.error('Failed to load reading programs.')
    });
  }

  applyFilters(): void {
    this.currentPage.set(1);
    this.loadEvents();
  }

  resetFilters(): void {
    this.filterSearch = '';
    this.filterCategory = '';
    this.filterType = '';
    this.filterStatus = '';
    this.currentPage.set(1);
    this.loadEvents();
  }

  goToPage(page: number): void {
    this.currentPage.set(page);
    this.loadEvents();
  }

  // Event Handlers
  openCreateEventModal(): void {
    this.isEditingEvent = false;
    this.editingEventId = null;
    this.eventForm = this.getEmptyEventForm();
    const now = new Date();
    const later = new Date(now.getTime() + 2 * 3600000);
    this.eventStartLocal = now.toISOString().slice(0, 16);
    this.eventEndLocal = later.toISOString().slice(0, 16);
    this.showEventModal = true;
  }

  openEditEventModal(evt: LibraryEventDto): void {
    this.isEditingEvent = true;
    this.editingEventId = evt.id;
    this.eventForm = {
      branchId: evt.branchId,
      title: evt.title,
      description: evt.description,
      category: evt.category,
      eventType: evt.eventType,
      venue: evt.venue,
      bannerImageUrl: evt.bannerImageUrl,
      organizerName: evt.organizerName,
      startDateTimeUtc: evt.startDateTimeUtc,
      endDateTimeUtc: evt.endDateTimeUtc,
      maxCapacity: evt.maxCapacity,
      isPublic: evt.isPublic,
      isRegistrationRequired: evt.isRegistrationRequired,
      allowWaitlist: evt.allowWaitlist,
      eligibilityNotes: evt.eligibilityNotes,
      allowedMembershipTypeIds: evt.allowedMembershipTypeIds
    };
    this.eventStartLocal = evt.startDateTimeUtc ? new Date(evt.startDateTimeUtc).toISOString().slice(0, 16) : '';
    this.eventEndLocal = evt.endDateTimeUtc ? new Date(evt.endDateTimeUtc).toISOString().slice(0, 16) : '';
    this.showEventModal = true;
  }

  closeEventModal(): void {
    this.showEventModal = false;
  }

  saveEvent(): void {
    this.eventForm.startDateTimeUtc = new Date(this.eventStartLocal).toISOString();
    this.eventForm.endDateTimeUtc = new Date(this.eventEndLocal).toISOString();

    if (this.isEditingEvent && this.editingEventId) {
      this.service.updateEvent(this.editingEventId, this.eventForm).subscribe({
        next: () => {
          this.toast.success('Event updated successfully.');
          this.closeEventModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to update event.')
      });
    } else {
      this.service.createEvent(this.eventForm).subscribe({
        next: () => {
          this.toast.success('Event created in Draft state.');
          this.closeEventModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to create event.')
      });
    }
  }

  publishEvent(evt: LibraryEventDto): void {
    this.service.publishEvent(evt.id).subscribe({
      next: () => {
        this.toast.success(`Published "${evt.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to publish event.')
    });
  }

  cancelEvent(evt: LibraryEventDto): void {
    const reason = prompt(`Enter cancellation reason for "${evt.title}":`);
    if (reason === null) return;

    this.service.cancelEvent(evt.id, reason).subscribe({
      next: () => {
        this.toast.success(`Event "${evt.title}" has been cancelled.`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to cancel event.')
    });
  }

  deleteEvent(evt: LibraryEventDto): void {
    if (!confirm(`Are you sure you want to delete "${evt.title}"?`)) return;

    this.service.deleteEvent(evt.id).subscribe({
      next: () => {
        this.toast.success(`Deleted "${evt.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to delete event.')
    });
  }

  // Attendance Roster
  openAttendanceModal(evt: LibraryEventDto): void {
    this.selectedEvent = evt;
    this.service.getEventRegistrations(evt.id).subscribe({
      next: (res: PagedList<EventRegistrationDto>) => {
        this.registrations.set(res.items);
        this.showAttendanceModal = true;
      },
      error: () => this.toast.error('Failed to load participant roster.')
    });
  }

  closeAttendanceModal(): void {
    this.showAttendanceModal = false;
    this.selectedEvent = null;
    this.loadAllData();
  }

  markAttendance(reg: EventRegistrationDto, isPresent: boolean): void {
    if (!this.selectedEvent) return;

    this.service.markAttendance(this.selectedEvent.id, {
      memberId: reg.memberId,
      eventRegistrationId: reg.id,
      isPresent: isPresent
    }).subscribe({
      next: () => {
        this.toast.success(`Attendance recorded for ${reg.memberName}.`);
        reg.status = isPresent ? 'Attended' : 'Absent';
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to record attendance.')
    });
  }

  // Reading Programs Handlers
  openCreateProgramModal(): void {
    this.isEditingProgram = false;
    this.editingProgramId = null;
    this.programForm = this.getEmptyProgramForm();
    const now = new Date();
    const end = new Date(now.getTime() + 90 * 86400000);
    this.progStartLocal = now.toISOString().slice(0, 10);
    this.progEndLocal = end.toISOString().slice(0, 10);
    this.showProgramModal = true;
  }

  openEditProgramModal(prog: ReadingProgramDto): void {
    this.isEditingProgram = true;
    this.editingProgramId = prog.id;
    this.programForm = {
      branchId: prog.branchId,
      title: prog.title,
      description: prog.description,
      goalType: prog.goalType,
      targetGoal: prog.targetGoal,
      startDateUtc: prog.startDateUtc,
      endDateUtc: prog.endDateUtc
    };
    this.progStartLocal = prog.startDateUtc ? new Date(prog.startDateUtc).toISOString().slice(0, 10) : '';
    this.progEndLocal = prog.endDateUtc ? new Date(prog.endDateUtc).toISOString().slice(0, 10) : '';
    this.showProgramModal = true;
  }

  closeProgramModal(): void {
    this.showProgramModal = false;
  }

  saveProgram(): void {
    this.programForm.startDateUtc = new Date(this.progStartLocal).toISOString();
    this.programForm.endDateUtc = new Date(this.progEndLocal).toISOString();

    if (this.isEditingProgram && this.editingProgramId) {
      this.service.updateReadingProgram(this.editingProgramId, this.programForm).subscribe({
        next: () => {
          this.toast.success('Reading program updated.');
          this.closeProgramModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to update reading program.')
      });
    } else {
      this.service.createReadingProgram(this.programForm).subscribe({
        next: () => {
          this.toast.success('Reading program created.');
          this.closeProgramModal();
          this.loadAllData();
        },
        error: (err) => this.toast.error(err.error?.detail || 'Failed to create reading program.')
      });
    }
  }

  activateProgram(prog: ReadingProgramDto): void {
    this.service.activateReadingProgram(prog.id).subscribe({
      next: () => {
        this.toast.success(`Program "${prog.title}" is now Active.`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to activate program.')
    });
  }

  closeProgram(prog: ReadingProgramDto): void {
    this.service.closeReadingProgram(prog.id).subscribe({
      next: () => {
        this.toast.success(`Program "${prog.title}" has been closed.`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to close program.')
    });
  }

  deleteProgram(prog: ReadingProgramDto): void {
    if (!confirm(`Permanently delete reading program "${prog.title}"?`)) return;

    this.service.deleteReadingProgram(prog.id).subscribe({
      next: () => {
        this.toast.success(`Deleted "${prog.title}".`);
        this.loadAllData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to delete program.')
    });
  }

  // Helpers
  private getEmptyEventForm(): CreateLibraryEventRequest {
    return {
      branchId: '00000000-0000-0000-0000-000000000000',
      title: '',
      description: '',
      category: 'General',
      eventType: 'InPerson',
      venue: '',
      bannerImageUrl: '',
      organizerName: '',
      startDateTimeUtc: '',
      endDateTimeUtc: '',
      maxCapacity: 50,
      isPublic: true,
      isRegistrationRequired: true,
      allowWaitlist: true
    };
  }

  private getEmptyProgramForm(): CreateReadingProgramRequest {
    return {
      title: '',
      description: '',
      goalType: 'BooksCount',
      targetGoal: 10,
      startDateUtc: '',
      endDateUtc: ''
    };
  }

  getStatusBadgeClass(status?: string): string {
    switch (status?.toUpperCase()) {
      case 'PUBLISHED': return 'status-published';
      case 'CANCELLED': return 'status-cancelled';
      case 'COMPLETED': return 'status-completed';
      default: return 'status-draft';
    }
  }

  getRegBadgeClass(status?: string): string {
    switch (status?.toUpperCase()) {
      case 'ATTENDED': return 'badge-success';
      case 'ABSENT': return 'badge-danger';
      case 'WAITLISTED': return 'badge-warning';
      case 'CANCELLED': return 'badge-secondary';
      default: return 'badge-info';
    }
  }
}
