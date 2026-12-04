import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { SearchService } from './search.service';
import { GlobalSearchResultDto, GlobalSearchRequest, AdvancedSearchRequest } from '../models/search.models';

describe('SearchService', () => {
  let service: SearchService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        SearchService
      ]
    });

    service = TestBed.inject(SearchService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should execute global search with query parameters', () => {
    const mockResult: GlobalSearchResultDto = {
      query: 'Clean Architecture',
      totalMatches: 1,
      results: [
        {
          id: 'res-1',
          entityType: 'Book',
          title: 'Clean Architecture',
          subtitle: 'A Craftsman Guide',
          metadata: { Author: 'Uncle Bob', ISBN: '9780134494166' },
          targetUrl: '/catalog/books/res-1'
        }
      ],
      facetCounts: { Books: 1, Authors: 0, Members: 0 },
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false
    };

    const request: GlobalSearchRequest = {
      query: 'Clean Architecture',
      entityType: 'Books',
      pageNumber: 1,
      pageSize: 20
    };

    service.search(request).subscribe((res: GlobalSearchResultDto) => {
      expect(res.totalMatches).toBe(1);
      expect(res.results[0].title).toBe('Clean Architecture');
      expect(res.facetCounts['Books']).toBe(1);
    });

    const req = httpMock.expectOne((r) => r.url === '/api/v1/search' && r.params.get('query') === 'Clean Architecture');
    expect(req.request.method).toBe('GET');
    req.flush(mockResult);
  });

  it('should execute advanced search with multi-field parameters', () => {
    const mockResult: GlobalSearchResultDto = {
      query: '',
      totalMatches: 2,
      results: [],
      facetCounts: { Books: 2 },
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false
    };

    const request: AdvancedSearchRequest = {
      title: 'Microservices',
      author: 'Sam Newman',
      yearFrom: 2015,
      yearTo: 2023
    };

    service.advancedSearch(request).subscribe((res: GlobalSearchResultDto) => {
      expect(res.totalMatches).toBe(2);
    });

    const req = httpMock.expectOne((r) => r.url === '/api/v1/search/advanced' && r.params.get('title') === 'Microservices');
    expect(req.request.method).toBe('GET');
    req.flush(mockResult);
  });
});
