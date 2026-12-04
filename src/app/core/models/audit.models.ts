export interface AuditLogDto {
  id: string;
  tenantId: string;
  userId?: string | null;
  userName?: string | null;
  action: string;
  entityType: string;
  entityId: string;
  oldValuesJson?: string | null;
  newValuesJson?: string | null;
  ipAddress?: string | null;
  userAgent?: string | null;
  timestampUtc: string;
}

export interface AuditLogFilterDto {
  pageNumber?: number;
  pageSize?: number;
  userId?: string | null;
  entityType?: string | null;
  entityId?: string | null;
  action?: string | null;
  fromDate?: string | null;
  toDate?: string | null;
  searchTerm?: string | null;
}

export interface PagedAuditLogResult {
  items: AuditLogDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface AuditTimelineItemDto {
  id: string;
  action: string;
  entityType: string;
  entityId: string;
  timestampUtc: string;
  userName?: string | null;
  summary: string;
}
