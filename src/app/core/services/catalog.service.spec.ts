import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { CatalogService } from './catalog.service';
import { Book, Author, Category, Language, PagedList } from '../models/catalog.models';

describe('CatalogService', () => {
  let service: CatalogService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        CatalogService
      ]
    });

    service = TestBed.inject(CatalogService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get books with search query parameters', () => {
    const mockResponse: PagedList<Book> = {
      items: [
        {
          id: 'b1',
          tenantId: 't1',
          title: 'Clean Architecture',
          language: 'English',
          status: 'Active',
          isActive: true,
          createdAtUtc: '2026-11-26T10:00:00Z',
          authors: []
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getBooks({ pageNumber: 1, pageSize: 10, search: 'Clean' }).subscribe((res) => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].title).toBe('Clean Architecture');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/books') && r.params.get('search') === 'Clean');
    expect(req.request.method).toBe('GET');
    req.flush(mockResponse);
  });

  it('should create a book via POST', () => {
    const newBook = { title: 'Design Patterns', language: 'English' };
    const createdBook: Book = {
      id: 'b2',
      tenantId: 't1',
      title: 'Design Patterns',
      language: 'English',
      status: 'Active',
      isActive: true,
      createdAtUtc: '2026-11-26T10:00:00Z',
      authors: []
    };

    service.createBook(newBook).subscribe((res) => {
      expect(res.id).toBe('b2');
      expect(res.title).toBe('Design Patterns');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/books'));
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newBook);
    req.flush(createdBook);
  });

  it('should get languages list via GET', () => {
    const mockLanguages: Language[] = [
      { code: 'en', name: 'English', nativeName: 'English', isActive: true },
      { code: 'es', name: 'Spanish', nativeName: 'Español', isActive: true }
    ];

    service.getLanguages().subscribe((res) => {
      expect(res.length).toBe(2);
      expect(res[0].code).toBe('en');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/languages'));
    expect(req.request.method).toBe('GET');
    req.flush(mockLanguages);
  });

  it('should create an author via POST', () => {
    const newAuthor = { fullName: 'Robert C. Martin' };
    const createdAuthor: Author = {
      id: 'a1',
      tenantId: 't1',
      fullName: 'Robert C. Martin',
      status: 'Active',
      bookCount: 0,
      createdAtUtc: '2026-11-26T10:00:00Z'
    };

    service.createAuthor(newAuthor).subscribe((res) => {
      expect(res.id).toBe('a1');
      expect(res.fullName).toBe('Robert C. Martin');
    });

    const req = httpMock.expectOne((r) => r.url.endsWith('/api/v1/authors'));
    expect(req.request.method).toBe('POST');
    req.flush(createdAuthor);
  });
});
