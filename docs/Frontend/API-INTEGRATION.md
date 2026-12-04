# API Integration & Communication Architecture
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Centralized HTTP Architecture

All communication with the ASP.NET Core backend is routed through `ApiService` (`src/app/core/services/api.service.ts`) using Angular's modern `provideHttpClient(withFetch(), withInterceptors(...))`.

### Outbound Request Interceptor Chain:
1. **CorrelationIdInterceptor**: Ensures every HTTP request carries an `X-Correlation-Id` header (generated or preserved).
2. **TenantHeaderInterceptor**: Automatically injects `X-Tenant-Id` header from `TenantContextService` when a tenant is resolved.
3. **LoadingInterceptor**: Increments the active request counter in `LoadingService` on initiation and decrements upon finalization.
4. **ErrorInterceptor**: Traps HTTP errors, maps RFC 7807 ProblemDetails from the backend, and presents contextual notifications.

---

## 2. Typed API Contracts

All endpoints return strictly typed Observables:
```typescript
// Example usage:
apiService.get<SystemInfoDto>('system/info').subscribe({
  next: (info) => console.log('Backend Framework:', info.runtimeFramework),
  error: (err) => console.error('Request failed:', err)
});
```
