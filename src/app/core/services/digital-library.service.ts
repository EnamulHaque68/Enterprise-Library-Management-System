import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  DigitalResourceDto,
  DigitalResourceDetailDto,
  CreateDigitalResourceRequest,
  UpdateDigitalResourceRequest,
  DigitalResourceFilterRequest,
  DigitalAccessLogDto,
  DigitalLibraryStatsDto,
  PagedList
} from '../models/digital-library.models';

@Injectable({
  providedIn: 'root'
})
export class DigitalLibraryService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/digital-resources';

  getResources(filter?: Partial<DigitalResourceFilterRequest>): Observable<PagedList<DigitalResourceDto>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.resourceType) params = params.set('resourceType', filter.resourceType);
      if (filter.fileFormat) params = params.set('fileFormat', filter.fileFormat);
      if (filter.category) params = params.set('category', filter.category);
      if (filter.status) params = params.set('status', filter.status);
      if (filter.accessPolicy) params = params.set('accessPolicy', filter.accessPolicy);
      if (filter.bookId) params = params.set('bookId', filter.bookId);
      if (filter.branchId) params = params.set('branchId', filter.branchId);
      if (filter.downloadableOnly !== undefined) params = params.set('downloadableOnly', filter.downloadableOnly.toString());
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<DigitalResourceDto>>(this.baseUrl, { params });
  }

  getResourceById(id: string): Observable<DigitalResourceDetailDto> {
    return this.http.get<DigitalResourceDetailDto>(`${this.baseUrl}/${id}`);
  }

  createResource(request: CreateDigitalResourceRequest): Observable<DigitalResourceDetailDto> {
    return this.http.post<DigitalResourceDetailDto>(this.baseUrl, request);
  }

  updateResource(id: string, request: UpdateDigitalResourceRequest): Observable<DigitalResourceDetailDto> {
    return this.http.put<DigitalResourceDetailDto>(`${this.baseUrl}/${id}`, request);
  }

  deleteResource(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${id}`);
  }

  uploadFile(id: string, file: File): Observable<DigitalResourceDetailDto> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<DigitalResourceDetailDto>(`${this.baseUrl}/${id}/upload`, formData);
  }

  publish(id: string): Observable<DigitalResourceDetailDto> {
    return this.http.post<DigitalResourceDetailDto>(`${this.baseUrl}/${id}/publish`, {});
  }

  unpublish(id: string): Observable<DigitalResourceDetailDto> {
    return this.http.post<DigitalResourceDetailDto>(`${this.baseUrl}/${id}/unpublish`, {});
  }

  archive(id: string): Observable<DigitalResourceDetailDto> {
    return this.http.post<DigitalResourceDetailDto>(`${this.baseUrl}/${id}/archive`, {});
  }

  getStats(): Observable<DigitalLibraryStatsDto> {
    return this.http.get<DigitalLibraryStatsDto>(`${this.baseUrl}/stats`);
  }

  getAccessLogs(
    resourceId?: string,
    pageNumber: number = 1,
    pageSize: number = 20
  ): Observable<PagedList<DigitalAccessLogDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    if (resourceId) {
      params = params.set('resourceId', resourceId);
    }

    return this.http.get<PagedList<DigitalAccessLogDto>>(`${this.baseUrl}/access-logs`, { params });
  }

  getPublicResources(filter?: Partial<DigitalResourceFilterRequest>): Observable<PagedList<DigitalResourceDto>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.resourceType) params = params.set('resourceType', filter.resourceType);
      if (filter.fileFormat) params = params.set('fileFormat', filter.fileFormat);
      if (filter.category) params = params.set('category', filter.category);
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<DigitalResourceDto>>(`${this.baseUrl}/public`, { params });
  }

  getMemberCatalog(filter?: Partial<DigitalResourceFilterRequest>): Observable<PagedList<DigitalResourceDto>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.searchTerm) params = params.set('searchTerm', filter.searchTerm);
      if (filter.resourceType) params = params.set('resourceType', filter.resourceType);
      if (filter.fileFormat) params = params.set('fileFormat', filter.fileFormat);
      if (filter.category) params = params.set('category', filter.category);
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }
    return this.http.get<PagedList<DigitalResourceDto>>(`${this.baseUrl}/member-catalog`, { params });
  }

  getViewUrl(id: string): string {
    return `${this.baseUrl}/${id}/view`;
  }

  getDownloadUrl(id: string): string {
    return `${this.baseUrl}/${id}/download`;
  }
}
