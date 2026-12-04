export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface DigitalResourceDto {
  id: string;
  tenantId: string;
  bookId?: string;
  institutionId?: string;
  libraryId?: string;
  branchId?: string;

  title: string;
  subtitle?: string;
  authorName?: string;
  publisherName?: string;
  publicationYear?: number;
  isbn?: string;
  language?: string;
  description?: string;

  resourceType: string; // EBook, Document, Journal, Manuscript, ResearchPaper, Audio, Video, Image, Other
  category?: string;
  subject?: string;
  keywords?: string;
  coverImageUrl?: string;

  fileFormat: string; // PDF, EPUB, DOCX, TXT, MP3, MP4, JPG, PNG
  fileSizeBytes: number;
  storageKey: string;
  originalFileName?: string;
  contentType?: string;
  fileHashSha256?: string;
  accessUrl?: string;

  accessPolicy: string; // Public, Authenticated, MemberOnly, Restricted
  allowedMembershipTypeIds?: string;
  isDownloadAllowed: boolean;
  maxDownloadCount?: number;
  accessExpiryDateUtc?: string;

  status: string; // Draft, Published, Archived, Suspended
  isDrmProtected: boolean;
  maxConcurrentUsers: number;
  isActive: boolean;

  viewCount: number;
  downloadCount: number;

  uploadedByUserId?: string;
  publishedAtUtc?: string;
  archivedAtUtc?: string;
  createdAtUtc: string;
  lastModifiedAtUtc?: string;
}

export interface DigitalResourceDetailDto extends DigitalResourceDto {
  bookTitle?: string;
  branchName?: string;
  hasUploadedFile: boolean;
  isExpired: boolean;
}

export interface CreateDigitalResourceRequest {
  bookId?: string;
  branchId?: string;
  title: string;
  subtitle?: string;
  authorName?: string;
  publisherName?: string;
  publicationYear?: number;
  isbn?: string;
  language?: string;
  description?: string;
  resourceType: string;
  category?: string;
  subject?: string;
  keywords?: string;
  coverImageUrl?: string;
  accessPolicy: string;
  allowedMembershipTypeIds?: string;
  isDownloadAllowed: boolean;
  maxDownloadCount?: number;
  accessExpiryDateUtc?: string;
  isDrmProtected: boolean;
  maxConcurrentUsers: number;
}

export interface UpdateDigitalResourceRequest {
  bookId?: string;
  branchId?: string;
  title: string;
  subtitle?: string;
  authorName?: string;
  publisherName?: string;
  publicationYear?: number;
  isbn?: string;
  language?: string;
  description?: string;
  resourceType: string;
  category?: string;
  subject?: string;
  keywords?: string;
  coverImageUrl?: string;
  accessPolicy: string;
  allowedMembershipTypeIds?: string;
  isDownloadAllowed: boolean;
  maxDownloadCount?: number;
  accessExpiryDateUtc?: string;
  isDrmProtected: boolean;
  maxConcurrentUsers: number;
}

export interface DigitalResourceFilterRequest {
  searchTerm?: string;
  resourceType?: string;
  fileFormat?: string;
  category?: string;
  status?: string;
  accessPolicy?: string;
  bookId?: string;
  branchId?: string;
  downloadableOnly?: boolean;
  pageNumber: number;
  pageSize: number;
}

export interface DigitalAccessLogDto {
  id: string;
  tenantId: string;
  digitalResourceId: string;
  resourceTitle: string;
  userId?: string;
  userEmail?: string;
  memberId?: string;
  memberName?: string;
  accessTimeUtc: string;
  action: string;
  outcome: string;
  denialReason?: string;
  ipAddress?: string;
  userAgent?: string;
}

export interface DigitalLibraryStatsDto {
  totalResources: number;
  publishedResources: number;
  draftResources: number;
  archivedResources: number;
  totalEBooks: number;
  totalDocuments: number;
  totalAudioVideo: number;
  totalStorageBytes: number;
  totalViews: number;
  totalDownloads: number;
}
