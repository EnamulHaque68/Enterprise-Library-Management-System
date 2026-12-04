# Module Boundaries & Inter-Module Communication

## 1. Overview of 25 Modules

The system is structured as 25 distinct logical modules within a Modular Monolith. Each module has an explicit domain boundary, encapsulated state, and clean contracts.

```
+-------------------------------------------------------------------------------------+
|                                 CORE PLATFORM MODULES                               |
|  M01: Identity & Authentication    | M02: User, Role & Permissions                  |
|  M03: Library & Branch Hierarchy   | M20: System Settings & Policies                |
|  M19: Audit & Activity Monitoring  | M25: Maintenance, Backup & Diagnostics         |
+-------------------------------------------------------------------------------------+
|                              CATALOG & INVENTORY CLUSTER                            |
|  M04: Book Catalog Management      | M05: Physical Copy & Accession Management      |
|  M11: Inventory & Stock Management | M12: Acquisition & Procurement                 |
|  M16: Digital Library & Resources  | M21: Search & Global Query Engine              |
+-------------------------------------------------------------------------------------+
|                              MEMBERSHIP & PATRON CLUSTER                            |
|  M06: Member Profile Management    | M07: Membership Types & Borrowing Policies     |
|  M15: Member Self-Service Portal   | M22: Events & Reading Programs                 |
+-------------------------------------------------------------------------------------+
|                              CIRCULATION & FINANCE CLUSTER                          |
|  M08: Circulation Management       | M09: Reservation & Queue Management            |
|  M10: Fines, Charges & Payments    | M23: Advanced Library Operations (ILL/Seats)   |
+-------------------------------------------------------------------------------------+
|                              ENGAGEMENT & REPORTING CLUSTER                         |
|  M13: Notifications & Comms        | M14: Public OPAC (Public Access Catalog)       |
|  M17: Reports & Analytics Engine   | M18: Role-Specific Dashboards                  |
|  M24: Integrations & Background Automation                                          |
+-------------------------------------------------------------------------------------+
```

---

## 2. Detailed Module Responsibilities & Boundaries

### M01: Authentication & Account Security
- **Responsibility**: User login, refresh token issuance/rotation, password hashing (PBKDF2/Argon2), lockout tracking, multi-factor authentication (MFA), session invalidation.
- **Encapsulated Entities**: `UserCredential`, `RefreshToken`, `UserSession`, `LoginAudit`.
- **Public Contracts**: `IAuthenticationService`, `ValidateUserCredentialsQuery`.

### M02: User, Role & Permission Management
- **Responsibility**: System users, custom roles, permission catalogue, role assignment, branch-scope assignment.
- **Encapsulated Entities**: `User`, `Role`, `Permission`, `UserRoleAssignment`, `RolePermissionMapping`.
- **Public Contracts**: `IUserPermissionService`, `GetEffectivePermissionsQuery`.

### M03: Library & Branch Management
- **Responsibility**: Institutional library profile, branches, physical locations (floors, rooms, sections, shelves, racks), calendar, holidays.
- **Encapsulated Entities**: `Library`, `Branch`, `Location`, `OperatingHours`, `LibraryHoliday`.
- **Public Contracts**: `IBranchQueryService`, `ValidateBranchAccessQuery`.

### M04: Book Catalog Management
- **Responsibility**: Bibliographic titles/editions (title, ISBN, edition, year, language, summary), authors, publishers, categories, subjects.
- **Encapsulated Entities**: `Book`, `Author`, `Publisher`, `Category`, `BookAuthor`, `BookCategory`.
- **Public Contracts**: `IBookCatalogService`, `GetBookSummaryByIdQuery`.

### M05: Physical Copy & Accession Management
- **Responsibility**: Physical items (BookCopy), unique accession numbers, barcodes/QR codes, physical status (Available, Issued, Reserved, Lost, Damaged, Withdrawn), shelf location.
- **Encapsulated Entities**: `BookCopy`, `CopyStatusHistory`, `CopyConditionLog`.
- **Public Contracts**: `IBookCopyService`, `UpdateCopyStatusAsync`, `GetCopyAvailabilityQuery`.

### M06: Member Management
- **Responsibility**: Patron records (students, faculty, public members), unique Member ID, card barcode, contact info, member account standing.
- **Encapsulated Entities**: `Member`, `LibraryCard`, `MemberStatusHistory`.
- **Public Contracts**: `IMemberQueryService`, `GetMemberBorrowingStatusQuery`.

### M07: Membership & Policy Management
- **Responsibility**: Membership tiers, loan durations, max active loans, renewal limits, reservation eligibility, grace periods, fine rates per tier.
- **Encapsulated Entities**: `MembershipType`, `MemberSubscription`, `BorrowingPolicyRule`.
- **Public Contracts**: `IPolicyEvaluationService`, `EvaluateLoanEligibilityQuery`.

### M08: Circulation Management
- **Responsibility**: Issue books, return processing, renewals, active loan tracking, due date calculation, atomic status transitions.
- **Encapsulated Entities**: `Loan`, `LoanRenewal`, `ReturnReceipt`.
- **Public Contracts**: `IIssueService`, `IReturnService`, `GetActiveLoansByMemberQuery`.

### M09: Reservation & Queue Management
- **Responsibility**: Requesting unavailable titles, deterministic queue ordering, hold allocation when copy is returned, hold expiry timers.
- **Encapsulated Entities**: `Reservation`, `Hold`, `ReservationQueueEntry`.
- **Public Contracts**: `IReservationService`, `AllocateNextHoldForCopyCommand`.

### M10: Fines, Charges & Payments
- **Responsibility**: Overdue fine assessment, lost/damage charge creation, payments, receipt generation, financial adjustments with audit reason.
- **Encapsulated Entities**: `FineCharge`, `Payment`, `PaymentAllocation`, `FinancialAdjustment`.
- **Public Contracts**: `IFineCalculationService`, `RecordPaymentCommand`.

### M11: Inventory & Stock Management
- **Responsibility**: Physical stocktaking sessions, barcode scan verification, expected vs actual discrepancy analysis, stock reconciliation.
- **Encapsulated Entities**: `StocktakeSession`, `StocktakeItem`, `StockReconciliation`.
- **Public Contracts**: `IInventoryVerificationService`.

### M12: Acquisition & Procurement
- **Responsibility**: Purchase requisitions, approvals, vendor management, purchase orders, goods receipt into accessioning inventory.
- **Encapsulated Entities**: `Vendor`, `PurchaseOrder`, `POLineItem`, `GoodsReceipt`.
- **Public Contracts**: `IProcurementService`.

### M13: Notifications & Communication
- **Responsibility**: In-app alerts, email/SMS provider abstractions, overdue notices, hold availability notifications, template rendering.
- **Encapsulated Entities**: `NotificationMessage`, `NotificationTemplate`, `NotificationDeliveryLog`.
- **Public Contracts**: `INotificationDispatcher`.

### M14: Public OPAC (Online Public Access Catalog)
- **Responsibility**: Anonymous/public catalog search, faceted filtering, title availability, library branch information. Zero exposure of member data.
- **Encapsulated Entities**: None (Read-only projection over Catalog & Branch data).
- **Public Contracts**: `IOpacQueryService`.

### M15: Member Self-Service Portal
- **Responsibility**: Authenticated member view: active loans, renewals, reservation queue position, fine balance, personal borrowing history.
- **Encapsulated Entities**: None (Facade/Composite query over Member, Circulation, Reservations, Finance).
- **Public Contracts**: `IMemberPortalQueryService`.

### M16: Digital Library & Resources
- **Responsibility**: E-books, research documents, PDF attachments, digital resource metadata, secure viewing tokens, access logs.
- **Encapsulated Entities**: `DigitalResource`, `DigitalAccessLog`.
- **Public Contracts**: `IDigitalResourceService`.

### M17: Reports & Analytics Engine
- **Responsibility**: Daily circulation reports, stock variance, financial collection reconciliation, popular titles, export to CSV/Excel/PDF.
- **Encapsulated Entities**: `SavedReport`, `ReportExportJob`.
- **Public Contracts**: `IReportGenerationService`.

### M18: Role-Specific Dashboards
- **Responsibility**: Aggregated KPIs tailored for Super Admin (tenant metrics), Library Admin (institution metrics), Librarian (today's tasks), Member (due loans).
- **Encapsulated Entities**: None (Read-model projections).
- **Public Contracts**: `IDashboardQueryService`.

### M19: Audit & Activity Monitoring
- **Responsibility**: Immutable record of all business and security actions: actor, action, entity, before/after snapshot, correlation ID, timestamp.
- **Encapsulated Entities**: `AuditTrailEntry`.
- **Public Contracts**: `IAuditLogWriter`.

### M20: System Settings & Policies
- **Responsibility**: Institution-wide preferences, timezone, currency, date formatting, barcode prefix settings.
- **Encapsulated Entities**: `TenantSetting`, `PolicyConfiguration`.
- **Public Contracts**: `ISettingsService`.

### M21: Search, Filtering & Global Search
- **Responsibility**: Multi-field catalog & member search, indexing projections, deterministic sorting.
- **Encapsulated Entities**: Search index projections.
- **Public Contracts**: `ISearchService`.

### M22: Events & Reading Programs
- **Responsibility**: Library workshops, book club sessions, summer reading programs, registration, attendance tracking.
- **Encapsulated Entities**: `LibraryEvent`, `EventRegistration`, `EventAttendance`.
- **Public Contracts**: `IEventService`.

### M23: Advanced Library Operations
- **Responsibility**: Inter-library loans (ILL), reference room seat/space booking, periodical/serial management.
- **Encapsulated Entities**: `InterLibraryLoan`, `SeatBooking`, `PeriodicalIssue`.
- **Public Contracts**: `IAdvancedOperationsService`.

### M24: Integrations & Automation
- **Responsibility**: External barcode scanner adapter, RFID protocol hooks, external payment gateway webhooks, background automation triggers.
- **Encapsulated Entities**: `IntegrationConfig`, `WebhookLog`.
- **Public Contracts**: `IIntegrationGateway`.

### M25: Backup, Deployment & Maintenance
- **Responsibility**: Health check endpoints (liveness/readiness), maintenance mode flag, database backup triggers, migration status inspection.
- **Encapsulated Entities**: `SystemHealthSnapshot`.
- **Public Contracts**: `IMaintenanceService`.

---

## 3. Communication Rules & Invariants

1. **No Shared Database Tables**: Module A cannot join on or write to Module B's database tables.
2. **DTO & Interface Contracts**: All cross-module invocations use strongly typed DTOs passed through defined interfaces in `BuildingBlocks.Contracts` or module Application contracts.
3. **Domain Events for Side-Effects**:
   - When a book is returned in `Circulation (M08)`, it publishes `BookReturnedDomainEvent`.
   - `Reservations (M09)` listens to `BookReturnedDomainEvent` to allocate a pending hold.
   - `Finance (M10)` calculates overdue fines if return date > due date.
   - `Notifications (M13)` sends a hold notification to the waiting member.

