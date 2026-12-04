export interface GlobalSearchRequest {
  query: string;
  entityType?: string; // "All" | "Books" | "Authors" | "Members" | "Copies" | "Events" | "Digital"
  pageNumber?: number;
  pageSize?: number;
}

export interface AdvancedSearchRequest {
  title?: string;
  author?: string;
  isbn?: string;
  category?: string;
  publisher?: string;
  language?: string;
  yearFrom?: number;
  yearTo?: number;
  branchId?: string;
  status?: string;
  availabilityOnly?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface SearchResultItemDto {
  id: string;
  entityType: string;
  title: string;
  subtitle?: string;
  description?: string;
  badge?: string;
  metadata: Record<string, string>;
  targetUrl: string;
}

export interface GlobalSearchResultDto {
  query: string;
  totalMatches: number;
  results: SearchResultItemDto[];
  facetCounts: Record<string, number>;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}
