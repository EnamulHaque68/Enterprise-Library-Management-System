export interface NotificationDto {
  id: string;
  userId?: string;
  memberId?: string;
  type: string;
  channel: string;
  recipient: string;
  subject: string;
  body: string;
  status: string;
  sentAtUtc?: string;
  errorMessage?: string;
  isRead: boolean;
  readAtUtc?: string;
  referenceId?: string;
  navigationUrl?: string;
  createdAtUtc: string;
}

export interface NotificationFilterRequest {
  userId?: string;
  memberId?: string;
  type?: string;
  channel?: string;
  status?: string;
  isRead?: boolean;
  searchTerm?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface NotificationPreferenceDto {
  id: string;
  userId: string;
  category: string;
  inAppEnabled: boolean;
  emailEnabled: boolean;
  isMandatory: boolean;
}

export interface NotificationTemplateDto {
  id: string;
  tenantId?: string;
  templateCode: string;
  name: string;
  channel: string;
  subjectTemplate: string;
  bodyTemplate: string;
  isActive: boolean;
}

export interface NotificationSummaryDto {
  totalCount: number;
  unreadCount: number;
  pendingCount: number;
  sentCount: number;
  failedCount: number;
}

export interface NotificationUnreadCountDto {
  unreadCount: number;
}

export interface PagedList<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
