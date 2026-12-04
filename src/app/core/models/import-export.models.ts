export interface ImportRowErrorDto {
  id: string;
  rowNumber: number;
  fieldName: string;
  rawValue?: string;
  errorMessage: string;
  severity: string;
}

export interface ImportPreviewDto {
  importJobId: string;
  entityType: string;
  originalFileName: string;
  status: string;
  conflictPolicy: string;
  totalRows: number;
  validRows: number;
  invalidRows: number;
  sampleRows: Record<string, string>[];
  errors: ImportRowErrorDto[];
}

export interface ImportJobDto {
  id: string;
  tenantId: string;
  entityType: string;
  originalFileName: string;
  fileFormat: string;
  status: string;
  conflictPolicy: string;
  totalRows: number;
  validRows: number;
  invalidRows: number;
  processedRows: number;
  successfulRows: number;
  failedRows: number;
  createdAtUtc: string;
  startedAtUtc?: string;
  completedAtUtc?: string;
  failureReason?: string;
}

export interface CreateExportRequest {
  entityType: string; // Books, Members, Copies, Events
  fileFormat?: string; // CSV, JSON
  filterCriteriaJson?: string;
  selectedColumns?: string[];
}

export interface ExportJobDto {
  id: string;
  tenantId: string;
  entityType: string;
  fileFormat: string;
  status: string;
  fileName: string;
  fileSizeBytes: number;
  totalRecords: number;
  downloadUrl?: string;
  expiresAtUtc: string;
  createdAtUtc: string;
  completedAtUtc?: string;
  isExpired: boolean;
  failureReason?: string;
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
