# Angular Frontend Authentication Integration

## 1. Architectural Strategy

The Angular 22 client implements a modular, reactive authentication subsystem:

- **State Management**: Angular Signals (`currentUser = signal<UserDto | null>(...)`, `isAuthenticated = computed(...)`).
- **Token Storage**: Short-lived JWT access tokens stored in `sessionStorage` (`lms_access_token`, `lms_refresh_token`).
- **Automated Injection**: `authInterceptor` automatically attaches `Authorization: Bearer <token>` to outgoing API requests.
- **Unauthorized Catch**: 401 Unauthorized responses trigger automatic session termination and redirection to `/auth/login`.
- **Navigation Protection**: 
  - `authGuard`: Protects private administrative and patron routes.
  - `guestGuard`: Prevents authenticated users from seeing the sign-in form.

---

## 2. Component Hierarchy

```
src/app/
├── core/
│   ├── guards/
│   │   ├── auth.guard.ts         (Protects authenticated routes)
│   │   └── guest.guard.ts        (Redirects authenticated users away from /login)
│   ├── interceptors/
│   │   └── auth.interceptor.ts   (Injects Bearer token & handles 401s)
│   ├── models/
│   │   └── auth.models.ts        (LoginRequest, AuthResponse, UserDto)
│   └── services/
│       └── auth.service.ts       (Login, logout, token state management)
└── features/
    └── auth/
        ├── auth.routes.ts        (Lazy-loaded /auth routes)
        └── login.component.ts    (Reactive login form with validation)
```
