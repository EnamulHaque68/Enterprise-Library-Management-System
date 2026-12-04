import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { PublicOpacService } from './public-opac.service';
import {
  PublicCatalogHome,
  PublicBookDetail,
  PublicAuthorDetail,
  PublicPublisherDetail,
  PublicCategorySummary,
  PublicLibrarySummary
} from '../models/public-opac.models';
import { PagedList } from '../models/catalog.models';

describe('PublicOpacService', () => {
  let service: PublicOpacService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        PublicOpacService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(PublicOpacService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getHome should perform GET request to /public/catalog/home', () => {
    const mockHome: PublicCatalogHome = {
      tenantName: 'Public Library System',
      totalPublishedBooks: 1500,
      totalAvailableCopies: 3200,
      featuredBooks: [],
      recentArrivals: [],
      popularCategories: [],
      libraries: []
    };

    service.getHome().subscribe(res => {
      expect(res).toEqual(mockHome);
      expect(res.totalPublishedBooks).toBe(1500);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/public/catalog/home');
    expect(req.request.method).toBe('GET');
    req.flush(mockHome);
  });

  it('search should build correct query parameters', () => {
    const mockPaged: PagedList<any> = {
      items: [
        { id: 'book-1', title: 'Clean Architecture', totalCopies: 2, availableCopies: 2, authors: [] }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.search({
      searchTerm: 'Clean',
      categoryId: 'cat-123',
      availableOnly: true,
      sortBy: 'TitleAsc',
      pageNumber: 1,
      pageSize: 20
    }).subscribe(res => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].title).toBe('Clean Architecture');
    });

    const req = httpMock.expectOne(request => {
      const url = request.url;
      const params = request.params;
      return url.endsWith('/public/catalog/search') &&
        params.get('searchTerm') === 'Clean' &&
        params.get('categoryId') === 'cat-123' &&
        params.get('availableOnly') === 'true' &&
        params.get('sortBy') === 'TitleAsc';
    });

    expect(req.request.method).toBe('GET');
    req.flush(mockPaged);
  });

  it('getBookDetails should perform GET request to /public/catalog/books/:id', () => {
    const bookId = '00000000-0000-0000-0000-000000000001';
    const mockDetail: PublicBookDetail = {
      id: bookId,
      title: 'Design Patterns',
      language: 'English',
      authors: [],
      totalCopies: 4,
      availableCopies: 3,
      branches: []
    };

    service.getBookDetails(bookId).subscribe(res => {
      expect(res.id).toBe(bookId);
      expect(res.title).toBe('Design Patterns');
      expect(res.availableCopies).toBe(3);
    });

    const req = httpMock.expectOne(`http://localhost:5000/api/v1/public/catalog/books/${bookId}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockDetail);
  });

  it('getAuthorDetails should perform GET request to /public/catalog/authors/:id', () => {
    const authorId = '00000000-0000-0000-0000-000000000002';
    const mockAuthor: PublicAuthorDetail = {
      id: authorId,
      fullName: 'Martin Fowler',
      books: []
    };

    service.getAuthorDetails(authorId).subscribe(res => {
      expect(res.fullName).toBe('Martin Fowler');
    });

    const req = httpMock.expectOne(`http://localhost:5000/api/v1/public/catalog/authors/${authorId}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockAuthor);
  });

  it('getCategories should perform GET request to /public/catalog/categories', () => {
    const mockCategories: PublicCategorySummary[] = [
      { id: 'c1', name: 'Science', code: 'SCI', bookCount: 12 }
    ];

    service.getCategories().subscribe(res => {
      expect(res.length).toBe(1);
      expect(res[0].name).toBe('Science');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/public/catalog/categories');
    expect(req.request.method).toBe('GET');
    req.flush(mockCategories);
  });

  it('getLibraries should perform GET request to /public/catalog/libraries', () => {
    const mockLibraries: PublicLibrarySummary[] = [
      { id: 'lib-1', name: 'Central University Library', type: 'Central', branches: [] }
    ];

    service.getLibraries().subscribe(res => {
      expect(res.length).toBe(1);
      expect(res[0].name).toBe('Central University Library');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/v1/public/catalog/libraries');
    expect(req.request.method).toBe('GET');
    req.flush(mockLibraries);
  });
});
