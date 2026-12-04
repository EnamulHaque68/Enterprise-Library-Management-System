import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedList } from '../models/catalog.models';
import {
  PublicCatalogHome,
  PublicBookSummary,
  PublicBookDetail,
  PublicAuthorDetail,
  PublicPublisherDetail,
  PublicCategorySummary,
  PublicLibrarySummary,
  PublicCatalogSearchRequest
} from '../models/public-opac.models';

@Injectable({
  providedIn: 'root'
})
export class PublicOpacService {
  private readonly baseUrl = `${environment.apiUrl}/public/catalog`;

  constructor(private http: HttpClient) {}

  getHome(): Observable<PublicCatalogHome> {
    return this.http.get<PublicCatalogHome>(`${this.baseUrl}/home`);
  }

  search(request: PublicCatalogSearchRequest): Observable<PagedList<PublicBookSummary>> {
    let params = new HttpParams();

    if (request.searchTerm?.trim()) {
      params = params.set('searchTerm', request.searchTerm.trim());
    }
    if (request.title?.trim()) {
      params = params.set('title', request.title.trim());
    }
    if (request.author?.trim()) {
      params = params.set('author', request.author.trim());
    }
    if (request.publisher?.trim()) {
      params = params.set('publisher', request.publisher.trim());
    }
    if (request.isbn?.trim()) {
      params = params.set('isbn', request.isbn.trim());
    }
    if (request.categoryId) {
      params = params.set('categoryId', request.categoryId);
    }
    if (request.classificationId) {
      params = params.set('classificationId', request.classificationId);
    }
    if (request.branchId) {
      params = params.set('branchId', request.branchId);
    }
    if (request.language?.trim()) {
      params = params.set('language', request.language.trim());
    }
    if (request.yearFrom != null) {
      params = params.set('yearFrom', request.yearFrom.toString());
    }
    if (request.yearTo != null) {
      params = params.set('yearTo', request.yearTo.toString());
    }
    if (request.availableOnly != null) {
      params = params.set('availableOnly', request.availableOnly.toString());
    }
    if (request.sortBy) {
      params = params.set('sortBy', request.sortBy);
    }
    if (request.pageNumber != null) {
      params = params.set('pageNumber', request.pageNumber.toString());
    }
    if (request.pageSize != null) {
      params = params.set('pageSize', request.pageSize.toString());
    }

    return this.http.get<PagedList<PublicBookSummary>>(`${this.baseUrl}/search`, { params });
  }

  getBookDetails(id: string): Observable<PublicBookDetail> {
    return this.http.get<PublicBookDetail>(`${this.baseUrl}/books/${id}`);
  }

  getAuthorDetails(id: string): Observable<PublicAuthorDetail> {
    return this.http.get<PublicAuthorDetail>(`${this.baseUrl}/authors/${id}`);
  }

  getPublisherDetails(id: string): Observable<PublicPublisherDetail> {
    return this.http.get<PublicPublisherDetail>(`${this.baseUrl}/publishers/${id}`);
  }

  getCategories(): Observable<PublicCategorySummary[]> {
    return this.http.get<PublicCategorySummary[]>(`${this.baseUrl}/categories`);
  }

  getLibraries(): Observable<PublicLibrarySummary[]> {
    return this.http.get<PublicLibrarySummary[]>(`${this.baseUrl}/libraries`);
  }
}
