import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  GlobalSearchRequest,
  AdvancedSearchRequest,
  GlobalSearchResultDto
} from '../models/search.models';

@Injectable({
  providedIn: 'root'
})
export class SearchService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/search';

  search(request: GlobalSearchRequest): Observable<GlobalSearchResultDto> {
    let params = new HttpParams().set('query', request.query);
    if (request.entityType) params = params.set('entityType', request.entityType);
    if (request.pageNumber) params = params.set('pageNumber', request.pageNumber.toString());
    if (request.pageSize) params = params.set('pageSize', request.pageSize.toString());

    return this.http.get<GlobalSearchResultDto>(this.baseUrl, { params });
  }

  advancedSearch(request: AdvancedSearchRequest): Observable<GlobalSearchResultDto> {
    let params = new HttpParams();
    if (request.title) params = params.set('title', request.title);
    if (request.author) params = params.set('author', request.author);
    if (request.isbn) params = params.set('isbn', request.isbn);
    if (request.category) params = params.set('category', request.category);
    if (request.publisher) params = params.set('publisher', request.publisher);
    if (request.language) params = params.set('language', request.language);
    if (request.yearFrom) params = params.set('yearFrom', request.yearFrom.toString());
    if (request.yearTo) params = params.set('yearTo', request.yearTo.toString());
    if (request.branchId) params = params.set('branchId', request.branchId);
    if (request.status) params = params.set('status', request.status);
    if (request.pageNumber) params = params.set('pageNumber', request.pageNumber.toString());
    if (request.pageSize) params = params.set('pageSize', request.pageSize.toString());

    return this.http.get<GlobalSearchResultDto>(`${this.baseUrl}/advanced`, { params });
  }
}
