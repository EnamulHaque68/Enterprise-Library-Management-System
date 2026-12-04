# Frontend Architecture Design (Angular 21+)

## 1. Frontend Technology Stack & Philosophy

- **Framework**: Angular 21+ with TypeScript 5.6+.
- **Component Architecture**: 100% **Standalone Components** (`standalone: true`). NgModules are completely deprecated.
- **Reactivity Model**: **Angular Signals** for local component reactivity, view models, and derived states; **RxJS** for asynchronous event streams, debounced type-ahead search, and HTTP interceptors.
- **Routing**: Lazy-loaded feature routes utilizing modern `loadComponent` and `loadChildren`.
- **Forms**: Strictly typed **Reactive Forms** (`FormGroup`, `FormControl`) with server-mirrored validation.
- **Styling & Design System**: Tailwind CSS or Angular Material design tokens, mobile-first responsive layout (375px, 768px, 1280px breakpoints), WCAG 2.1 AA accessibility compliance.

---

## 2. Directory Structure Layout

```
src/app/
├── core/                                # Singleton cross-cutting services & guards
│   ├── auth/                            # AuthService, TokenStorageService, CurrentUserService
│   ├── tenancy/                         # TenantContextService, SubdomainResolver
│   ├── guards/                          # AuthGuard, RoleGuard, TenantActiveGuard, BranchScopeGuard
│   ├── interceptors/                    # TenantHeaderInterceptor, AuthBearerInterceptor, ErrorInterceptor
│   └── services/                        # NotificationToastService, SignalRClientService, ThemeService
├── layouts/                             # 5 Dedicated Layout Shells
│   ├── super-admin-layout/              # SaaS platform tenant management shell
│   ├── institution-admin-layout/        # Institution configuration, staff, policy shell
│   ├── librarian-layout/                # High-speed desk circulation & barcode desk shell
│   ├── member-layout/                   # Patron self-service portal shell
│   └── public-opac-layout/              # Open discovery catalog shell (zero private data)
├── shared/                              # Reusable UI controls & components
│   ├── components/                      # DataTable, SearchInput, ModalDialog, ConfirmDialog, EmptyState
│   ├── directives/                      # HasPermissionDirective, AutofocusDirective, BarcodeScannerDirective
│   ├── pipes/                           # LocalizedDatePipe, CurrencyFormatterPipe, CopyStatusBadgePipe
│   └── models/                          # PagedResult, ResultEnvelope, CommonTypes
└── features/                            # Lazy-Loaded Feature Modules
    ├── auth/                            # Login, ForgotPassword, ResetPassword
    ├── platform-tenants/                # Tenant provisioning, subscription monitoring
    ├── library-branches/                # Branch management, shelf hierarchy tree
    ├── catalog/                         # Bibliographic book CRUD, author & category taxonomies
    ├── inventory/                       # Copy accessioning, barcode label printing, stocktake
    ├── members/                         # Member directory, registration, card printing
    ├── policies/                        # Borrowing rules, fine rates, grace periods
    ├── circulation/                     # Desk issue/return tabs, active loans, receipts
    ├── reservations/                    # Waitlist queue, hold pickup alerts
    ├── finance/                         # Fines ledger, payment modal, printable receipt
    ├── procurement/                     # Vendors, purchase orders, receiving goods
    ├── notifications/                   # Notification inbox, broadcast announcements
    ├── opac/                            # Public book search, availability, details
    ├── member-portal/                   # Patron home, active loans, self-renewals, fines
    ├── digital-library/                 # E-resource viewer, document access
    ├── reports/                         # Circulation & financial report exports
    ├── dashboards/                      # Role-specific KPI metrics
    └── audit-logs/                      # Immutable audit log search & diff modal
```

---

## 3. UI State Management & View Invariants

1. **Four Mandatory Component States**:
   Every data-driven screen must explicitly handle and render:
   - **Loading State**: Accessible skeleton loaders or progress bars (no frozen UI).
   - **Empty State**: Friendly illustration and actionable prompt (e.g. "No active loans found").
   - **Error State**: Actionable error toast or banner with correlation ID for troubleshooting.
   - **Success / Data State**: Responsive table or card grid with server-side pagination.
2. **Keyboard-First Barcode Desk Operations**:
   The Librarian Circulation Desk screen implements `AutofocusDirective` and keyboard shortcuts (`Enter` to confirm, `Esc` to clear, `F2` to toggle Issue/Return mode) optimized for rapid handheld barcode scanner input.
3. **Permission-Aware Directives**:
   Controls are dynamically displayed or hidden based on effective permissions:
   `<button *hasPermission="'Fines.Adjust'" (click)="openAdjustmentDialog()">Waive Fine</button>`
   *Note: Frontend hiding is purely UX convenience; all authorizations are enforced server-side.*
