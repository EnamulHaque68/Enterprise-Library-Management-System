# Angular Directory & Workspace Structure
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Directory Tree Layout

```text
LibraryManagementSystems/
├── angular.json                                     # Angular CLI workspace configuration
├── package.json                                     # Angular 22 & TypeScript dependencies
├── tsconfig.json                                    # Base TypeScript compiler settings
├── tsconfig.app.json                                # Application build configuration
├── tsconfig.spec.json                               # Vitest testing configuration
├── src/
│   ├── main.ts                                      # Application bootstrap entry point
│   ├── index.html                                   # Root HTML document
│   ├── styles.scss                                  # Master styling imports
│   ├── environments/                                # Environment-specific configurations
│   │   ├── environment.ts                           # Default development environment
│   │   ├── environment.development.ts               # Local development overrides
│   │   └── environment.production.ts                # Production deployment settings
│   ├── styles/                                      # Enterprise Design System tokens
│   │   ├── _tokens.scss                             # CSS variables (colors, radii, spacing)
│   │   ├── _reset.scss                              # Modern CSS baseline
│   │   ├── _typography.scss                         # Font stacks and sizing utilities
│   │   └── _layout.scss                             # Responsive grid and flex helpers
│   └── app/
│       ├── app.component.ts                         # Root application shell
│       ├── app.config.ts                            # Application providers (Router, HttpClient)
│       ├── app.routes.ts                            # Master routing definitions
│       ├── core/                                    # Singleton application services
│       │   ├── models/                              # Core DTOs (ProblemDetails, TenantContext)
│       │   ├── services/                            # ApiService, TenantContextService, ToastService
│       │   ├── interceptors/                        # CorrelationId, TenantHeader, Error, Loading
│       │   └── guards/                              # AuthGuard, RoleGuard
│       ├── layouts/                                 # Shell layouts
│       │   ├── admin-layout/                        # Staff & Admin multi-tier navigation
│       │   ├── public-layout/                       # Open OPAC header & footer
│       │   ├── auth-layout/                         # Centered authentication panel
│       │   └── member-layout/                       # Patron self-service shell
│       ├── shared/                                  # Reusable UI components & utilities
│       │   ├── components/                          # Button, Input, Modal, Table, Pagination
│       │   ├── directives/                          # HasPermission, Autofocus
│       │   ├── pipes/                               # LocalizedDate, CopyStatusBadge
│       │   ├── models/                              # TableColumn, BreadcrumbItem, PagedResult
│       │   └── validators/                          # AppValidators (whitespace, email)
│       └── features/                                # Lazy-loaded feature route modules
│           ├── platform-admin/                      # SaaS Super Admin operations
│           ├── institution-admin/                   # Branch & Staff administration
│           ├── librarian/                           # Circulation Desk & scan workflows
│           ├── member/                              # Patron borrowing & account views
│           ├── public-opac/                         # Public catalog discovery
│           ├── auth/                                # Login & account recovery
│           └── error-pages/                         # 401, 403, and 404 error displays
```
