import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { EventsService } from './events.service';
import {
  LibraryEventDto,
  LibraryEventDetailDto,
  CreateLibraryEventRequest,
  EventRegistrationDto,
  EventsDashboardStatsDto,
  ReadingProgramDto,
  ReadingProgressLogDto,
  LogReadingProgressRequest,
  EventAttendanceDto,
  PagedList
} from '../models/events.models';

describe('EventsService', () => {
  let service: EventsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        EventsService
      ]
    });

    service = TestBed.inject(EventsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should query events with filters', () => {
    const mockEvents: PagedList<LibraryEventDto> = {
      items: [
        {
          id: 'ev-1',
          tenantId: 'tenant-1',
          branchId: 'branch-1',
          title: 'Author Talk with Jane Doe',
          category: 'Adult',
          eventType: 'InPerson',
          venue: 'Auditorium',
          startDateTimeUtc: '2026-12-01T10:00:00Z',
          endDateTimeUtc: '2026-12-01T12:00:00Z',
          maxCapacity: 50,
          currentRegisteredCount: 20,
          currentAttendedCount: 0,
          availableSpots: 30,
          isFull: false,
          status: 'Published',
          isPublished: true,
          isPublic: true,
          isRegistrationRequired: true,
          allowWaitlist: true,
          createdAtUtc: '2026-11-28T00:00:00Z'
        }
      ],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getEvents({ status: 'Published', pageNumber: 1, pageSize: 10 }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].title).toBe('Author Talk with Jane Doe');
      expect(res.items[0].status).toBe('Published');
    });

    const req = httpMock.expectOne(request =>
      request.url === '/api/v1/events' &&
      request.params.get('status') === 'Published' &&
      request.params.get('pageNumber') === '1'
    );
    expect(req.request.method).toBe('GET');
    req.flush(mockEvents);
  });

  it('should get event by ID', () => {
    const mockDetail: LibraryEventDetailDto = {
      id: 'ev-1',
      tenantId: 'tenant-1',
      branchId: 'branch-1',
      title: 'Robotics Workshop',
      description: 'Hands on robotics',
      category: 'Teens',
      eventType: 'InPerson',
      venue: 'Lab 2',
      startDateTimeUtc: '2026-12-05T14:00:00Z',
      endDateTimeUtc: '2026-12-05T16:00:00Z',
      maxCapacity: 15,
      currentRegisteredCount: 10,
      currentAttendedCount: 0,
      availableSpots: 5,
      isFull: false,
      status: 'Published',
      isPublished: true,
      isPublic: true,
      isRegistrationRequired: true,
      allowWaitlist: true,
      attendanceRatePercentage: 0,
      recentRegistrations: [],
      createdAtUtc: '2026-11-28T00:00:00Z'
    };

    service.getEventById('ev-1').subscribe(res => {
      expect(res.id).toBe('ev-1');
      expect(res.title).toBe('Robotics Workshop');
    });

    const req = httpMock.expectOne('/api/v1/events/ev-1');
    expect(req.request.method).toBe('GET');
    req.flush(mockDetail);
  });

  it('should create event', () => {
    const newEventReq: CreateLibraryEventRequest = {
      branchId: 'branch-1',
      title: 'Chess Tournament',
      category: 'General',
      eventType: 'InPerson',
      startDateTimeUtc: '2026-12-10T10:00:00Z',
      endDateTimeUtc: '2026-12-10T16:00:00Z',
      maxCapacity: 32,
      isPublic: true,
      isRegistrationRequired: true,
      allowWaitlist: true
    };

    const mockCreated: LibraryEventDetailDto = {
      id: 'ev-new',
      tenantId: 'tenant-1',
      branchId: 'branch-1',
      title: 'Chess Tournament',
      category: 'General',
      eventType: 'InPerson',
      startDateTimeUtc: '2026-12-10T10:00:00Z',
      endDateTimeUtc: '2026-12-10T16:00:00Z',
      maxCapacity: 32,
      currentRegisteredCount: 0,
      currentAttendedCount: 0,
      availableSpots: 32,
      isFull: false,
      status: 'Draft',
      isPublished: false,
      isPublic: true,
      isRegistrationRequired: true,
      allowWaitlist: true,
      attendanceRatePercentage: 0,
      recentRegistrations: [],
      createdAtUtc: '2026-11-28T00:00:00Z'
    };

    service.createEvent(newEventReq).subscribe(res => {
      expect(res.id).toBe('ev-new');
      expect(res.status).toBe('Draft');
    });

    const req = httpMock.expectOne('/api/v1/events');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newEventReq);
    req.flush(mockCreated);
  });

  it('should publish event', () => {
    const mockPublished: LibraryEventDetailDto = {
      id: 'ev-1',
      tenantId: 'tenant-1',
      branchId: 'branch-1',
      title: 'Chess Tournament',
      category: 'General',
      eventType: 'InPerson',
      startDateTimeUtc: '2026-12-10T10:00:00Z',
      endDateTimeUtc: '2026-12-10T16:00:00Z',
      maxCapacity: 32,
      currentRegisteredCount: 0,
      currentAttendedCount: 0,
      availableSpots: 32,
      isFull: false,
      status: 'Published',
      isPublished: true,
      isPublic: true,
      isRegistrationRequired: true,
      allowWaitlist: true,
      attendanceRatePercentage: 0,
      recentRegistrations: [],
      createdAtUtc: '2026-11-28T00:00:00Z'
    };

    service.publishEvent('ev-1').subscribe(res => {
      expect(res.status).toBe('Published');
      expect(res.isPublished).toBe(true);
    });

    const req = httpMock.expectOne('/api/v1/events/ev-1/publish');
    expect(req.request.method).toBe('POST');
    req.flush(mockPublished);
  });

  it('should register for event', () => {
    const mockReg: EventRegistrationDto = {
      id: 'reg-1',
      tenantId: 'tenant-1',
      libraryEventId: 'ev-1',
      eventTitle: 'Chess Tournament',
      eventStartDateUtc: '2026-12-10T10:00:00Z',
      memberId: 'mem-1',
      memberName: 'John Smith',
      memberEmail: 'john@example.com',
      membershipNumber: 'M-101',
      registrationDateUtc: '2026-11-28T12:00:00Z',
      status: 'Registered'
    };

    service.registerForEvent('ev-1', { libraryEventId: 'ev-1', memberId: 'mem-1' }).subscribe(res => {
      expect(res.status).toBe('Registered');
      expect(res.memberName).toBe('John Smith');
    });

    const req = httpMock.expectOne('/api/v1/events/ev-1/register');
    expect(req.request.method).toBe('POST');
    req.flush(mockReg);
  });

  it('should fetch event attendance list', () => {
    const mockAttendance: EventAttendanceDto[] = [
      {
        id: 'att-1',
        tenantId: 'tenant-1',
        libraryEventId: 'ev-1',
        eventTitle: 'Chess Tournament',
        memberId: 'mem-1',
        memberName: 'John Smith',
        membershipNumber: 'M-101',
        attendanceTimeUtc: '2026-12-10T10:15:00Z',
        isPresent: true
      }
    ];

    service.getEventAttendance('ev-1').subscribe(res => {
      expect(res.length).toBe(1);
      expect(res[0].isPresent).toBe(true);
    });

    const req = httpMock.expectOne('/api/v1/events/ev-1/attendance');
    expect(req.request.method).toBe('GET');
    req.flush(mockAttendance);
  });

  it('should query reading programs', () => {
    const mockPrograms: PagedList<ReadingProgramDto> = {
      items: [
        {
          id: 'prog-1',
          tenantId: 'tenant-1',
          title: 'Summer Reading Challenge 2026',
          goalType: 'BooksCount',
          targetGoal: 10,
          startDateUtc: '2026-06-01T00:00:00Z',
          endDateUtc: '2026-08-31T00:00:00Z',
          status: 'Active',
          isActive: true,
          enrolledMembersCount: 45,
          completedMembersCount: 12,
          createdAtUtc: '2026-11-28T00:00:00Z'
        }
      ],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getReadingPrograms({ status: 'Active' }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].title).toBe('Summer Reading Challenge 2026');
      expect(res.items[0].status).toBe('Active');
    });

    const req = httpMock.expectOne(request =>
      request.url === '/api/v1/reading-programs' &&
      request.params.get('status') === 'Active'
    );
    expect(req.request.method).toBe('GET');
    req.flush(mockPrograms);
  });

  it('should log reading progress', () => {
    const logReq: LogReadingProgressRequest = {
      readingProgramEnrollmentId: 'enroll-1',
      progressUnits: 3,
      bookTitle: 'The Hobbit',
      authorName: 'J.R.R. Tolkien',
      notes: 'Finished reading chapter 5.'
    };

    const mockLog: ReadingProgressLogDto = {
      id: 'log-1',
      tenantId: 'tenant-1',
      readingProgramEnrollmentId: 'enroll-1',
      memberId: 'mem-1',
      bookTitle: 'The Hobbit',
      authorName: 'J.R.R. Tolkien',
      logDateUtc: '2026-11-28T00:00:00Z',
      progressUnits: 3,
      notes: 'Finished reading chapter 5.'
    };

    service.logReadingProgress(logReq).subscribe(res => {
      expect(res.progressUnits).toBe(3);
      expect(res.bookTitle).toBe('The Hobbit');
    });

    const req = httpMock.expectOne('/api/v1/reading-programs/progress');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(logReq);
    req.flush(mockLog);
  });

  it('should fetch dashboard stats', () => {
    const mockStats: EventsDashboardStatsDto = {
      totalEvents: 10,
      upcomingEvents: 4,
      completedEvents: 5,
      totalRegistrations: 120,
      totalAttended: 105,
      activeReadingPrograms: 2,
      enrolledInPrograms: 50,
      totalBooksLogged: 320
    };

    service.getEventsStats().subscribe(res => {
      expect(res.totalEvents).toBe(10);
      expect(res.totalRegistrations).toBe(120);
    });

    const req = httpMock.expectOne('/api/v1/events/stats');
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });
});
