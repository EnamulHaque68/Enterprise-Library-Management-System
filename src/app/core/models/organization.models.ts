export interface Institution {
  id: string;
  tenantId: string;
  code: string;
  name: string;
  type: string;
  description?: string | null;
  website?: string | null;
  address?: string | null;
  city?: string | null;
  stateOrProvince?: string | null;
  postalCode?: string | null;
  country?: string | null;
  contactEmail?: string | null;
  phoneNumber?: string | null;
  logoUrl?: string | null;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
  libraryCount: number;
  branchCount: number;
}

export interface CreateInstitutionPayload {
  code: string;
  name: string;
  type?: string;
  description?: string | null;
  website?: string | null;
  address?: string | null;
  city?: string | null;
  stateOrProvince?: string | null;
  postalCode?: string | null;
  country?: string | null;
  contactEmail?: string | null;
  phoneNumber?: string | null;
  logoUrl?: string | null;
}

export interface UpdateInstitutionPayload {
  name: string;
  type?: string;
  description?: string | null;
  website?: string | null;
  address?: string | null;
  city?: string | null;
  stateOrProvince?: string | null;
  postalCode?: string | null;
  country?: string | null;
  contactEmail?: string | null;
  phoneNumber?: string | null;
  logoUrl?: string | null;
}

export interface InstitutionFilterParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  type?: string;
  status?: string;
  isActive?: boolean;
}

export interface Library {
  id: string;
  tenantId: string;
  institutionId: string;
  institutionName: string;
  code: string;
  name: string;
  type: string;
  description?: string | null;
  address?: string | null;
  email?: string | null;
  phoneNumber?: string | null;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
  branchCount: number;
}

export interface CreateLibraryPayload {
  institutionId: string;
  code: string;
  name: string;
  type?: string;
  description?: string | null;
  address?: string | null;
  email?: string | null;
  phoneNumber?: string | null;
}

export interface UpdateLibraryPayload {
  name: string;
  type?: string;
  description?: string | null;
  address?: string | null;
  email?: string | null;
  phoneNumber?: string | null;
}

export interface LibraryFilterParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  institutionId?: string;
  type?: string;
  status?: string;
  isActive?: boolean;
}

export interface OperatingHour {
  id?: string;
  branchId?: string;
  dayOfWeek: number;
  openTime: string;
  closeTime: string;
  isClosed: boolean;
  specialNotes?: string | null;
}

export interface Branch {
  id: string;
  tenantId: string;
  institutionId: string;
  institutionName: string;
  libraryId: string;
  libraryName: string;
  code: string;
  name: string;
  address?: string | null;
  phoneNumber?: string | null;
  email?: string | null;
  isMainBranch: boolean;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
  operatingHours: OperatingHour[];
}

export interface CreateBranchPayload {
  libraryId: string;
  code: string;
  name: string;
  address?: string | null;
  phoneNumber?: string | null;
  email?: string | null;
  isMainBranch?: boolean;
  operatingHours?: OperatingHour[];
}

export interface UpdateBranchPayload {
  name: string;
  address?: string | null;
  phoneNumber?: string | null;
  email?: string | null;
  isMainBranch?: boolean;
}

export interface BranchFilterParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  institutionId?: string;
  libraryId?: string;
  status?: string;
  isActive?: boolean;
}

export interface BranchNode {
  id: string;
  code: string;
  name: string;
  isMainBranch: boolean;
  status: string;
  isActive: boolean;
  address?: string | null;
  phoneNumber?: string | null;
  email?: string | null;
}

export interface LibraryNode {
  id: string;
  code: string;
  name: string;
  type: string;
  status: string;
  isActive: boolean;
  branches: BranchNode[];
}

export interface InstitutionNode {
  id: string;
  code: string;
  name: string;
  type: string;
  status: string;
  isActive: boolean;
  libraries: LibraryNode[];
}

export interface OrganizationalHierarchy {
  tenantId: string;
  tenantName: string;
  tenantCode: string;
  institutions: InstitutionNode[];
}
