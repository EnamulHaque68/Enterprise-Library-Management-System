import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';
import { AuthResponse } from '../models/auth.models';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const mockToast = {
    success: () => {},
    error: () => {},
    info: () => {}
  };

  const mockRouter = {
    navigate: () => Promise.resolve(true)
  };

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ToastService, useValue: mockToast },
        { provide: Router, useValue: mockRouter }
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
  });

  it('should be created and start unauthenticated', () => {
    expect(service).toBeTruthy();
    expect(service.isAuthenticated()).toBe(false);
    expect(service.currentUser()).toBeNull();
  });

  it('should store tokens and update currentUser on successful login', () => {
    const mockResponse: AuthResponse = {
      succeeded: true,
      accessToken: 'test-jwt-token',
      refreshToken: 'test-refresh-token',
      expiresAtUtc: new Date().toISOString(),
      user: {
        id: '11111111-1111-1111-1111-111111111111',
        username: 'john_doe',
        email: 'john@example.com',
        firstName: 'John',
        lastName: 'Doe',
        roles: ['Librarian'],
        permissions: ['Catalog.View']
      }
    };

    service.login({ usernameOrEmail: 'john@example.com', password: 'Password123!' }).subscribe(res => {
      expect(res.succeeded).toBe(true);
      expect(service.isAuthenticated()).toBe(true);
      expect(service.currentUser()?.firstName).toBe('John');
      expect(service.getAccessToken()).toBe('test-jwt-token');
      expect(service.getRefreshToken()).toBe('test-refresh-token');
    });

    const req = httpMock.expectOne('/api/v1/auth/login');
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('should clear tokens and user state on logout', () => {
    sessionStorage.setItem('lms_access_token', 'token');
    sessionStorage.setItem('lms_refresh_token', 'refresh');
    service.currentUser.set({
      id: '123',
      username: 'user',
      email: 'u@e.com',
      firstName: 'A',
      lastName: 'B',
      roles: [],
      permissions: []
    });

    service.logout();

    const req = httpMock.expectOne('/api/v1/auth/logout');
    expect(req.request.method).toBe('POST');
    req.flush({ message: 'Logged out' });

    expect(service.isAuthenticated()).toBe(false);
    expect(service.getAccessToken()).toBeNull();
    expect(service.getRefreshToken()).toBeNull();
  });
});
