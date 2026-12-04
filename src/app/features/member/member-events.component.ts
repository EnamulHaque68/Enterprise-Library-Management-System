import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EventsService } from '../../core/services/events.service';
import { LibraryEventDto, EventRegistrationDto, PagedList } from '../../core/models/events.models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-member-events',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="member-events-container">
      <header class="section-header">
        <div class="header-titles">
          <h1>Library Events & Workshops</h1>
          <p class="subtitle">Join book discussions, creative writing workshops, tech seminars, and guest author presentations.</p>
        </div>
      </header>

      <!-- Navigation Tabs -->
      <nav class="nav-tabs">
        <button type="button" class="tab-link" [class.active]="activeTab === 'browse'" (click)="setTab('browse')">
          📅 Upcoming Events
        </button>
        <button type="button" class="tab-link" [class.active]="activeTab === 'my'" (click)="setTab('my')">
          🎟️ My Registrations ({{ myRegistrations().length }})
        </button>
      </nav>

      <!-- TAB 1: BROWSE UPCOMING EVENTS -->
      @if (activeTab === 'browse') {
        <section class="events-grid">
          @for (evt of events(); track evt.id) {
            <div class="event-card">
              <div class="card-badge-row">
                <span class="category-badge">{{ evt.category }}</span>
                <span class="type-badge">{{ evt.eventType }}</span>
              </div>

              <h3 class="event-title">{{ evt.title }}</h3>
              <p class="event-desc">{{ evt.description || 'No description provided.' }}</p>

              <div class="event-meta">
                <div class="meta-row">
                  <span>📅</span>
                  <span>{{ evt.startDateTimeUtc | date:'fullDate' }}</span>
                </div>
                <div class="meta-row">
                  <span>⏰</span>
                  <span>{{ evt.startDateTimeUtc | date:'shortTime' }} – {{ evt.endDateTimeUtc | date:'shortTime' }} UTC</span>
                </div>
                <div class="meta-row" *ngIf="evt.venue">
                  <span>📍</span>
                  <span>{{ evt.venue }}</span>
                </div>
              </div>

              <div class="card-footer">
                <div class="capacity-info">
                  <span class="spots-count" [class.full]="evt.isFull">
                    {{ evt.availableSpots > 0 ? evt.availableSpots + ' spots left' : (evt.allowWaitlist ? 'Waitlist open' : 'Full') }}
                  </span>
                  <small class="text-xs text-muted block">{{ evt.currentRegisteredCount }} / {{ evt.maxCapacity }} attendees</small>
                </div>

                <button
                  type="button"
                  class="btn btn-sm btn-primary"
                  [disabled]="isRegistered(evt.id)"
                  (click)="registerForEvent(evt)"
                >
                  {{ isRegistered(evt.id) ? '✓ Registered' : (evt.isFull && evt.allowWaitlist ? 'Join Waitlist' : 'Register') }}
                </button>
              </div>
            </div>
          } @empty {
            <div class="empty-state">
              <span class="empty-icon">📅</span>
              <h3>No Upcoming Events</h3>
              <p>Check back later for new workshops, author talks, and community sessions.</p>
            </div>
          }
        </section>
      }

      <!-- TAB 2: MY REGISTRATIONS -->
      @if (activeTab === 'my') {
        <section class="table-card">
          <div class="table-responsive">
            <table class="table">
              <thead>
                <tr>
                  <th>Event</th>
                  <th>Event Date (UTC)</th>
                  <th>Registered On</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                @for (reg of myRegistrations(); track reg.id) {
                  <tr>
                    <td>
                      <strong>{{ reg.eventTitle }}</strong>
                    </td>
                    <td>
                      <div>{{ reg.eventStartDateUtc | date:'mediumDate' }}</div>
                      <small class="text-muted">{{ reg.eventStartDateUtc | date:'shortTime' }} UTC</small>
                    </td>
                    <td>{{ reg.registrationDateUtc | date:'shortDate' }}</td>
                    <td>
                      <span class="badge" [ngClass]="getBadgeClass(reg.status)">{{ reg.status }}</span>
                    </td>
                    <td>
                      <button
                        *ngIf="reg.status === 'Registered' || reg.status === 'Waitlisted'"
                        type="button"
                        class="btn btn-sm btn-outline danger"
                        (click)="cancelRegistration(reg)"
                      >
                        Cancel Registration
                      </button>
                    </td>
                  </tr>
                } @empty {
                  <tr>
                    <td colspan="5" class="text-center py-6 text-muted">
                      You are not registered for any upcoming events.
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }
    </div>
  `,
  styles: [`
    .member-events-container {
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

    .events-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
      gap: 1.25rem;
    }

    .event-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      transition: transform 0.15s, box-shadow 0.15s;
    }
    .event-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1);
    }

    .card-badge-row { display: flex; justify-content: space-between; margin-bottom: 0.75rem; }
    .category-badge {
      background: #dbeafe;
      color: #1e40af;
      padding: 0.2rem 0.5rem;
      border-radius: 0.25rem;
      font-size: 0.75rem;
      font-weight: 600;
    }
    .type-badge {
      background: #f1f5f9;
      color: #475569;
      padding: 0.2rem 0.5rem;
      border-radius: 0.25rem;
      font-size: 0.75rem;
      font-weight: 500;
    }

    .event-title {
      font-size: 1.1rem;
      font-weight: 700;
      color: #0f172a;
      margin: 0 0 0.5rem 0;
    }
    .event-desc {
      font-size: 0.85rem;
      color: #64748b;
      margin-bottom: 1rem;
      display: -webkit-box;
      -webkit-line-clamp: 3;
      -webkit-box-orient: vertical;
      overflow: hidden;
      flex: 1;
    }

    .event-meta {
      background: #f8fafc;
      padding: 0.75rem;
      border-radius: 0.375rem;
      margin-bottom: 1rem;
      display: flex;
      flex-direction: column;
      gap: 0.35rem;
    }
    .meta-row { display: flex; align-items: center; gap: 0.5rem; font-size: 0.825rem; color: #334155; }

    .card-footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding-top: 0.75rem;
      border-top: 1px solid #f1f5f9;
    }
    .spots-count { font-size: 0.85rem; font-weight: 600; color: #166534; }
    .spots-count.full { color: #b45309; }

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
    }
    .btn-primary { background: #2563eb; color: #fff; }
    .btn-outline { background: transparent; border-color: #cbd5e1; color: #334155; }
    .btn-outline.danger { color: #991b1b; border-color: #fca5a5; }
    .btn-sm { padding: 0.35rem 0.7rem; font-size: 0.8rem; }

    .table-card {
      background: #fff;
      border-radius: 0.5rem;
      border: 1px solid #e2e8f0;
      overflow: hidden;
    }
    .table-responsive { overflow-x: auto; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .table th { background: #f8fafc; padding: 0.75rem 1rem; text-align: left; font-weight: 600; color: #475569; border-bottom: 1px solid #e2e8f0; }
    .table td { padding: 0.75rem 1rem; border-bottom: 1px solid #f1f5f9; vertical-align: middle; }

    .badge-success { background: #dcfce7; color: #166534; padding: 0.2rem 0.5rem; border-radius: 0.25rem; }
    .badge-warning { background: #fef9c3; color: #854d0e; padding: 0.2rem 0.5rem; border-radius: 0.25rem; }
    .badge-secondary { background: #f1f5f9; color: #64748b; padding: 0.2rem 0.5rem; border-radius: 0.25rem; }

    .empty-state {
      grid-column: 1 / -1;
      text-align: center;
      padding: 4rem 1rem;
      color: #64748b;
    }
    .empty-icon { font-size: 3rem; display: block; margin-bottom: 0.5rem; }
  `]
})
export class MemberEventsComponent implements OnInit {
  private readonly service = inject(EventsService);
  private readonly toast = inject(ToastService);

  activeTab: 'browse' | 'my' = 'browse';
  events = signal<LibraryEventDto[]>([]);
  myRegistrations = signal<EventRegistrationDto[]>([]);

  ngOnInit(): void {
    this.loadData();
  }

  setTab(tab: 'browse' | 'my'): void {
    this.activeTab = tab;
  }

  loadData(): void {
    this.service.getEvents({ status: 'Published', publicOnly: false, pageSize: 50 }).subscribe({
      next: (res: PagedList<LibraryEventDto>) => this.events.set(res.items),
      error: () => this.toast.error('Failed to load library events.')
    });

    this.service.getMyRegistrations().subscribe({
      next: (res) => this.myRegistrations.set(res),
      error: () => this.toast.error('Failed to load your event registrations.')
    });
  }

  isRegistered(eventId: string): boolean {
    return this.myRegistrations().some(r => r.libraryEventId === eventId && (r.status === 'Registered' || r.status === 'Waitlisted'));
  }

  registerForEvent(evt: LibraryEventDto): void {
    this.service.registerForEvent(evt.id, { libraryEventId: evt.id }).subscribe({
      next: (res) => {
        this.toast.success(`Registered for "${evt.title}" (${res.status})!`);
        this.loadData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to register for event.')
    });
  }

  cancelRegistration(reg: EventRegistrationDto): void {
    if (!confirm(`Cancel your registration for "${reg.eventTitle}"?`)) return;

    this.service.cancelRegistration(reg.id, 'Cancelled by patron in portal').subscribe({
      next: () => {
        this.toast.success('Registration cancelled.');
        this.loadData();
      },
      error: (err) => this.toast.error(err.error?.detail || 'Failed to cancel registration.')
    });
  }

  getBadgeClass(status?: string): string {
    switch (status?.toUpperCase()) {
      case 'REGISTERED': case 'ATTENDED': return 'badge-success';
      case 'WAITLISTED': return 'badge-warning';
      default: return 'badge-secondary';
    }
  }
}
