# Refactoring Changelog
## Enterprise Multi-Tenant Library Management System

**Date:** 2026-12-04  

---

## Summary of Changes

### Security & Multi-Tenancy
- `src/Host/LMS.Api/Program.cs`:
  - Reordered middleware so `app.UseAuthentication()` executes prior to `app.UseMultiTenancy()`.
  - Hydrated `ITenantStore` from `[platform].[Tenants]` during startup initialization.
- `src/BuildingBlocks/BuildingBlocks.MultiTenancy/Middleware/TenantResolutionMiddleware.cs`:
  - Added cross-tenant header spoofing check (`HasCrossTenantHeaderSpoofingAsync`) returning `403 Forbidden` if an authenticated non-platform user sends an `X-Tenant-Id` / `X-Tenant-Code` overriding their JWT `tenant_id` claim.
  - Removed insecure dynamic synthesis of arbitrary tenants from client headers; unregistered header/host tenants now return `400 Bad Request`.
- `src/BuildingBlocks/BuildingBlocks.MultiTenancy/Stores/ITenantStore.cs` & `DefaultTenantStore.cs`:
  - Added `Upsert(TenantInfo)` contract method so DB tenant creation/status updates synchronize immediately with runtime tenant resolution.
- `src/BuildingBlocks/BuildingBlocks.Infrastructure/Platform/PlatformAdminService.cs`:
  - Synced tenant status updates into optional `ITenantStore`.
- `src/Host/LMS.Api/Controllers/SystemController.cs`:
  - Disabled `/api/v1/system/error-test` when running in `Production` (`404 NotFound`).
- `src/BuildingBlocks/BuildingBlocks.Authorization/Handlers/BranchScopeAuthorizationHandler.cs` & `DependencyInjection.cs`:
  - Implemented and registered `BranchScopeAuthorizationHandler` for `BranchScopeRequirement`.

### Clean Architecture, Domain Invariants & Background Jobs
- `src/Host/LMS.Api/Controllers/EventsController.cs`, `ReadingProgramsController.cs`, `ILibraryEventService.cs`, `LibraryEventService.cs`, `IReadingProgramService.cs`, `ReadingProgramService.cs`:
  - Removed direct `LmsDbContext` constructor dependencies from API controllers; moved current-member lookup into service methods `GetMyRegistrationsAsync` and `GetMyEnrollmentsAsync`.
- `src/BuildingBlocks/BuildingBlocks.Infrastructure/BackgroundJobs/ScheduledTasksWorker.cs`:
  - Scoped background sweeps per active tenant via `ITenantScopeExecutor.ExecuteInTenantScopeAsync(...)`; enriched due-reminder notifications with real member names and book titles.
- `src/BuildingBlocks/BuildingBlocks.Infrastructure/Search/GlobalSearchService.cs`:
  - Aligned admin role checks to seeded roles (`SuperAdmin`, `InstitutionAdmin`, `Librarian`).
- `src/BuildingBlocks/BuildingBlocks.Domain/Entities/Circulation/Loan.cs`, `Inventory/BookCopy.cs`, `Finance/FineCharge.cs`:
  - Added explicit domain state-transition/invariant methods (`Loan.MarkReturned`, `Loan.ExtendDueDate`, `BookCopy.MarkIssued`, `BookCopy.TransitionStatus`, `FineCharge.ApplyPayment`, `FineCharge.ApplyWaiver`).
- `src/BuildingBlocks/BuildingBlocks.Infrastructure/Integrations/IntegrationService.cs`:
  - Logged warnings on failed OpenLibrary metadata HTTP lookups instead of empty `catch`; ensured safe `Authors` fallback when external API omits author names.
- `src/BuildingBlocks/BuildingBlocks.Infrastructure/Data/Seeding/LmsDbContextSeeder.cs`:
  - Added `SeedDefaultAuditLogsAsync` and seeded realistic compliance/activity trail records into `[audit].[AuditLogs]`.

### Angular Frontend, UX & Design System
- `src/app/layouts/admin-layout/admin-layout.component.ts`:
  - Fixed sticky independently-scrollable sidebar (`position: sticky; top: 0; height: 100vh; overflow-y: auto`) so main workspace content never hides off-screen.
  - Replaced hardcoded topbar profile with live `AuthService.currentUser()` data, added **Sign Out** button, added permission/role-based navigation visibility via `PermissionService`, and added ARIA attributes.
- `src/app/app.config.ts`:
  - Enabled `withInMemoryScrolling({ scrollPositionRestoration: 'top' })`.
- `src/app/app.routes.ts`, `src/app/core/guards/permission.guard.ts`, `role.guard.ts`, `permission.guard.spec.ts`:
  - Enforced `authGuard`, `roleGuard`, and `permissionGuard` across staff/admin routes; fixed denied fallback redirect from non-existent `/dashboard` to `/forbidden`.
- `src/app/features/librarian/librarian-home.component.ts`:
  - Added `RouterModule` import so `routerLink="/circulation"` operates correctly.
- `src/app/core/services/auth.service.ts` & `search.service.spec.ts`:
  - Standardized `AuthService` `baseUrl` to `/api/v1/auth` (routed via `apiBaseUrlInterceptor`) and added `httpMock.verify()` cleanup in `search.service.spec.ts`.
- `src/app/shared/pipes/localized-date.pipe.ts` & `lms-currency.pipe.ts`:
  - Fixed UTF-8 mojibake `'â€”'` -> `'—'`; created reusable `LmsCurrencyPipe` (`lmsCurrency`) and applied it across `InstitutionAdminHomeComponent`, `FinancialDashboardComponent`, `ProcurementDashboardComponent`, and `MemberHomeComponent`.
- `src/app/features/audit-logs/audit-logs-dashboard.component.ts` & `src/app/core/services/audit.service.ts`:
  - Fixed `entityId` null safety, mapped `fromDate`/`toDate` to backend `fromUtc`/`toUtc` on query and CSV export, added error alert banner, applied CSS design tokens, and added `role="dialog"` / `aria-modal="true"` / Escape close on the Diff modal.

### Automated Tests Updated/Added
- `tests/LMS.ArchitectureTests/CleanArchitectureTests.cs`: Added `ApiControllers_ShouldNotDependDirectlyOnDbContext`.
- `tests/LMS.UnitTests/MultiTenancy/TenantResolutionAndContextTests.cs`: Added `TenantResolutionMiddleware_RejectsCrossTenantHeaderSpoofing_With403Forbidden` and `TenantResolutionMiddleware_RejectsUnregisteredHeaderTenantId_With400BadRequest`.
- `tests/LMS.UnitTests/Members/MemberPortalServiceTests.cs`: Implemented `RegisterAsync` on `FakeAuthService`.
- `tests/LMS.UnitTests/Integrations/ExternalIntegrationManagementTests.cs`: Replaced live external HTTPS dependency with deterministic `StubIntegrationHttpMessageHandler`.
