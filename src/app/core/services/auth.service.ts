import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, catchError, of, throwError } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest, UserDto } from '../models/auth.models';
import { ToastService } from './toast.service';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly tokenKey = 'lms_access_token';
  private readonly refreshTokenKey = 'lms_refresh_token';
  private readonly userKey = 'lms_current_user';
  private readonly baseUrl = '/api/v1/auth';

  readonly currentUser = signal<UserDto | null>(this.getStoredUser());
  readonly isAuthenticated = computed(() => !!this.currentUser());

  constructor(
    private http: HttpClient,
    private router: Router,
    private toastService: ToastService
  ) {}

  login(credentials: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, credentials).pipe(
      tap(response => {
        if (response.succeeded && response.accessToken && response.user) {
          this.setSession(response.accessToken, response.refreshToken ?? null, response.user);
          this.toastService.success(`Welcome back, ${response.user.firstName}!`, 'Login Successful');
        }
      }),
      catchError(error => {
        const message = error.error?.detail || error.error?.message || 'Authentication failed. Please verify your credentials.';
        this.toastService.error(message, 'Login Failed');
        return throwError(() => error);
      })
    );
  }

  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/register`, data).pipe(
      tap(response => {
        if (response.succeeded && response.accessToken && response.user) {
          this.setSession(response.accessToken, response.refreshToken ?? null, response.user);
          this.toastService.success(`Welcome to Enterprise LMS, ${response.user.firstName}!`, 'Account Created');
        }
      }),
      catchError(error => {
        const message = error.error?.detail || error.error?.message || 'Registration failed. Please check your information.';
        this.toastService.error(message, 'Registration Failed');
        return throwError(() => error);
      })
    );
  }

  logout(): void {
    const refreshToken = this.getRefreshToken();
    if (refreshToken) {
      this.http.post(`${this.baseUrl}/logout`, { refreshToken }).subscribe({
        next: () => {},
        error: () => {}
      });
    }

    this.clearSession();
    this.router.navigate(['/auth/login']);
    this.toastService.info('You have been logged out.', 'Session Ended');
  }

  getDefaultRouteForUser(): string {
    const user = this.currentUser();
    const roles = user?.roles || [];
    if (roles.includes('SuperAdmin')) return '/platform-admin';
    if (roles.includes('InstitutionAdmin')) return '/institution-admin';
    if (roles.includes('Librarian')) return '/librarian';
    if (roles.includes('Member')) return '/member';
    return '/opac';
  }

  forgotPassword(email: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/forgot-password`, { email }).pipe(
      tap(() => {
        this.toastService.success(
          'If the email address exists in the system, a password reset link has been dispatched.',
          'Reset Link Sent'
        );
      }),
      catchError(error => {
        const message = error.error?.detail || error.error?.message || 'Failed to submit password reset request.';
        this.toastService.error(message, 'Request Failed');
        return throwError(() => error);
      })
    );
  }

  getAccessToken(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  getRefreshToken(): string | null {
    return sessionStorage.getItem(this.refreshTokenKey);
  }

  private setSession(accessToken: string, refreshToken: string | null, user: UserDto): void {
    sessionStorage.setItem(this.tokenKey, accessToken);
    if (refreshToken) {
      sessionStorage.setItem(this.refreshTokenKey, refreshToken);
    }
    sessionStorage.setItem(this.userKey, JSON.stringify(user));
    this.currentUser.set(user);
  }

  private clearSession(): void {
    sessionStorage.removeItem(this.tokenKey);
    sessionStorage.removeItem(this.refreshTokenKey);
    sessionStorage.removeItem(this.userKey);
    this.currentUser.set(null);
  }

  private getStoredUser(): UserDto | null {
    try {
      const stored = sessionStorage.getItem(this.userKey);
      return stored ? JSON.parse(stored) : null;
    } catch {
      return null;
    }
  }
}
