export interface PagedList<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface Book {
  id: string;
  tenantId: string;
  title: string;
  subtitle?: string;
  isbn13?: string;
  isbn10?: string;
  edition?: string;
  publicationYear?: number;
  language: string;
  description?: string;
  pageCount?: number;
  coverImageUrl?: string;
  publisherId?: string;
  publisherName?: string;
  categoryId?: string;
  categoryName?: string;
  classificationId?: string;
  classificationCode?: string;
  classificationNumber?: string;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
  authors: BookAuthor[];
}

export interface BookAuthor {
  authorId: string;
  authorName: string;
  role: string;
  orderIndex: number;
}

export interface CreateBookRequest {
  title: string;
  subtitle?: string;
  isbn13?: string;
  isbn10?: string;
  edition?: string;
  publicationYear?: number;
  language?: string;
  description?: string;
  pageCount?: number;
  coverImageUrl?: string;
  publisherId?: string;
  categoryId?: string;
  classificationId?: string;
  classificationNumber?: string;
  authors?: {
    authorId: string;
    role?: string;
    orderIndex?: number;
  }[];
}

export interface UpdateBookRequest {
  title: string;
  subtitle?: string;
  isbn13?: string;
  isbn10?: string;
  edition?: string;
  publicationYear?: number;
  language?: string;
  description?: string;
  pageCount?: number;
  coverImageUrl?: string;
  publisherId?: string;
  categoryId?: string;
  classificationId?: string;
  classificationNumber?: string;
  status?: string;
  authors?: {
    authorId: string;
    role?: string;
    orderIndex?: number;
  }[];
}

export interface BookFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  publisherId?: string;
  categoryId?: string;
  classificationId?: string;
  language?: string;
  publicationYear?: number;
  status?: string;
  isbn?: string;
}

export interface Author {
  id: string;
  tenantId: string;
  fullName: string;
  biography?: string;
  nationality?: string;
  birthYear?: number;
  deathYear?: number;
  website?: string;
  status: string;
  bookCount: number;
  createdAtUtc: string;
}

export interface CreateAuthorRequest {
  fullName: string;
  biography?: string;
  nationality?: string;
  birthYear?: number;
  deathYear?: number;
  website?: string;
}

export interface UpdateAuthorRequest {
  fullName: string;
  biography?: string;
  nationality?: string;
  birthYear?: number;
  deathYear?: number;
  website?: string;
  status?: string;
}

export interface AuthorFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  nationality?: string;
  status?: string;
}

export interface Publisher {
  id: string;
  tenantId: string;
  name: string;
  code?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
  phoneNumber?: string;
  website?: string;
  status: string;
  bookCount: number;
  createdAtUtc: string;
}

export interface CreatePublisherRequest {
  name: string;
  code?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
  phoneNumber?: string;
  website?: string;
}

export interface UpdatePublisherRequest {
  name: string;
  code?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
  phoneNumber?: string;
  website?: string;
  status?: string;
}

export interface PublisherFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  country?: string;
  status?: string;
}

export interface Category {
  id: string;
  tenantId: string;
  name: string;
  code: string;
  parentCategoryId?: string;
  parentCategoryName?: string;
  description?: string;
  isActive: boolean;
  subCategoryCount: number;
  bookCount: number;
  createdAtUtc: string;
}

export interface CreateCategoryRequest {
  name: string;
  code: string;
  parentCategoryId?: string;
  description?: string;
}

export interface UpdateCategoryRequest {
  name: string;
  code: string;
  parentCategoryId?: string;
  description?: string;
  isActive?: boolean;
}

export interface CategoryFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  parentCategoryId?: string;
  isActive?: boolean;
}

export interface Classification {
  id: string;
  tenantId: string;
  system: string;
  code: string;
  name: string;
  description?: string;
  parentClassificationId?: string;
  parentClassificationCode?: string;
  isActive: boolean;
  bookCount: number;
  createdAtUtc: string;
}

export interface CreateClassificationRequest {
  system?: string;
  code: string;
  name: string;
  description?: string;
  parentClassificationId?: string;
}

export interface UpdateClassificationRequest {
  system?: string;
  code: string;
  name: string;
  description?: string;
  parentClassificationId?: string;
  isActive?: boolean;
}

export interface ClassificationFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  system?: string;
  parentClassificationId?: string;
  isActive?: boolean;
}

export interface Subject {
  id: string;
  tenantId: string;
  name: string;
  code: string;
  description?: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateSubjectRequest {
  name: string;
  code: string;
  description?: string;
}

export interface UpdateSubjectRequest {
  name: string;
  code: string;
  description?: string;
  isActive?: boolean;
}

export interface SubjectFilterRequest {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  isActive?: boolean;
}

export interface Language {
  code: string;
  name: string;
  nativeName: string;
  isActive: boolean;
}
