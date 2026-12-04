# Routing Strategy & Navigation Topology
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Routing Overview

Routing in the LMS platform is structured hierarchically around **Layout Shells** using Angular's standalone `loadChildren` and `loadComponent` APIs.

```mermaid
flowchart TD
    Root["/"] -->|Redirect| OPAC["/opac (Public Layout)"]
    Root --> Auth["/auth/login (Auth Layout)"]
    Root --> Admin["/platform-admin (Admin Layout)"]
    Root --> InstAdmin["/institution-admin (Admin Layout)"]
    Root --> Desk["/librarian (Admin Layout)"]
    Root --> Member["/member (Member Layout)"]
    Root --> Err401["/unauthorized (Standalone Shell)"]
    Root --> Err403["/forbidden (Standalone Shell)"]
    Root --> Err404["/** (404 Not Found Shell)"]
```

---

## 2. Route Configuration Matrix

| Route Path | Shell Layout | Security Scope | Target Feature Module |
| :--- | :--- | :---: | :--- |
| `/` | `PublicLayoutComponent` | Public | Redirects to `/opac` |
| `/opac` | `PublicLayoutComponent` | Public | `PUBLIC_OPAC_ROUTES` (Catalog Discovery) |
| `/auth/login` | `AuthLayoutComponent` | Public / Anonymous | `AUTH_ROUTES` (Authentication placeholder) |
| `/platform-admin` | `AdminLayoutComponent` | Super Admin | `PLATFORM_ADMIN_ROUTES` (Tenant KPIs) |
| `/institution-admin` | `AdminLayoutComponent` | Institution Admin | `INSTITUTION_ADMIN_ROUTES` (Branch KPIs) |
| `/librarian` | `AdminLayoutComponent` | Librarian | `LIBRARIAN_ROUTES` (Barcode Desk) |
| `/member` | `MemberLayoutComponent` | Member | `MEMBER_ROUTES` (Patron Dashboard) |
| `/unauthorized` | Standalone | Public | 401 Authentication Required |
| `/forbidden` | Standalone | Public | 403 Access Forbidden |
| `**` (Wildcard) | Standalone | Public | 404 Page Not Found |
