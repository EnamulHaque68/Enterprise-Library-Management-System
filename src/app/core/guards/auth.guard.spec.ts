import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
  let router: any;
  let authService: any;

  beforeEach(() => {
    router = { navigate: () => Promise.resolve(true) };
    authService = {
      isAuthenticated: () => false,
      getAccessToken: () => null
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: Router, useValue: router },
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should allow navigation when user is authenticated', () => {
    authService.isAuthenticated = () => true;

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/admin' } as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect to /auth/login when user is not authenticated', () => {
    let navigateUrl = '';
    router.navigate = (url: any[]) => {
      navigateUrl = url[0];
      return Promise.resolve(true);
    };

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/admin' } as any)
    );

    expect(result).toBe(false);
    expect(navigateUrl).toBe('/auth/login');
  });
});
