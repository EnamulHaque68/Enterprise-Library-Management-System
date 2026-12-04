export interface ReportDefinitionDto {
  reportKey: string;
  title: string;
  category: string;
  description: string;
  supportedFilters: string[];
  columnNames: string[];
}

export interface ReportFilterRequest {
  reportKey: string;
  startDate?: string;
  endDate?: string;
  branchId?: string;
  category?: string;
  status?: string;
  searchTerm?: string;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface ReportResultDto {
  reportKey: string;
  title: string;
  description: string;
  generatedAtUtc: string;
  tenantId: string;
  branchName?: string;
  dateRangeDescription?: string;
  headers: string[];
  rows: Record<string, string>[];
  summaryMetrics: Record<string, string>;
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}
