export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface LibraryEventDto {
  id: string;
  tenantId: string;
  branchId: string;
  branchName?: string;
  title: string;
  description?: string;
  category: string;
  eventType: string;
  venue?: string;
  bannerImageUrl?: string;
  organizerName?: string;
  startDateTimeUtc: string;
  endDateTimeUtc: string;
  registrationOpenDateUtc?: string;
  registrationCloseDateUtc?: string;
  maxCapacity: number;
  currentRegisteredCount: number;
  currentAttendedCount: number;
  availableSpots: number;
  isFull: boolean;
  status: string;
  isPublished: boolean;
  isPublic: boolean;
  isRegistrationRequired: boolean;
  allowWaitlist: boolean;
  eligibilityNotes?: string;
  allowedMembershipTypeIds?: string;
  createdAtUtc: string;
}

export interface LibraryEventDetailDto extends LibraryEventDto {
  attendanceRatePercentage: number;
  recentRegistrations: EventRegistrationDto[];
}

export interface CreateLibraryEventRequest {
  branchId: string;
  title: string;
  description?: string;
  category: string;
  eventType: string;
  venue?: string;
  bannerImageUrl?: string;
  organizerName?: string;
  startDateTimeUtc: string;
  endDateTimeUtc: string;
  registrationOpenDateUtc?: string;
  registrationCloseDateUtc?: string;
  maxCapacity: number;
  isPublic: boolean;
  isRegistrationRequired: boolean;
  allowWaitlist: boolean;
  eligibilityNotes?: string;
  allowedMembershipTypeIds?: string;
}

export interface UpdateLibraryEventRequest extends CreateLibraryEventRequest {}

export interface LibraryEventFilterRequest {
  searchTerm?: string;
  branchId?: string;
  category?: string;
  eventType?: string;
  status?: string;
  fromDateUtc?: string;
  toDateUtc?: string;
  publicOnly?: boolean;
  pageNumber: number;
  pageSize: number;
}

export interface EventRegistrationDto {
  id: string;
  tenantId: string;
  libraryEventId: string;
  eventTitle: string;
  eventStartDateUtc: string;
  memberId: string;
  memberName: string;
  memberEmail: string;
  membershipNumber: string;
  registrationDateUtc: string;
  status: string;
  cancelledAtUtc?: string;
  cancellationReason?: string;
  attendedAtUtc?: string;
  notes?: string;
}

export interface RegisterForEventRequest {
  libraryEventId: string;
  memberId?: string;
  notes?: string;
}

export interface CancelEventRegistrationRequest {
  cancellationReason?: string;
}

export interface EventAttendanceDto {
  id: string;
  tenantId: string;
  libraryEventId: string;
  eventTitle: string;
  eventRegistrationId?: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  attendanceTimeUtc: string;
  isPresent: boolean;
  notes?: string;
}

export interface MarkAttendanceRequest {
  memberId: string;
  eventRegistrationId?: string;
  isPresent: boolean;
  notes?: string;
}

export interface ReadingProgramDto {
  id: string;
  tenantId: string;
  branchId?: string;
  branchName?: string;
  title: string;
  description?: string;
  goalType: string;
  targetGoal: number;
  startDateUtc: string;
  endDateUtc: string;
  status: string;
  isActive: boolean;
  enrolledMembersCount: number;
  completedMembersCount: number;
  createdAtUtc: string;
}

export interface ReadingProgramDetailDto extends ReadingProgramDto {
  completionRatePercentage: number;
  recentEnrollments: ReadingProgramEnrollmentDto[];
}

export interface CreateReadingProgramRequest {
  branchId?: string;
  title: string;
  description?: string;
  goalType: string;
  targetGoal: number;
  startDateUtc: string;
  endDateUtc: string;
}

export interface UpdateReadingProgramRequest extends CreateReadingProgramRequest {}

export interface ReadingProgramFilterRequest {
  searchTerm?: string;
  branchId?: string;
  status?: string;
  activeOnly?: boolean;
  pageNumber: number;
  pageSize: number;
}

export interface ReadingProgramEnrollmentDto {
  id: string;
  tenantId: string;
  readingProgramId: string;
  programTitle: string;
  goalType: string;
  memberId: string;
  memberName: string;
  membershipNumber: string;
  enrollmentDateUtc: string;
  status: string;
  currentProgress: number;
  targetGoal: number;
  progressPercentage: number;
  completedAtUtc?: string;
  progressLogs: ReadingProgressLogDto[];
}

export interface EnrollInReadingProgramRequest {
  readingProgramId: string;
  memberId?: string;
}

export interface ReadingProgressLogDto {
  id: string;
  tenantId: string;
  readingProgramEnrollmentId?: string;
  readingProgramId?: string;
  memberId: string;
  bookId?: string;
  bookTitle: string;
  authorName?: string;
  logDateUtc: string;
  progressUnits: number;
  notes?: string;
}

export interface LogReadingProgressRequest {
  readingProgramEnrollmentId?: string;
  readingProgramId?: string;
  memberId?: string;
  bookId?: string;
  bookTitle: string;
  authorName?: string;
  progressUnits: number;
  notes?: string;
}

export interface EventsDashboardStatsDto {
  totalEvents: number;
  upcomingEvents: number;
  completedEvents: number;
  totalRegistrations: number;
  totalAttended: number;
  activeReadingPrograms: number;
  enrolledInPrograms: number;
  totalBooksLogged: number;
}
