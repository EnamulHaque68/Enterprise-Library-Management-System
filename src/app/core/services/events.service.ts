import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  LibraryEventDto,
  LibraryEventDetailDto,
  CreateLibraryEventRequest,
  UpdateLibraryEventRequest,
  LibraryEventFilterRequest,
  EventRegistrationDto,
  RegisterForEventRequest,
  CancelEventRegistrationRequest,
  EventAttendanceDto,
  MarkAttendanceRequest,
  ReadingProgramDto,
  ReadingProgramDetailDto,
  CreateReadingProgramRequest,
  UpdateReadingProgramRequest,
  ReadingProgramFilterRequest,
  ReadingProgramEnrollmentDto,
  EnrollInReadingProgramRequest,
  ReadingProgressLogDto,
  LogReadingProgressRequest,
  EventsDashboardStatsDto,
  PagedList
} from '../models/events.models';

@Injectable({
  providedIn: 'root'
})
export class EventsService {
  private readonly http = inject(HttpClient);
  private readonly eventsUrl = '/api/v1/events';
  private readonly programsUrl = '/api/v1/reading-programs';

  // --- Events API ---

  getEvents(filter?: Partial<LibraryEventFilterRequest>): Observable<PagedList<LibraryEventDto>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.category) params = params.set('category', filter.category);
      if (filter.eventType) params = params.set('eventType', filter.eventType);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.fromDateUtc) params = params.set('fromDateUtc', filter.fromDateUtc);
      if (filter.toDateUtc) params = params.set('toDateUtc', filter.toDateUtc);
      if (filter.publicOnly !== undefined) params = params.set('publicOnly', filter.publicOnly.toString());
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<LibraryEventDto>>(this.eventsUrl, { params });
  }

  getEventById(id: string): Observable<LibraryEventDetailDto> {
    return this.http.get<LibraryEventDetailDto>(`${this.eventsUrl}/${id}`);
  }

  createEvent(request: CreateLibraryEventRequest): Observable<LibraryEventDetailDto> {
    return this.http.post<LibraryEventDetailDto>(this.eventsUrl, request);
  }

  updateEvent(id: string, request: UpdateLibraryEventRequest): Observable<LibraryEventDetailDto> {
    return this.http.put<LibraryEventDetailDto>(`${this.eventsUrl}/${id}`, request);
  }

  deleteEvent(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.eventsUrl}/${id}`);
  }

  publishEvent(id: string): Observable<LibraryEventDetailDto> {
    return this.http.post<LibraryEventDetailDto>(`${this.eventsUrl}/${id}/publish`, {});
  }

  cancelEvent(id: string, reason?: string): Observable<LibraryEventDetailDto> {
    return this.http.post<LibraryEventDetailDto>(`${this.eventsUrl}/${id}/cancel`, { cancellationReason: reason });
  }

  completeEvent(id: string): Observable<LibraryEventDetailDto> {
    return this.http.post<LibraryEventDetailDto>(`${this.eventsUrl}/${id}/complete`, {});
  }

  registerForEvent(id: string, request: RegisterForEventRequest): Observable<EventRegistrationDto> {
    return this.http.post<EventRegistrationDto>(`${this.eventsUrl}/${id}/register`, request);
  }

  cancelRegistration(registrationId: string, reason?: string): Observable<boolean> {
    return this.http.post<boolean>(`${this.eventsUrl}/registrations/${registrationId}/cancel`, {
      cancellationReason: reason
    });
  }

  getEventRegistrations(id: string, pageNumber: number = 1, pageSize: number = 50): Observable<PagedList<EventRegistrationDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedList<EventRegistrationDto>>(`${this.eventsUrl}/${id}/registrations`, { params });
  }

  markAttendance(id: string, request: MarkAttendanceRequest): Observable<EventAttendanceDto> {
    return this.http.post<EventAttendanceDto>(`${this.eventsUrl}/${id}/attendance`, request);
  }

  getEventAttendance(id: string): Observable<EventAttendanceDto[]> {
    return this.http.get<EventAttendanceDto[]>(`${this.eventsUrl}/${id}/attendance`);
  }

  getEventsStats(): Observable<EventsDashboardStatsDto> {
    return this.http.get<EventsDashboardStatsDto>(`${this.eventsUrl}/stats`);
  }

  getPublicUpcomingEvents(count: number = 10): Observable<LibraryEventDto[]> {
    const params = new HttpParams().set('count', count.toString());
    return this.http.get<LibraryEventDto[]>(`${this.eventsUrl}/public`, { params });
  }

  getMyRegistrations(): Observable<EventRegistrationDto[]> {
    return this.http.get<EventRegistrationDto[]>(`${this.eventsUrl}/my-registrations`);
  }

  // --- Reading Programs API ---

  getReadingPrograms(filter?: Partial<ReadingProgramFilterRequest>): Observable<PagedList<ReadingProgramDto>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.activeOnly !== undefined) params = params.set('activeOnly', filter.activeOnly.toString());
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<ReadingProgramDto>>(this.programsUrl, { params });
  }

  getReadingProgramById(id: string): Observable<ReadingProgramDetailDto> {
    return this.http.get<ReadingProgramDetailDto>(`${this.programsUrl}/${id}`);
  }

  createReadingProgram(request: CreateReadingProgramRequest): Observable<ReadingProgramDetailDto> {
    return this.http.post<ReadingProgramDetailDto>(this.programsUrl, request);
  }

  updateReadingProgram(id: string, request: UpdateReadingProgramRequest): Observable<ReadingProgramDetailDto> {
    return this.http.put<ReadingProgramDetailDto>(`${this.programsUrl}/${id}`, request);
  }

  deleteReadingProgram(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.programsUrl}/${id}`);
  }

  activateReadingProgram(id: string): Observable<ReadingProgramDetailDto> {
    return this.http.post<ReadingProgramDetailDto>(`${this.programsUrl}/${id}/activate`, {});
  }

  closeReadingProgram(id: string): Observable<ReadingProgramDetailDto> {
    return this.http.post<ReadingProgramDetailDto>(`${this.programsUrl}/${id}/close`, {});
  }

  enrollInReadingProgram(programId: string, request: EnrollInReadingProgramRequest): Observable<ReadingProgramEnrollmentDto> {
    return this.http.post<ReadingProgramEnrollmentDto>(`${this.programsUrl}/${programId}/enroll`, request);
  }

  logReadingProgress(request: LogReadingProgressRequest): Observable<ReadingProgressLogDto> {
    return this.http.post<ReadingProgressLogDto>(`${this.programsUrl}/progress`, request);
  }

  getMyEnrollments(): Observable<ReadingProgramEnrollmentDto[]> {
    return this.http.get<ReadingProgramEnrollmentDto[]>(`${this.programsUrl}/my-enrollments`);
  }

  getProgramEnrollments(programId: string, pageNumber: number = 1, pageSize: number = 50): Observable<PagedList<ReadingProgramEnrollmentDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedList<ReadingProgramEnrollmentDto>>(`${this.programsUrl}/${programId}/enrollments`, { params });
  }
}
