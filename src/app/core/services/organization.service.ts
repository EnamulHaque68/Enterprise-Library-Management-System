import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PagedResult } from '../../shared/models/paged-result.model';
import {
  Institution,
  CreateInstitutionPayload,
  UpdateInstitutionPayload,
  InstitutionFilterParams,
  Library,
  CreateLibraryPayload,
  UpdateLibraryPayload,
  LibraryFilterParams,
  Branch,
  CreateBranchPayload,
  UpdateBranchPayload,
  BranchFilterParams,
  OperatingHour,
  OrganizationalHierarchy
} from '../models/organization.models';

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {
  private http = inject(HttpClient);
  private readonly institutionsUrl = '/api/v1/institutions';
  private readonly librariesUrl = '/api/v1/libraries';
  private readonly branchesUrl = '/api/v1/branches';
  private readonly hierarchyUrl = '/api/v1/organization/hierarchy';

  // --- Institutions ---
  getInstitutions(filters: InstitutionFilterParams = {}): Observable<PagedResult<Institution>> {
    let params = new HttpParams();
    if (filters.pageNumber) params = params.set('pageNumber', filters.pageNumber.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.searchTerm) params = params.set('searchTerm', filters.searchTerm);
    if (filters.type) params = params.set('type', filters.type);
    if (filters.status) params = params.set('status', filters.status);
    if (filters.isActive !== undefined) params = params.set('isActive', filters.isActive.toString());

    return this.http.get<PagedResult<Institution>>(this.institutionsUrl, { params });
  }

  getInstitutionById(id: string): Observable<Institution> {
    return this.http.get<Institution>(`${this.institutionsUrl}/${id}`);
  }

  createInstitution(payload: CreateInstitutionPayload): Observable<Institution> {
    return this.http.post<Institution>(this.institutionsUrl, payload);
  }

  updateInstitution(id: string, payload: UpdateInstitutionPayload): Observable<Institution> {
    return this.http.put<Institution>(`${this.institutionsUrl}/${id}`, payload);
  }

  updateInstitutionStatus(id: string, status: string): Observable<void> {
    return this.http.patch<void>(`${this.institutionsUrl}/${id}/status`, { status });
  }

  deleteInstitution(id: string): Observable<void> {
    return this.http.delete<void>(`${this.institutionsUrl}/${id}`);
  }

  getInstitutionLibraries(id: string): Observable<Library[]> {
    return this.http.get<Library[]>(`${this.institutionsUrl}/${id}/libraries`);
  }

  // --- Libraries ---
  getLibraries(filters: LibraryFilterParams = {}): Observable<PagedResult<Library>> {
    let params = new HttpParams();
    if (filters.pageNumber) params = params.set('pageNumber', filters.pageNumber.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.searchTerm) params = params.set('searchTerm', filters.searchTerm);
    if (filters.institutionId) params = params.set('institutionId', filters.institutionId);
    if (filters.type) params = params.set('type', filters.type);
    if (filters.status) params = params.set('status', filters.status);
    if (filters.isActive !== undefined) params = params.set('isActive', filters.isActive.toString());

    return this.http.get<PagedResult<Library>>(this.librariesUrl, { params });
  }

  getLibraryById(id: string): Observable<Library> {
    return this.http.get<Library>(`${this.librariesUrl}/${id}`);
  }

  createLibrary(payload: CreateLibraryPayload): Observable<Library> {
    return this.http.post<Library>(this.librariesUrl, payload);
  }

  updateLibrary(id: string, payload: UpdateLibraryPayload): Observable<Library> {
    return this.http.put<Library>(`${this.librariesUrl}/${id}`, payload);
  }

  updateLibraryStatus(id: string, status: string): Observable<void> {
    return this.http.patch<void>(`${this.librariesUrl}/${id}/status`, { status });
  }

  deleteLibrary(id: string): Observable<void> {
    return this.http.delete<void>(`${this.librariesUrl}/${id}`);
  }

  getLibraryBranches(id: string): Observable<Branch[]> {
    return this.http.get<Branch[]>(`${this.librariesUrl}/${id}/branches`);
  }

  // --- Branches ---
  getBranches(filters: BranchFilterParams = {}): Observable<PagedResult<Branch>> {
    let params = new HttpParams();
    if (filters.pageNumber) params = params.set('pageNumber', filters.pageNumber.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.searchTerm) params = params.set('searchTerm', filters.searchTerm);
    if (filters.institutionId) params = params.set('institutionId', filters.institutionId);
    if (filters.libraryId) params = params.set('libraryId', filters.libraryId);
    if (filters.status) params = params.set('status', filters.status);
    if (filters.isActive !== undefined) params = params.set('isActive', filters.isActive.toString());

    return this.http.get<PagedResult<Branch>>(this.branchesUrl, { params });
  }

  getBranchById(id: string): Observable<Branch> {
    return this.http.get<Branch>(`${this.branchesUrl}/${id}`);
  }

  createBranch(payload: CreateBranchPayload): Observable<Branch> {
    return this.http.post<Branch>(this.branchesUrl, payload);
  }

  updateBranch(id: string, payload: UpdateBranchPayload): Observable<Branch> {
    return this.http.put<Branch>(`${this.branchesUrl}/${id}`, payload);
  }

  updateBranchStatus(id: string, status: string): Observable<void> {
    return this.http.patch<void>(`${this.branchesUrl}/${id}/status`, { status });
  }

  deleteBranch(id: string): Observable<void> {
    return this.http.delete<void>(`${this.branchesUrl}/${id}`);
  }

  updateBranchOperatingHours(branchId: string, hours: OperatingHour[]): Observable<void> {
    return this.http.put<void>(`${this.branchesUrl}/${branchId}/operating-hours`, hours);
  }

  // --- Hierarchy ---
  getHierarchy(): Observable<OrganizationalHierarchy> {
    return this.http.get<OrganizationalHierarchy>(this.hierarchyUrl);
  }
}
