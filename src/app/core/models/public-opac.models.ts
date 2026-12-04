export interface PublicAuthorSummary {
  authorId: string;
  authorName: string;
  role: string;
}

export interface PublicBookSummary {
  id: string;
  title: string;
  subtitle?: string;
  isbn13?: string;
  isbn10?: string;
  edition?: string;
  publicationYear?: number;
  language: string;
  coverImageUrl?: string;
  publisherName?: string;
  categoryName?: string;
  classificationCode?: string;
  classificationNumber?: string;
  authors: PublicAuthorSummary[];
  totalCopies: number;
  availableCopies: number;
  isAvailableForLoan?: boolean;
}

export interface PublicCopyItem {
  copyId: string;
  barcode: string;
  locationShelf?: string;
  status: string;
  condition: string;
}

export interface PublicBranchAvailability {
  branchId: string;
  branchName: string;
  libraryName: string;
  address?: string;
  phoneNumber?: string;
  email?: string;
  totalCopies: number;
  availableCopies: number;
  onLoanCopies: number;
  reservedCopies: number;
  referenceOnlyCopies: number;
  copies: PublicCopyItem[];
}

export interface PublicBookDetail extends PublicBookSummary {
  description?: string;
  pageCount?: number;
  publisherId?: string;
  categoryId?: string;
  classificationId?: string;
  branches: PublicBranchAvailability[];
}

export interface PublicCatalogSearchRequest {
  searchTerm?: string;
  title?: string;
  author?: string;
  publisher?: string;
  isbn?: string;
  categoryId?: string;
  classificationId?: string;
  branchId?: string;
  language?: string;
  yearFrom?: number;
  yearTo?: number;
  availableOnly?: boolean;
  sortBy?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface PublicCategorySummary {
  id: string;
  name: string;
  code: string;
  description?: string;
  bookCount: number;
}

export interface PublicAuthorDetail {
  id: string;
  fullName: string;
  biography?: string;
  nationality?: string;
  birthYear?: number;
  deathYear?: number;
  website?: string;
  books: PublicBookSummary[];
}

export interface PublicPublisherDetail {
  id: string;
  name: string;
  address?: string;
  city?: string;
  country?: string;
  website?: string;
  books: PublicBookSummary[];
}

export interface PublicOperatingHour {
  dayOfWeek: string;
  openTime: string;
  closeTime: string;
  isClosed: boolean;
}

export interface PublicBranchSummary {
  id: string;
  name: string;
  address?: string;
  phoneNumber?: string;
  email?: string;
  operatingHours: PublicOperatingHour[];
}

export interface PublicLibrarySummary {
  id: string;
  name: string;
  type: string;
  address?: string;
  branches: PublicBranchSummary[];
}

export interface PublicCatalogHome {
  tenantName: string;
  totalPublishedBooks: number;
  totalAvailableCopies: number;
  featuredBooks: PublicBookSummary[];
  recentArrivals: PublicBookSummary[];
  popularCategories: PublicCategorySummary[];
  libraries: PublicLibrarySummary[];
}
