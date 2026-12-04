# 19-Phase Project Roadmap & Phase Specifications

This document outlines the sequential 19-phase engineering delivery plan for the Enterprise Multi-Tenant Library Management System.

---

## 1. 19-Phase Sequential Delivery Pipeline

```
[ PHASE 01: Project Discovery & Requirement Analysis ] (CURRENT)
      │
      ▼
[ PHASE 02: System Architecture & Technical Design ]
      │
      ▼
[ PHASE 03: Backend & Frontend Solution Foundation ]
      │
      ▼
[ PHASE 04: Database Design & Infrastructure ]
      │
      ▼
[ PHASE 05: Authentication, Authorization & Tenant Security ]
      │
      ▼
[ PHASE 06: Library, Branch & Master Data Management ]
      │
      ▼
[ PHASE 07: Book Catalog & Physical Inventory ]
      │
      ▼
[ PHASE 08: Member & Membership Management ]
      │
      ▼
[ PHASE 09: Circulation Management ]
      │
      ▼
[ PHASE 10: Reservation & Queue Management ]
      │
      ▼
[ PHASE 11: Fines, Charges & Payments ]
      │
      ▼
[ PHASE 12: Acquisition & Procurement ]
      │
      ▼
[ PHASE 13: Notifications, SignalR & Background Worker ]
      │
      ▼
[ PHASE 14: OPAC & Member Self-Service Portal ]
      │
      ▼
[ PHASE 15: Digital Library & Advanced Operations ]
      │
      ▼
[ PHASE 16: Search, Import, Export & Integrations ]
      │
      ▼
[ PHASE 17: Dashboards, Reports & Analytics ]
      │
      ▼
[ PHASE 18: Audit, Settings, Security & Complete Testing ]
      │
      ▼
[ PHASE 19: Production Deployment & Final Handover ]
```

---

## 2. Phase-by-Phase Detailed Specifications

### PHASE 01: Project Discovery & Requirement Analysis
- **Objective**: Establish complete functional and architectural requirements baseline.
- **Scope**: Workspace inspection, SRS v1.0 vs v2.0 analysis, 25-module discovery, 30 workflows, traceability matrix, risk register.
- **Deliverables**: Complete documentation set under `/docs`.
- **Exit Criteria**: All 20 verification checks pass; Phase 1 report approved by user.

### PHASE 02: System Architecture & Technical Design
- **Objective**: Finalize deep technical architecture, project interfaces, MediatR CQRS pipeline, and ADRs.
- **Scope**: BuildingBlocks design, module contracts, pipeline behaviors, outbox pattern design.
- **Deliverables**: Detailed technical architecture specifications and system diagrams.
- **Exit Criteria**: Architecture approved; ready for solution scaffolding.

### PHASE 03: Backend & Frontend Solution Foundation
- **Objective**: Scaffold .NET 9 Modular Monolith solution and Angular 21+ SPA project.
- **Scope**: Create `src/Host/LMS.Api`, `src/BuildingBlocks/*`, `src/Modules/*`, `src/Workers/LMS.Worker`, and `src/Frontend/lms-ui`.
- **Deliverables**: Compiling .NET 9 solution and running Angular 21+ frontend skeleton.
- **Exit Criteria**: Clean build on backend (`dotnet build`) and frontend (`npm start`).

### PHASE 04: Database Design & Infrastructure
- **Objective**: Finalize physical EF Core configurations, migrations, and shared multi-tenant database schema.
- **Scope**: 16 logical schemas, `BaseDbContext`, EF Core interceptors (Audit, Tenant, Outbox), initial migration.
- **Deliverables**: Working database migrations and seed script.
- **Exit Criteria**: Database updates successfully applied without errors.

### PHASE 05: Authentication, Authorization & Tenant Security (M01, M02)
- **Objective**: Implement multi-tenant authentication, JWT token rotation, RBAC, and branch scoping.
- **Scope**: Tenant resolution middleware, login/refresh endpoints, role/permission management endpoints and screens.
- **Deliverables**: Secure auth pipeline, user management UI, cross-tenant isolation tests.
- **Exit Criteria**: Tenant A cannot access Tenant B; login and permission checks pass.

### PHASE 06: Library, Branch & Master Data Management (M03)
- **Objective**: Implement institutional profiles, multi-branch network, physical shelving hierarchy, and calendar.
- **Scope**: Library and branch CRUD, location hierarchy (floor to rack), holiday management.
- **Deliverables**: Branch management APIs and Angular settings screens.
- **Exit Criteria**: Branch isolation and location hierarchy verified.

### PHASE 07: Book Catalog & Physical Inventory (M04, M05)
- **Objective**: Implement bibliographic book catalog and physical copy inventory with unique accessioning.
- **Scope**: Books, authors, publishers, categories, physical copies, barcodes, accession numbers, copy status transitions.
- **Deliverables**: Catalog management UI, copy registration screen, barcode generator.
- **Exit Criteria**: Copy accession uniqueness per tenant verified; status transitions enforced.

### PHASE 08: Member & Membership Management (M06, M07)
- **Objective**: Implement member registration, membership tiers, and borrowing policy rules.
- **Scope**: Patron profiles, student/faculty metadata, library card generation, loan limit and fine rate rules.
- **Deliverables**: Member directory, registration forms, policy configuration matrix.
- **Exit Criteria**: Borrowing policy evaluation verified for different member tiers.

### PHASE 09: Circulation Management (M08)
- **Objective**: Implement core desk circulation: book issue, return, renewal, and active loan tracking.
- **Scope**: Atomic issue and return commands, due date calculations, concurrency tokens (`RowVersion`), fast desk screens.
- **Deliverables**: High-speed circulation desk UI, active loan table, printable receipts.
- **Exit Criteria**: Concurrent issue test succeeds (zero duplicate loans); atomic returns verified.

### PHASE 10: Reservation & Queue Management (M09)
- **Objective**: Implement waitlist reservation queue and automated hold allocation.
- **Scope**: Place reservation, deterministic FIFO queue, hold allocation upon book return, hold expiration timer.
- **Deliverables**: Reservation queue UI, hold claiming screen, queue advancement tests.
- **Exit Criteria**: Next member in queue receives hold when book is returned.

### PHASE 11: Fines, Charges & Payments (M10)
- **Objective**: Implement overdue fine assessments, lost/damaged fees, payment collection, and adjustments.
- **Scope**: Deterministic fine calculation, payment allocations, printable receipts, audited fine adjustments.
- **Deliverables**: Finance ledger UI, record payment modal, printable receipt view.
- **Exit Criteria**: Fine formula verified; payments reduce balances accurately.

### PHASE 12: Acquisition & Procurement (M12) + Inventory Stocktake (M11)
- **Objective**: Implement vendor purchasing, PO goods receiving into copies, and shelf stocktaking.
- **Scope**: Purchase requests, PO approval, goods receiving, barcode stocktake sessions, discrepancy reports.
- **Deliverables**: Procurement UI, receiving screen, stocktaking audit tool.
- **Exit Criteria**: PO receiving creates physical copies in accession inventory.

### PHASE 13: Notifications, SignalR & Background Worker (M13, M24)
- **Objective**: Implement real-time desk updates and automated background jobs via `LMS.Worker`.
- **Scope**: SignalR circulation hub, background worker polling Transactional Outbox, due-soon reminders.
- **Deliverables**: Working `LMS.Worker` service, in-app notification toasts, SignalR live refresh.
- **Exit Criteria**: Background worker reliably processes outbox messages without loss.

### PHASE 14: OPAC & Member Self-Service Portal (M14, M15)
- **Objective**: Deliver public catalog discovery and authenticated patron self-service portal.
- **Scope**: Anonymous OPAC search with availability counts, member dashboard (active loans, renewals, reservations).
- **Deliverables**: Public OPAC layout and Member Portal layout.
- **Exit Criteria**: OPAC exposes zero private member data; members can renew eligible loans.

### PHASE 15: Digital Library & Advanced Operations (M16, M23)
- **Objective**: Implement digital document management, secure viewing, inter-library loans, and seat bookings.
- **Scope**: Expiring signed URLs for digital assets, ILL request workflow, study carrel reservations.
- **Deliverables**: Digital library catalog, document viewer, seat booking screen.
- **Exit Criteria**: Time-limited access tokens validated.

### PHASE 16: Search, Import, Export & Integrations (M21, M24)
- **Objective**: Implement global omnibox search, bulk catalog/member imports, and hardware scanner tuning.
- **Scope**: Multi-field omnibox, CSV bulk import with row validation, keyboard-wedge scanner optimization.
- **Deliverables**: Global search navbar, bulk import wizard.
- **Exit Criteria**: Bulk import handles 1,000 records safely with preview and error reporting.

### PHASE 17: Dashboards, Reports & Analytics (M17, M18)
- **Objective**: Deliver role-specific KPI dashboards and comprehensive operational/financial reports.
- **Scope**: Super Admin, Institution Admin, Librarian dashboards; reports with CSV/Excel/PDF export.
- **Deliverables**: 4 distinct role dashboards, reporting catalog screen.
- **Exit Criteria**: Dashboard KPIs reconcile with authoritative transactional data.

### PHASE 18: Audit, Settings, Security & Complete Testing (M19, M20, M22)
- **Objective**: Implement immutable audit explorer, institution settings, and execute the full test suite.
- **Scope**: Audit trail search, settings screens, events module, automated test execution (Unit, Integration, Security).
- **Deliverables**: Audit log viewer, full test execution report with 100% pass rate.
- **Exit Criteria**: All security, concurrency, and cross-tenant tests pass.

### PHASE 19: Production Deployment & Final Handover (M25)
- **Objective**: Containerize application, configure production environment, and prepare operational runbooks.
- **Scope**: Dockerfiles, health probes (`/health/live`, `/health/ready`), backup validation, admin/librarian guides.
- **Deliverables**: Production Docker compose/images, deployment guide, operational runbooks.
- **Exit Criteria**: Zero-warning build, passing health checks, complete documentation package.
