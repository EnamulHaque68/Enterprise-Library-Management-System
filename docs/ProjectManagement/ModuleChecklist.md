# Comprehensive 25-Module Catalogue & Specification Checklist

This document provides the definitive discovery and architectural specification for each of the 25 mandatory modules in the Enterprise Multi-Tenant Library Management System.

---

## Module Index & Granular Specification

### M01: Authentication & Account Security
- **Module Purpose**: Provides enterprise authentication, multi-tenant credential verification, token lifecycle management, and account defense.
- **Functional Scope**: Login, refresh token rotation, logout, password reset, account lockout, and session revocation.
- **Main Features**: Multi-tenant login resolution; PBKDF2/Argon2 password hashing; JWT access tokens (15-60 min); refresh token rotation; temporary lockout after 5 failed attempts.
- **User Roles**: Platform Super Admin, Institution Admin, Librarian, Member.
- **Required Permissions**: `Auth.Login`, `Auth.RevokeSession`, `Auth.ResetPassword`.
- **Related Entities**: `User`, `UserCredential`, `RefreshToken`, `UserSession`, `LoginAudit`.
- **Related APIs**: `POST /api/v1/auth/login`, `POST /api/v1/auth/refresh-token`, `POST /api/v1/auth/logout`, `POST /api/v1/auth/reset-password`.
- **Related Frontend Screens**: Login Screen, Forgot Password Screen, Reset Password Screen, Active Sessions Screen.
- **Business Rules**: BR-017, BR-026.
- **Dependencies**: `BuildingBlocks.Common`, `BuildingBlocks.MultiTenancy`.
- **Acceptance Criteria**: AC-002, AC-003.
- **Testing Requirements**: SecurityTests (invalid credentials, token expiration, lockout throttling), UnitTests (password hasher).

---

### M02: User, Role & Permission Management
- **Module Purpose**: Manages user accounts, custom roles, granular permission mapping, and branch-level scoping.
- **Functional Scope**: Staff profile CRUD, custom role authoring, permission catalogue configuration, branch assignment.
- **Main Features**: Hierarchical permission assignment (`Module.Resource.Action`); branch-restricted staff assignments; effective permission preview.
- **User Roles**: Platform Super Admin, Institution Admin.
- **Required Permissions**: `Users.View`, `Users.Create`, `Users.Update`, `Users.Deactivate`, `Roles.Manage`, `Permissions.View`.
- **Related Entities**: `User`, `Role`, `Permission`, `UserRole`, `RolePermission`, `UserBranchAssignment`.
- **Related APIs**: `GET/POST /api/v1/users`, `GET/PUT /api/v1/users/{id}`, `GET/POST /api/v1/roles`, `GET /api/v1/permissions`.
- **Related Frontend Screens**: User Management Table, User Edit Dialog, Role Matrix Screen, Permission Assignment Screen.
- **Business Rules**: BR-018, BR-019.
- **Dependencies**: `M01: Authentication`.
- **Acceptance Criteria**: AC-004, AC-005.
- **Testing Requirements**: SecurityTests (privilege escalation, branch scope violation), UnitTests (role-permission evaluator).

---

### M03: Library & Branch Management
- **Module Purpose**: Manages institution identity, physical branch network, hierarchical shelf locations, and calendar policies.
- **Functional Scope**: Library profile, multi-branch network, floors/rooms/sections/shelves/racks, holiday calendar.
- **Main Features**: Branch code uniqueness per tenant; physical shelving hierarchy; holiday schedule for due date computation.
- **User Roles**: Institution Admin, Librarian.
- **Required Permissions**: `Library.Manage`, `Branches.Manage`, `Locations.Manage`, `Calendar.Manage`.
- **Related Entities**: `Library`, `Branch`, `Location`, `LibraryHoliday`, `OperatingSchedule`.
- **Related APIs**: `GET/PUT /api/v1/library/profile`, `GET/POST /api/v1/branches`, `GET/POST /api/v1/locations`.
- **Related Frontend Screens**: Library Settings Screen, Branch Directory Screen, Location/Shelf Hierarchy Tree, Holiday Calendar.
- **Business Rules**: BR-014, BR-018.
- **Dependencies**: `BuildingBlocks.MultiTenancy`.
- **Acceptance Criteria**: AC-005.
- **Testing Requirements**: IntegrationTests (hierarchical location queries, timezone validation).

---

### M04: Book Catalog Management
- **Module Purpose**: Maintains bibliographic title and edition records, taxonomies, and multi-field discovery metadata.
- **Functional Scope**: Bibliographic books, authors, publishers, categories, subjects, languages, series.
- **Main Features**: ISBN-10/13 check-digit validation; cover image URL metadata; aggregated copy availability count; soft deletion.
- **User Roles**: Librarian, Institution Admin.
- **Required Permissions**: `Books.View`, `Books.Create`, `Books.Update`, `Books.Archive`, `Authors.Manage`, `Categories.Manage`.
- **Related Entities**: `Book`, `Author`, `Publisher`, `Category`, `BookAuthor`, `BookCategory`, `Subject`.
- **Related APIs**: `GET/POST /api/v1/books`, `GET/PUT/DELETE /api/v1/books/{id}`, `GET/POST /api/v1/authors`, `GET/POST /api/v1/categories`.
- **Related Frontend Screens**: Catalog Book List, Add/Edit Book Form, Book Detail View, Author & Category Management.
- **Business Rules**: BR-001, BR-016, BR-021.
- **Dependencies**: None (Core Master Data).
- **Acceptance Criteria**: AC-006, AC-008.
- **Testing Requirements**: UnitTests (ISBN validation, slug/search normalization), IntegrationTests (book-author relationships).

---

### M05: Physical Copy & Accession Management
- **Module Purpose**: Tracks physical inventory units, barcodes, accession numbers, lifecycle conditions, and shelf coordinates.
- **Functional Scope**: BookCopy creation, barcode/QR generation, copy condition logging, status lifecycle transitions.
- **Main Features**: `Available`, `Issued`, `Reserved`, `Lost`, `Damaged`, `Maintenance`, `Withdrawn`; accession uniqueness per tenant; optimistic locking (`RowVersion`).
- **User Roles**: Librarian, Assistant Librarian.
- **Required Permissions**: `Copies.View`, `Copies.Create`, `Copies.Update`, `Copies.AdjustStatus`, `Copies.Transfer`.
- **Related Entities**: `BookCopy`, `CopyStatusHistory`, `CopyConditionLog`.
- **Related APIs**: `GET/POST /api/v1/book-copies`, `GET /api/v1/book-copies/by-barcode/{code}`, `PATCH /api/v1/book-copies/{id}/status`.
- **Related Frontend Screens**: Copy Inventory List, Add Copies Dialog, Barcode Print Label View, Copy History Timeline.
- **Business Rules**: BR-001, BR-004, BR-005, BR-021, BR-023, BR-024.
- **Dependencies**: `M04: Book Catalog`, `M03: Library & Branch`.
- **Acceptance Criteria**: AC-006, AC-007, AC-008.
- **Testing Requirements**: ConcurrencyTests (optimistic lock validation), IntegrationTests (unique accession per tenant).

---

### M06: Member Management
- **Module Purpose**: Manages patron identity, student/faculty profiles, library cards, and account standing.
- **Functional Scope**: Member registration, unique Member Code, contact information, library card barcode generation, status lifecycle.
- **Main Features**: Active loan counter; overdue counter; total fine balance derivation; card printing.
- **User Roles**: Librarian, Institution Admin.
- **Required Permissions**: `Members.View`, `Members.Create`, `Members.Update`, `Members.Suspend`, `Members.Export`.
- **Related Entities**: `Member`, `LibraryCard`, `MemberStatusHistory`, `MemberContact`.
- **Related APIs**: `GET/POST /api/v1/members`, `GET /api/v1/members/{id}`, `GET /api/v1/members/by-card/{cardCode}`, `PUT /api/v1/members/{id}`.
- **Related Frontend Screens**: Member Directory, Member Registration Form, Member Detail 360 View, Card Print Modal.
- **Business Rules**: BR-003, BR-020, BR-021.
- **Dependencies**: `M07: Membership & Policy`.
- **Acceptance Criteria**: AC-001, AC-021.
- **Testing Requirements**: IntegrationTests (member search, card barcode uniqueness), UnitTests (account standing derivation).

---

### M07: Membership & Policy Management
- **Module Purpose**: Configures borrowing rules, loan durations, loan limits, grace periods, and fine rates per membership tier.
- **Functional Scope**: Membership types, loan policies, fine policies, reservation policies, holiday exceptions.
- **Main Features**: Tiered borrowing rules (e.g. Student: 3 books/14 days; Faculty: 10 books/30 days); daily fine rates; maximum caps.
- **User Roles**: Institution Admin.
- **Required Permissions**: `Policies.View`, `Policies.Manage`, `MembershipTypes.Manage`.
- **Related Entities**: `MembershipType`, `BorrowingPolicyRule`, `FinePolicyRule`.
- **Related APIs**: `GET/POST /api/v1/membership-types`, `GET/PUT /api/v1/policies/circulation`.
- **Related Frontend Screens**: Membership Tiers List, Borrowing Policy Matrix, Fine & Grace Period Settings.
- **Business Rules**: BR-006, BR-007, BR-009, BR-025.
- **Dependencies**: `M03: Library & Branch`.
- **Acceptance Criteria**: AC-011, AC-017.
- **Testing Requirements**: UnitTests (policy rule resolution for diverse member tiers).

---

### M08: Circulation Management
- **Module Purpose**: Orchestrates core lending operations: issue, return, renewal, and active loan tracking with transactional concurrency.
- **Functional Scope**: Issue book, return book, renew book, due date calculation, active loan list, overdue list, receipts.
- **Main Features**: Single active loan constraint; atomic issue/return transactions; keyboard-optimized desk screens; digital checkout receipts.
- **User Roles**: Librarian, Assistant Librarian.
- **Required Permissions**: `Circulation.View`, `Circulation.Issue`, `Circulation.Return`, `Circulation.Renew`, `Circulation.Override`.
- **Related Entities**: `Loan`, `LoanRenewal`, `ReturnInspection`, `CirculationReceipt`.
- **Related APIs**: `POST /api/v1/circulation/issue`, `POST /api/v1/circulation/return`, `POST /api/v1/circulation/renew`, `GET /api/v1/circulation/active-loans`.
- **Related Frontend Screens**: Circulation Desk Screen (Issue/Return fast tabs), Active Loans Table, Overdue Loans Table, Due Today Screen.
- **Business Rules**: BR-002, BR-003, BR-004, BR-006, BR-008, BR-011, BR-012, BR-024.
- **Dependencies**: `M05: Physical Copy`, `M06: Member`, `M07: Policy`.
- **Acceptance Criteria**: AC-009, AC-010, AC-011, AC-012, AC-013.
- **Testing Requirements**: Multi-threaded concurrency test (concurrent issues on same copy), IntegrationTests (atomic return & fine assessment).

---

### M09: Reservation & Queue Management
- **Module Purpose**: Manages waitlist reservations for unavailable titles and automates hold allocation and expiration.
- **Functional Scope**: Reserve title, queue positioning, hold allocation upon book return, hold expiration timer, hold claiming.
- **Main Features**: Deterministic FIFO queue ordering; hold pickup deadline (e.g. 48 hours); automatic queue advancement.
- **User Roles**: Member, Librarian.
- **Required Permissions**: `Reservations.View`, `Reservations.Create`, `Reservations.Manage`, `Reservations.Cancel`.
- **Related Entities**: `Reservation`, `ReservationHold`, `ReservationQueueHistory`.
- **Related APIs**: `GET/POST /api/v1/reservations`, `DELETE /api/v1/reservations/{id}`, `POST /api/v1/reservations/{id}/claim`.
- **Related Frontend Screens**: Reservation Queue Screen, Held Items Ready for Pickup Screen, Member My Reservations.
- **Business Rules**: BR-008, BR-013, BR-023.
- **Dependencies**: `M04: Catalog`, `M05: Copy`, `M06: Member`, `M08: Circulation`.
- **Acceptance Criteria**: AC-014, AC-015, AC-016.
- **Testing Requirements**: UnitTests (queue ordering logic), IntegrationTests (hold allocation on return, hold expiration worker).

---

### M10: Fines, Charges & Payments
- **Module Purpose**: Manages overdue fines, lost/damaged replacement fees, payments, receipts, and traceable adjustments.
- **Functional Scope**: Overdue assessment, damage charge assessment, payment collection, receipt generation, audited waivers.
- **Main Features**: Deterministic fine calculation; partial/full payments; printable receipt numbers; mandatory reason for adjustments.
- **User Roles**: Librarian (collect), Institution Admin (adjust/waive).
- **Required Permissions**: `Fines.View`, `Fines.CollectPayment`, `Fines.Adjust`.
- **Related Entities**: `FineCharge`, `Payment`, `PaymentAllocation`, `FineAdjustment`.
- **Related APIs**: `GET /api/v1/finance/fines`, `POST /api/v1/finance/payments`, `POST /api/v1/finance/adjustments`, `GET /api/v1/finance/receipts/{num}`.
- **Related Frontend Screens**: Fines Ledger Screen, Record Payment Modal, Printable Receipt Screen, Financial Adjustments Audit Screen.
- **Business Rules**: BR-009, BR-010, BR-015, BR-022.
- **Dependencies**: `M06: Member`, `M08: Circulation`.
- **Acceptance Criteria**: AC-017, AC-018, AC-019.
- **Testing Requirements**: UnitTests (fine formula, rounding guard), IntegrationTests (payment allocation against multiple charges).

---

### M11: Inventory & Stock Management
- **Module Purpose**: Performs physical shelf audits, barcode stocktaking, discrepancy analysis, and stock reconciliation.
- **Functional Scope**: Stocktaking sessions, barcode scan verification, missing/misplaced copy detection, authorized reconciliation.
- **Main Features**: Expected vs actual scan comparison; stock movement log; stock discrepancy reporting.
- **User Roles**: Librarian, Institution Admin.
- **Required Permissions**: `Inventory.View`, `Inventory.Stocktake`, `Inventory.Reconcile`.
- **Related Entities**: `StocktakeSession`, `StocktakeItem`, `StockAdjustmentLog`.
- **Related APIs**: `GET /api/v1/inventory/summary`, `POST /api/v1/inventory/stocktake/start`, `POST /api/v1/inventory/stocktake/scan`, `POST /api/v1/inventory/stocktake/{id}/reconcile`.
- **Related Frontend Screens**: Inventory Overview Dashboard, Active Stocktake Scan Screen, Discrepancy & Variance Report.
- **Business Rules**: BR-015, BR-024.
- **Dependencies**: `M05: Physical Copy`, `M03: Library & Branch`.
- **Acceptance Criteria**: AC-024.
- **Testing Requirements**: IntegrationTests (stocktake discrepancy logic, bulk barcode scan ingestion).

---

### M12: Acquisition & Procurement
- **Module Purpose**: Manages book vendor suppliers, purchase requisitions, approval routing, purchase orders, and receiving goods.
- **Functional Scope**: Vendor directory, purchase requests, approval workflows, purchase orders, receiving into accession inventory.
- **Main Features**: Purchase order line items; automated creation of `BookCopy` records upon goods receipt; receiving variance tracking.
- **User Roles**: Acquisition Officer, Institution Admin.
- **Required Permissions**: `Procurement.View`, `Procurement.Request`, `Procurement.Approve`, `Procurement.Order`, `Procurement.Receive`.
- **Related Entities**: `Vendor`, `PurchaseRequest`, `PurchaseOrder`, `POLineItem`, `GoodsReceipt`.
- **Related APIs**: `GET/POST /api/v1/procurement/vendors`, `GET/POST /api/v1/procurement/purchase-orders`, `POST /api/v1/procurement/purchase-orders/{id}/receive`.
- **Related Frontend Screens**: Vendor Management Screen, Purchase Orders Directory, PO Create/Edit Screen, Goods Receiving & Accessioning Screen.
- **Business Rules**: BR-001, BR-010.
- **Dependencies**: `M04: Catalog`, `M05: Physical Copy`.
- **Acceptance Criteria**: AC-022.
- **Testing Requirements**: IntegrationTests (PO goods receipt generates accessioned copies).

---

### M13: Notifications & Communication
- **Module Purpose**: Orchestrates multi-channel patron messaging (in-app, email, SMS) for circulation events and administrative announcements.
- **Functional Scope**: In-app alerts, email/SMS provider abstractions, notification templates, retry delivery logs.
- **Main Features**: Automated due-soon reminders, overdue notices, hold-ready alerts; template substitution; provider neutrality.
- **User Roles**: System (Automated), Institution Admin.
- **Required Permissions**: `Notifications.View`, `Notifications.ManageTemplates`, `Notifications.SendAnnouncement`.
- **Related Entities**: `NotificationMessage`, `NotificationTemplate`, `NotificationDeliveryLog`.
- **Related APIs**: `GET /api/v1/notifications/inbox`, `PATCH /api/v1/notifications/{id}/read`, `GET /api/v1/notifications/templates`.
- **Related Frontend Screens**: Notification Center Popover, Notification Inbox, Template Editor Screen, Broadcast Announcement Dialog.
- **Business Rules**: BR-017, BR-020.
- **Dependencies**: `BuildingBlocks.Messaging`, `LMS.Worker`.
- **Acceptance Criteria**: AC-023.
- **Testing Requirements**: UnitTests (template variable rendering), IntegrationTests (worker retry handling).

---

### M14: Public OPAC (Online Public Access Catalog)
- **Module Purpose**: Delivers an open public discovery catalog with faceted searching and availability while strictly protecting member privacy.
- **Functional Scope**: Anonymous catalog search, book details view, branch copy availability counts, library info.
- **Main Features**: Faceted search (category, author, branch); zero authentication required; complete absence of member data projections.
- **User Roles**: Public Visitor.
- **Required Permissions**: None (Public Anonymous Endpoints).
- **Related Entities**: None (Read-only projections of `Book`, `Author`, `Publisher`, `Category`, `BookCopy`).
- **Related APIs**: `GET /api/v1/opac/search`, `GET /api/v1/opac/books/{id}`, `GET /api/v1/opac/library-info`.
- **Related Frontend Screens**: Public OPAC Search Home, Public Search Results, Public Book Detail View, Library Hours & Location Page.
- **Business Rules**: BR-020.
- **Dependencies**: `M04: Catalog`, `M05: Copy`, `M03: Library Structure`.
- **Acceptance Criteria**: AC-020.
- **Testing Requirements**: SecurityTests (penetration assertions verifying zero member fields exposed in OPAC responses).

---

### M15: Member Self-Service Portal
- **Module Purpose**: Empowers authenticated patrons to view active loans, renew eligible items, track reservations, and view fine ledgers.
- **Functional Scope**: Member dashboard, current loans, renewal requests, reservation tracking, payment history, notification settings.
- **Main Features**: One-click eligible renewal; reservation queue standing indicator; printable digital card barcode.
- **User Roles**: Member.
- **Required Permissions**: `MemberPortal.Access` (Self-Scoped).
- **Related Entities**: None (Composite read projections over `Loan`, `Reservation`, `FineCharge`, `Member`).
- **Related APIs**: `GET /api/v1/member-portal/summary`, `GET /api/v1/member-portal/loans`, `POST /api/v1/member-portal/renew/{id}`, `POST /api/v1/member-portal/reserve/{bookId}`.
- **Related Frontend Screens**: Member Portal Dashboard, My Borrowed Books, My Reservations, Fines & Payments, My Library Card.
- **Business Rules**: BR-008, BR-020.
- **Dependencies**: `M06: Member`, `M08: Circulation`, `M09: Reservations`, `M10: Finance`.
- **Acceptance Criteria**: AC-021.
- **Testing Requirements**: SecurityTests (IDOR tests ensuring Member A cannot access Member B's portal data).

---

### M16: Digital Library & Resources
- **Module Purpose**: Catalogs institutional digital assets, PDFs, thesis documents, and research papers with secure time-limited access.
- **Functional Scope**: Digital resource metadata, asset uploading, access scope enforcement, secure viewing token generation.
- **Main Features**: Expiring signed URLs; view/download permissions; access audit logging.
- **User Roles**: Librarian, Member.
- **Required Permissions**: `Digital.View`, `Digital.Upload`, `Digital.Manage`.
- **Related Entities**: `DigitalResource`, `DigitalAccessLog`.
- **Related APIs**: `GET /api/v1/digital-resources`, `POST /api/v1/digital-resources`, `GET /api/v1/digital-resources/{id}/view-token`.
- **Related Frontend Screens**: Digital Resource Catalog, Document Upload Form, Secure Embedded Document Viewer.
- **Business Rules**: BR-017.
- **Dependencies**: Storage Abstraction (`BuildingBlocks.Infrastructure`).
- **Acceptance Criteria**: AC-001.
- **Testing Requirements**: SecurityTests (unauthorized access to signed file URLs).

---

### M17: Reports & Analytics
- **Module Purpose**: Generates operational, inventory, circulation, and financial reconciliation reports with export capabilities.
- **Functional Scope**: Daily circulation reports, overdue aging, inventory valuation, popular titles, export to CSV/Excel/PDF.
- **Main Features**: Branch-scoped data filtering; scheduled report definitions; streaming file export.
- **User Roles**: Institution Admin, Reporting User, Librarian.
- **Required Permissions**: `Reports.View`, `Reports.Export`, `Reports.Schedule`.
- **Related Entities**: `SavedReport`, `ReportExportJob`.
- **Related APIs**: `GET /api/v1/reports/circulation-summary`, `GET /api/v1/reports/financial-reconciliation`, `POST /api/v1/reports/export`.
- **Related Frontend Screens**: Reports Directory, Report Filter & Preview Screen, Export Download Center.
- **Business Rules**: BR-009, BR-018.
- **Dependencies**: `M08: Circulation`, `M10: Finance`, `M11: Inventory`.
- **Acceptance Criteria**: AC-018, AC-019.
- **Testing Requirements**: IntegrationTests (report aggregation accuracy, export file streaming).

---

### M18: Role-Specific Dashboards
- **Module Purpose**: Displays personalized, authoritative KPIs and operational task lists tailored to each user persona.
- **Functional Scope**: Super Admin metrics, Institution Admin KPIs, Librarian daily desk tasks, Member borrowing summary.
- **Main Features**: Authoritative transactional data derivation; branch-scoped metrics; fast response times.
- **User Roles**: Super Admin, Institution Admin, Librarian, Member.
- **Required Permissions**: `Dashboard.View`.
- **Related Entities**: None (High-performance read model projections).
- **Related APIs**: `GET /api/v1/dashboards/super-admin`, `GET /api/v1/dashboards/institution-admin`, `GET /api/v1/dashboards/librarian`.
- **Related Frontend Screens**: Super Admin SaaS Dashboard, Institution Admin Executive Dashboard, Librarian Desk Dashboard.
- **Business Rules**: BR-018, BR-020.
- **Dependencies**: `M08: Circulation`, `M06: Members`, `M05: Copies`.
- **Acceptance Criteria**: AC-001.
- **Testing Requirements**: UnitTests (dashboard metric calculations).

---

### M19: Audit & Activity Monitoring
- **Module Purpose**: Provides an immutable, searchable audit log of all critical business transactions and security actions.
- **Functional Scope**: Audit log recording, search filters (actor, entity, action, date range), before/after diff inspection.
- **Main Features**: Immutable records (no update/delete); correlation ID tracking; privileged action audit coverage.
- **User Roles**: Institution Admin, Super Admin.
- **Required Permissions**: `AuditLogs.View`, `AuditLogs.Export`.
- **Related Entities**: `AuditLogEntry`.
- **Related APIs**: `GET /api/v1/audit-logs`, `GET /api/v1/audit-logs/{id}`.
- **Related Frontend Screens**: Audit Log Explorer, Audit Event Detail & Diff Modal.
- **Business Rules**: BR-010, BR-015.
- **Dependencies**: `BuildingBlocks.Infrastructure` (Audit Interceptor).
- **Acceptance Criteria**: AC-019.
- **Testing Requirements**: IntegrationTests (audit entry creation on financial adjustments and status changes).

---

### M20: System Settings & Policies
- **Module Purpose**: Manages institutional preferences, operational defaults, localization, and effective-dated policy rules.
- **Functional Scope**: Institution timezone, currency symbol, date formatting, barcode conventions, policy effective dates.
- **Main Features**: Versioned policy history; local calendar settings; operational defaults.
- **User Roles**: Institution Admin.
- **Required Permissions**: `Settings.View`, `Settings.Manage`.
- **Related Entities**: `TenantSetting`, `PolicyConfiguration`.
- **Related APIs**: `GET /api/v1/settings`, `PUT /api/v1/settings`.
- **Related Frontend Screens**: General Settings Screen, Localization & Timezone Screen, Policy Versioning Screen.
- **Business Rules**: BR-014, BR-025.
- **Dependencies**: `BuildingBlocks.MultiTenancy`.
- **Acceptance Criteria**: AC-017.
- **Testing Requirements**: UnitTests (timezone evaluation, policy versioning).

---

### M21: Search, Filtering & Global Search
- **Module Purpose**: Delivers fast multi-field search and global omnibox capabilities across catalog, members, and barcodes.
- **Functional Scope**: Omnibox search, advanced multi-field catalog filtering, deterministic sorting, server-side pagination.
- **Main Features**: Multi-attribute search (title, author, ISBN, member code, barcode); permission-scoped search results.
- **User Roles**: All Authenticated Staff.
- **Required Permissions**: `Search.Omni`, `Catalog.Search`.
- **Related Entities**: Search Index Projections.
- **Related APIs**: `GET /api/v1/search/omni`, `GET /api/v1/search/catalog`.
- **Related Frontend Screens**: Top Navbar Global Omnibox, Advanced Search Modal, Faceted Search Results Screen.
- **Business Rules**: BR-018, BR-020.
- **Dependencies**: `M04: Catalog`, `M06: Members`, `M05: Copies`.
- **Acceptance Criteria**: AC-001, AC-020.
- **Testing Requirements**: IntegrationTests (search query performance, faceted filtering accuracy).

---

### M22: Events & Reading Programs
- **Module Purpose**: Manages library workshops, book club sessions, author events, summer reading challenges, and attendance.
- **Functional Scope**: Event creation, publication, member registration, capacity limits, attendance recording.
- **Main Features**: Capacity tracking; member registration confirmation; attendance reporting.
- **User Roles**: Librarian, Member, Public User.
- **Required Permissions**: `Events.View`, `Events.Manage`, `Events.Register`.
- **Related Entities**: `LibraryEvent`, `EventRegistration`, `EventAttendance`.
- **Related APIs**: `GET /api/v1/events`, `POST /api/v1/events`, `POST /api/v1/events/{id}/register`.
- **Related Frontend Screens**: Community Events Calendar, Event Detail & Registration Page, Staff Attendance Check-In Screen.
- **Business Rules**: BR-017.
- **Dependencies**: `M06: Member`.
- **Acceptance Criteria**: AC-001.
- **Testing Requirements**: UnitTests (event capacity validation).

---

### M23: Advanced Library Operations
- **Module Purpose**: Supports specialized workflows: inter-library loans (ILL), study seat bookings, and periodical/serial subscriptions.
- **Functional Scope**: ILL requests and partner tracking, reading room seat reservation, magazine/journal serial check-in.
- **Main Features**: Study desk booking with opening hours validation; serial volume tracking; ILL dispatch/receive states.
- **User Roles**: Librarian, Member.
- **Required Permissions**: `AdvancedOps.ManageILL`, `AdvancedOps.BookSeats`.
- **Related Entities**: `InterLibraryLoan`, `SeatBooking`, `PeriodicalIssue`.
- **Related APIs**: `POST /api/v1/advanced-ops/inter-library-loan`, `POST /api/v1/advanced-ops/seat-booking`.
- **Related Frontend Screens**: Inter-Library Loan Tracker, Study Room / Carrel Seat Reservation Screen, Periodicals Directory.
- **Business Rules**: BR-018.
- **Dependencies**: `M03: Library Structure`, `M05: Copies`.
- **Acceptance Criteria**: AC-001.
- **Testing Requirements**: UnitTests (seat booking capacity and operating hours validation).

---

### M24: Integrations & Automation
- **Module Purpose**: Houses hardware scanner integration, real-time SignalR hubs, and background worker automation pipelines.
- **Functional Scope**: Barcode scanner HID capture, SignalR real-time broadcast hubs, scheduled worker jobs (`LMS.Worker`).
- **Main Features**: Keyboard-wedge HID support; SignalR group isolation (`tenant_{id}`, `branch_{id}`); idempotent background jobs.
- **User Roles**: System, Librarian.
- **Required Permissions**: `Integrations.Manage`.
- **Related Entities**: `IntegrationConfig`, `OutboxMessage`, `BackgroundJobExecutionLog`.
- **Related APIs**: `GET /api/v1/integrations/status`, `/hubs/circulation`.
- **Related Frontend Screens**: Scanner Configuration Screen, Integration Health Diagnostics Screen.
- **Business Rules**: BR-011, BR-012, BR-024.
- **Dependencies**: `BuildingBlocks.Messaging`, `LMS.Worker`.
- **Acceptance Criteria**: AC-023.
- **Testing Requirements**: IntegrationTests (SignalR multi-tenant group isolation, worker idempotency).

---

### M25: Backup, Deployment & Maintenance
- **Module Purpose**: Manages system health probes, platform maintenance mode, migration tracking, and disaster recovery readiness.
- **Functional Scope**: Liveness/readiness probes, maintenance mode toggle, database migration health inspection.
- **Main Features**: `/health/live` and `/health/ready` endpoints; maintenance banner display; zero-downtime health verification.
- **User Roles**: Platform Super Admin, DevOps Engineer.
- **Required Permissions**: `Platform.Maintenance`, `Platform.Health`.
- **Related Entities**: `SystemHealthSnapshot`.
- **Related APIs**: `GET /health/live`, `GET /health/ready`, `POST /api/v1/maintenance/toggle`.
- **Related Frontend Screens**: Platform Health Monitor, System Maintenance Screen.
- **Business Rules**: BR-014, BR-026.
- **Dependencies**: All Modules.
- **Acceptance Criteria**: AC-025.
- **Testing Requirements**: HealthCheckTests (all dependency probes report healthy).
