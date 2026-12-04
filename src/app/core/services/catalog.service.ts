import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  PagedList,
  Book,
  CreateBookRequest,
  UpdateBookRequest,
  BookFilterRequest,
  Author,
  CreateAuthorRequest,
  UpdateAuthorRequest,
  AuthorFilterRequest,
  Publisher,
  CreatePublisherRequest,
  UpdatePublisherRequest,
  PublisherFilterRequest,
  Category,
  CreateCategoryRequest,
  UpdateCategoryRequest,
  CategoryFilterRequest,
  Classification,
  CreateClassificationRequest,
  UpdateClassificationRequest,
  ClassificationFilterRequest,
  Subject,
  CreateSubjectRequest,
  UpdateSubjectRequest,
  SubjectFilterRequest,
  Language
} from '../models/catalog.models';

@Injectable({
  providedIn: 'root'
})
export class CatalogService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // --- Books ---
  getBooks(filter?: BookFilterRequest): Observable<PagedList<Book>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.publisherId) params = params.set('publisherId', filter.publisherId);
      if (filter.categoryId) params = params.set('categoryId', filter.categoryId);
      if (filter.classificationId) params = params.set('classificationId', filter.classificationId);
      if (filter.language) params = params.set('language', filter.language);
      if (filter.publicationYear) params = params.set('publicationYear', filter.publicationYear.toString());
      if (filter.status) params = params.set('status', filter.status);
      if (filter.isbn) params = params.set('isbn', filter.isbn);
    }
    return this.http.get<PagedList<Book>>(`${this.apiUrl}/books`, { params });
  }

  getBookById(id: string): Observable<Book> {
    return this.http.get<Book>(`${this.apiUrl}/books/${id}`);
  }

  createBook(request: CreateBookRequest): Observable<Book> {
    return this.http.post<Book>(`${this.apiUrl}/books`, request);
  }

  updateBook(id: string, request: UpdateBookRequest): Observable<Book> {
    return this.http.put<Book>(`${this.apiUrl}/books/${id}`, request);
  }

  archiveBook(id: string): Observable<boolean> {
    return this.http.patch<boolean>(`${this.apiUrl}/books/${id}/archive`, {});
  }

  restoreBook(id: string): Observable<boolean> {
    return this.http.patch<boolean>(`${this.apiUrl}/books/${id}/restore`, {});
  }

  deleteBook(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/books/${id}`);
  }

  // --- Authors ---
  getAuthors(filter?: AuthorFilterRequest): Observable<PagedList<Author>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.nationality) params = params.set('nationality', filter.nationality);
      if (filter.status) params = params.set('status', filter.status);
    }
    return this.http.get<PagedList<Author>>(`${this.apiUrl}/authors`, { params });
  }

  getAuthorById(id: string): Observable<Author> {
    return this.http.get<Author>(`${this.apiUrl}/authors/${id}`);
  }

  createAuthor(request: CreateAuthorRequest): Observable<Author> {
    return this.http.post<Author>(`${this.apiUrl}/authors`, request);
  }

  updateAuthor(id: string, request: UpdateAuthorRequest): Observable<Author> {
    return this.http.put<Author>(`${this.apiUrl}/authors/${id}`, request);
  }

  deleteAuthor(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/authors/${id}`);
  }

  // --- Publishers ---
  getPublishers(filter?: PublisherFilterRequest): Observable<PagedList<Publisher>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.country) params = params.set('country', filter.country);
      if (filter.status) params = params.set('status', filter.status);
    }
    return this.http.get<PagedList<Publisher>>(`${this.apiUrl}/publishers`, { params });
  }

  getPublisherById(id: string): Observable<Publisher> {
    return this.http.get<Publisher>(`${this.apiUrl}/publishers/${id}`);
  }

  createPublisher(request: CreatePublisherRequest): Observable<Publisher> {
    return this.http.post<Publisher>(`${this.apiUrl}/publishers`, request);
  }

  updatePublisher(id: string, request: UpdatePublisherRequest): Observable<Publisher> {
    return this.http.put<Publisher>(`${this.apiUrl}/publishers/${id}`, request);
  }

  deletePublisher(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/publishers/${id}`);
  }

  // --- Categories ---
  getCategories(filter?: CategoryFilterRequest): Observable<PagedList<Category>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.parentCategoryId) params = params.set('parentCategoryId', filter.parentCategoryId);
      if (filter.isActive !== undefined) params = params.set('isActive', filter.isActive.toString());
    }
    return this.http.get<PagedList<Category>>(`${this.apiUrl}/categories`, { params });
  }

  getCategoryById(id: string): Observable<Category> {
    return this.http.get<Category>(`${this.apiUrl}/categories/${id}`);
  }

  createCategory(request: CreateCategoryRequest): Observable<Category> {
    return this.http.post<Category>(`${this.apiUrl}/categories`, request);
  }

  updateCategory(id: string, request: UpdateCategoryRequest): Observable<Category> {
    return this.http.put<Category>(`${this.apiUrl}/categories/${id}`, request);
  }

  deleteCategory(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/categories/${id}`);
  }

  // --- Classifications ---
  getClassifications(filter?: ClassificationFilterRequest): Observable<PagedList<Classification>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.system) params = params.set('system', filter.system);
      if (filter.parentClassificationId) params = params.set('parentClassificationId', filter.parentClassificationId);
      if (filter.isActive !== undefined) params = params.set('isActive', filter.isActive.toString());
    }
    return this.http.get<PagedList<Classification>>(`${this.apiUrl}/classifications`, { params });
  }

  getClassificationById(id: string): Observable<Classification> {
    return this.http.get<Classification>(`${this.apiUrl}/classifications/${id}`);
  }

  createClassification(request: CreateClassificationRequest): Observable<Classification> {
    return this.http.post<Classification>(`${this.apiUrl}/classifications`, request);
  }

  updateClassification(id: string, request: UpdateClassificationRequest): Observable<Classification> {
    return this.http.put<Classification>(`${this.apiUrl}/classifications/${id}`, request);
  }

  deleteClassification(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/classifications/${id}`);
  }

  // --- Subjects ---
  getSubjects(filter?: SubjectFilterRequest): Observable<PagedList<Subject>> {
    let params = new HttpParams();
    if (filter) {
      if (filter.pageNumber) params = params.set('pageNumber', filter.pageNumber.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
      if (filter.search) params = params.set('search', filter.search);
      if (filter.isActive !== undefined) params = params.set('isActive', filter.isActive.toString());
    }
    return this.http.get<PagedList<Subject>>(`${this.apiUrl}/subjects`, { params });
  }

  getSubjectById(id: string): Observable<Subject> {
    return this.http.get<Subject>(`${this.apiUrl}/subjects/${id}`);
  }

  createSubject(request: CreateSubjectRequest): Observable<Subject> {
    return this.http.post<Subject>(`${this.apiUrl}/subjects`, request);
  }

  updateSubject(id: string, request: UpdateSubjectRequest): Observable<Subject> {
    return this.http.put<Subject>(`${this.apiUrl}/subjects/${id}`, request);
  }

  deleteSubject(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/subjects/${id}`);
  }

  // --- Languages ---
  getLanguages(): Observable<Language[]> {
    return this.http.get<Language[]>(`${this.apiUrl}/languages`);
  }
}

