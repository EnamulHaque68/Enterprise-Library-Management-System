# Frontend Architecture Specification (Angular 22+)
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Architectural Philosophy

The frontend of the Enterprise Multi-Tenant Library Management System (LMS) is engineered as a modern, reactive, standalone **Single Page Application (SPA)** powered by **Angular 22+**, **TypeScript 6+**, and **Angular Signals**.

### Core Technical Directives:
- **100% Standalone Component Architecture**: Zero `NgModule` usage. All components, directives, and pipes declare `standalone: true` with explicit imports.
- **Signal-Based Reactivity**: Core application state, view models, and derived properties leverage `signal()` and `computed()`. RxJS is reserved for asynchronous event orchestration, HTTP interceptors, and debounced typeaheads.
- **Fine-Grained Lazy Loading**: Every feature domain is loaded on demand using `loadChildren` and `loadComponent` route configurations.
- **Enterprise Design Tokens**: Standardized CSS custom properties for spacing, typography, elevation, and multi-tenant branding.
- **Server-Mirrored Validation**: Reactive forms strictly bound to server-side validation rules and RFC 7807 ProblemDetails responses.

---

## 2. Five Interface Personas & Layout Shells

The SPA hosts five distinct operational surfaces:

```mermaid
graph TD
    User([User Ingress]) --> Host[Angular SPA Host]

    Host --> PublicShell["Public Layout Shell (/opac)"]
    Host --> AuthShell["Auth Layout Shell (/auth)"]
    Host --> AdminShell["Admin & Staff Shell (/platform-admin, /institution-admin, /librarian)"]
    Host --> MemberShell["Member Layout Shell (/member)"]

    PublicShell --> OPAC["Public OPAC Discovery"]
    AuthShell --> Login["Authentication & Password Management"]
    AdminShell --> Platform["Platform Super Admin Portal"]
    AdminShell --> InstAdmin["Institution Admin Portal"]
    AdminShell --> Circulation["Librarian Desk & Barcode Scanning"]
    MemberShell --> PatronPortal["Patron Self-Service Portal"]
```

---

## 3. Component Invariants: The Four Mandatory View States

Every data-driven component within the LMS platform must explicitly account for four visual states:
1. **Loading State**: Rendered via `<app-loading-spinner>` or `<app-skeleton-loader>`. Never leave the interface frozen or unresponsive.
2. **Empty State**: Rendered via `<app-empty-state>` when queries return zero results. Includes clear guidance and action buttons.
3. **Error State**: Rendered via `<app-error-state>` when backend failures occur. Displays friendly instructions and the distributed trace correlation ID (`X-Correlation-Id`).
4. **Data / Success State**: Responsive tables (`<app-data-table>`), cards (`<app-card>`), or grids with pagination (`<app-pagination>`).
