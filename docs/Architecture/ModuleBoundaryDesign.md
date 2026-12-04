# Module Boundary Design (All 25 Modules)

## 1. Complete 25-Module Boundary Specifications

This document defines the exact boundary, data ownership, public contracts, and event interfaces for all 25 modules.

---

### M01: Authentication & Account Security
- **Domain Responsibility**: User credentials, multi-tenant session verification, refresh tokens, lockout tracking.
- **Owned Tables**: `identity.UserCredentials`, `identity.RefreshTokens`, `identity.UserSessions`, `identity.LoginAudits`.
- **Public Contracts**: `IAuthenticationContract` (`ValidateCredentialsAsync`, `RevokeUserSessionsAsync`).
- **Published Events**: `UserLoggedInDomainEvent`, `PasswordResetRequestedDomainEvent`, `AccountLockedDomainEvent`.
- **Consumed Events**: None.

### M02: User, Role & Permission Management
- **Domain Responsibility**: Staff accounts, custom role authoring, granular permissions (`Module.Resource.Action`), branch assignment.
- **Owned Tables**: `identity.Users`, `identity.Roles`, `identity.Permissions`, `identity.UserRoles`, `identity.RolePermissions`, `identity.UserBranchAssignments`.
- **Public Contracts**: `IUserPermissionContract` (`GetEffectivePermissionsAsync`, `ValidateBranchClearanceAsync`).
- **Published Events**: `UserCreatedDomainEvent`, `RolePermissionsUpdatedDomainEvent`, `UserBranchScopeChangedDomainEvent`.
- **Consumed Events**: None.

### M03: Library & Branch Management
- **Domain Responsibility**: Institutional library profile, multi-branch network, physical shelving locations (Floor to Rack), holiday calendar.
- **Owned Tables**: `library.Libraries`, `library.Branches`, `library.Locations`, `library.LibraryHolidays`, `library.OperatingHours`.
- **Public Contracts**: `IBranchContract` (`GetBranchDetailsAsync`, `ValidateLocationExistsAsync`, `IsHolidayAsync`).
- **Published Events**: `BranchCreatedDomainEvent`, `HolidayScheduleUpdatedDomainEvent`.
- **Consumed Events**: None.

### M04: Book Catalog Management
- **Domain Responsibility**: Bibliographic titles and editions, authors, publishers, categories, subjects, languages.
- **Owned Tables**: `catalog.Books`, `catalog.Authors`, `catalog.Publishers`, `catalog.Categories`, `catalog.BookAuthors`, `catalog.BookCategories`.
- **Public Contracts**: `IBookCatalogContract` (`GetBookSummaryAsync`, `CheckIsbnExistsAsync`).
- **Published Events**: `BookCreatedDomainEvent`, `BookUpdatedDomainEvent`, `BookArchivedDomainEvent`.
- **Consumed Events**: None.

### M05: Physical Copy & Accession Management
- **Domain Responsibility**: Physical copies (`BookCopy`), unique accession numbers, barcodes, condition grading, lifecycle status.
- **Owned Tables**: `inventory.BookCopies`, `inventory.CopyStatusHistory`, `inventory.CopyConditionLogs`.
- **Public Contracts**: `IBookCopyContract` (`GetCopyByBarcodeAsync`, `UpdateCopyStatusAsync`, `AssertCopyAvailableAsync`).
- **Published Events**: `CopyStatusChangedDomainEvent`, `CopyAccessionedDomainEvent`, `CopyDamagedDomainEvent`.
- **Consumed Events**: `BookReturnedDomainEvent` (updates condition), `LoanIssuedDomainEvent` (sets Issued).

### M06: Member Management
- **Domain Responsibility**: Patron profiles, student/faculty metadata, library card generation, borrowing standing derivation.
- **Owned Tables**: `members.Members`, `members.LibraryCards`, `members.MemberStatusHistory`.
- **Public Contracts**: `IMemberContract` (`GetMemberStandingAsync`, `ValidateMemberActiveAsync`).
- **Published Events**: `MemberRegisteredDomainEvent`, `MemberSuspendedDomainEvent`, `CardIssuedDomainEvent`.
- **Consumed Events**: `LoanIssuedDomainEvent` (increments active loans), `BookReturnedDomainEvent` (decrements active loans).

### M07: Membership & Policy Management
- **Domain Responsibility**: Membership tiers, loan durations, loan count limits, renewal limits, grace periods, fine rates.
- **Owned Tables**: `membership.MembershipTypes`, `membership.BorrowingPolicies`, `membership.FinePolicies`.
- **Public Contracts**: `IPolicyContract` (`EvaluateLoanRulesAsync`, `EvaluateFineRulesAsync`).
- **Published Events**: `PolicyUpdatedDomainEvent`, `TierCreatedDomainEvent`.
- **Consumed Events**: None.

### M08: Circulation Management
- **Domain Responsibility**: Orchestrates desk circulation: book issue, book return, renewals, active loans, due date calculations.
- **Owned Tables**: `circulation.Loans`, `circulation.LoanRenewals`, `circulation.ReturnInspections`.
- **Public Contracts**: `ICirculationContract` (`GetActiveLoansByMemberAsync`, `GetLoanSummaryAsync`).
- **Published Events**: `LoanIssuedDomainEvent`, `BookReturnedDomainEvent`, `LoanRenewedDomainEvent`, `LoanMarkedOverdueDomainEvent`.
- **Consumed Events**: None.

### M09: Reservation & Queue Management
- **Domain Responsibility**: Waitlist reservations for unavailable titles, deterministic FIFO queue, hold allocation upon book return.
- **Owned Tables**: `reservations.Reservations`, `reservations.ReservationHolds`, `reservations.QueueEntries`.
- **Public Contracts**: `IReservationContract` (`CheckHasBlockingReservationAsync`, `GetMemberQueuePositionAsync`).
- **Published Events**: `ReservationPlacedDomainEvent`, `HoldAllocatedDomainEvent`, `HoldExpiredDomainEvent`.
- **Consumed Events**: `BookReturnedDomainEvent` (allocates returned copy to next reservation).

### M10: Fines, Charges & Payments
- **Domain Responsibility**: Overdue fine assessment, lost/damaged fees, payment collections, receipts, audited adjustments.
- **Owned Tables**: `finance.FineCharges`, `finance.Payments`, `finance.PaymentAllocations`, `finance.FineAdjustments`.
- **Public Contracts**: `IFinanceContract` (`GetOutstandingBalanceAsync`, `RecordChargeAsync`).
- **Published Events**: `FineAssessedDomainEvent`, `PaymentPostedDomainEvent`, `FineAdjustedDomainEvent`.
- **Consumed Events**: `BookReturnedDomainEvent` (generates overdue fine if late), `CopyDamagedDomainEvent` (generates damage fee).

### M11: Inventory & Stock Management
- **Domain Responsibility**: Physical shelf audits, barcode stocktaking sessions, missing copy detection, stock reconciliation.
- **Owned Tables**: `inventory.StocktakeSessions`, `inventory.StocktakeItems`, `inventory.StockAdjustments`.
- **Public Contracts**: `IStocktakeContract` (`GetInventorySummaryAsync`).
- **Published Events**: `StocktakeReconciledDomainEvent`.
- **Consumed Events**: None.

### M12: Acquisition & Procurement
- **Domain Responsibility**: Book vendors, purchase requests, approval workflow, purchase orders, receiving goods into accession inventory.
- **Owned Tables**: `procurement.Vendors`, `procurement.PurchaseRequests`, `procurement.PurchaseOrders`, `procurement.POLines`, `procurement.GoodsReceipts`.
- **Public Contracts**: `IProcurementContract` (`GetPendingOrdersAsync`).
- **Published Events**: `GoodsReceivedDomainEvent` (triggers copy creation in M05).
- **Consumed Events**: None.

### M13: Notifications & Communication
- **Domain Responsibility**: In-app alerts, email/SMS provider abstractions, notification templates, delivery logs.
- **Owned Tables**: `communication.Notifications`, `communication.NotificationTemplates`, `communication.DeliveryLogs`.
- **Public Contracts**: `INotificationContract` (`SendNotificationAsync`, `EnqueueNotificationAsync`).
- **Published Events**: `NotificationSentDomainEvent`, `NotificationFailedDomainEvent`.
- **Consumed Events**: `LoanIssuedDomainEvent`, `HoldAllocatedDomainEvent`, `LoanMarkedOverdueDomainEvent`.

### M14: Public OPAC
- **Domain Responsibility**: Anonymous public catalog search, availability projection, branch location display; zero member data exposure.
- **Owned Tables**: None (Read-only query model over `catalog.Books` and `inventory.BookCopies`).
- **Public Contracts**: `IOpacQueryContract` (`SearchPublicCatalogAsync`, `GetPublicBookDetailsAsync`).
- **Published Events**: None.
- **Consumed Events**: None.

### M15: Member Self-Service Portal
- **Domain Responsibility**: Authenticated patron home: active loans, renewals, reservation queue position, fine balance.
- **Owned Tables**: None (Composite read projections over `Loans`, `Reservations`, `FineCharges`, `Members`).
- **Public Contracts**: `IMemberPortalContract` (`GetMemberDashboardAsync`).
- **Published Events**: None.
- **Consumed Events**: None.

### M16: Digital Library & Resources
- **Domain Responsibility**: E-books, PDF research papers, thesis uploads, expiring signed URLs, access audit logging.
- **Owned Tables**: `digital.DigitalResources`, `digital.DigitalAccessLogs`.
- **Public Contracts**: `IDigitalLibraryContract` (`GenerateAccessUrlAsync`).
- **Published Events**: `DigitalResourceAccessedDomainEvent`.
- **Consumed Events**: None.

### M17: Reports & Analytics
- **Domain Responsibility**: Operational circulation reports, financial reconciliation reports, stock valuation, streaming exports (CSV/Excel/PDF).
- **Owned Tables**: `reporting.SavedReports`, `reporting.ExportJobs`.
- **Public Contracts**: `IReportContract` (`GenerateCirculationReportAsync`).
- **Published Events**: `ReportExportCompletedDomainEvent`.
- **Consumed Events**: None.

### M18: Role-Specific Dashboards
- **Domain Responsibility**: High-performance KPI projections for Super Admin, Institution Admin, Librarian, and Member.
- **Owned Tables**: None (Aggregated read models).
- **Public Contracts**: `IDashboardContract` (`GetRoleDashboardAsync`).
- **Published Events**: None.
- **Consumed Events**: None.

### M19: Audit & Activity Monitoring
- **Domain Responsibility**: Immutable audit logging for security and financial actions; before/after diff tracking.
- **Owned Tables**: `audit.AuditLogs`.
- **Public Contracts**: `IAuditContract` (`LogAuditEventAsync`).
- **Published Events**: None.
- **Consumed Events**: All critical business events across all modules.

### M20: System Settings & Policies
- **Domain Responsibility**: Institution preferences, currency, timezone, date formatting, effective-dated policy history.
- **Owned Tables**: `settings.TenantSettings`, `settings.PolicyVersions`.
- **Public Contracts**: `ISettingsContract` (`GetTenantSettingsAsync`).
- **Published Events**: `SettingsUpdatedDomainEvent`.
- **Consumed Events**: None.

### M21: Search, Filtering & Global Search
- **Domain Responsibility**: Global omnibox search across titles, members, barcodes; server-side faceted filters.
- **Owned Tables**: Search read index projections.
- **Public Contracts**: `ISearchContract` (`OmniSearchAsync`).
- **Published Events**: None.
- **Consumed Events**: None.

### M22: Events & Reading Programs
- **Domain Responsibility**: Library workshops, author reading sessions, book clubs, member registration, attendance logs.
- **Owned Tables**: `events.LibraryEvents`, `events.EventRegistrations`, `events.EventAttendances`.
- **Public Contracts**: `IEventContract` (`GetUpcomingEventsAsync`).
- **Published Events**: `MemberRegisteredForEventDomainEvent`.
- **Consumed Events**: None.

### M23: Advanced Library Operations
- **Domain Responsibility**: Inter-library loans (ILL), study seat/room booking, periodical/serial subscriptions.
- **Owned Tables**: `advanced.InterLibraryLoans`, `advanced.SeatBookings`, `advanced.PeriodicalIssues`.
- **Public Contracts**: `IAdvancedOpsContract` (`BookSeatAsync`, `RequestILLAsync`).
- **Published Events**: `SeatBookedDomainEvent`, `ILLDispatchedDomainEvent`.
- **Consumed Events**: None.

### M24: Integrations & Automation
- **Domain Responsibility**: Hardware scanner HID input capture, SignalR real-time hubs, Transactional Outbox processor (`LMS.Worker`).
- **Owned Tables**: `platform.OutboxMessages`, `platform.JobExecutionLogs`.
- **Public Contracts**: `IIntegrationContract` (`GetIntegrationStatusAsync`).
- **Published Events**: None.
- **Consumed Events**: Dispatches all domain events written to outbox.

### M25: Backup, Deployment & Maintenance
- **Domain Responsibility**: Health check probes (`/health/live`, `/health/ready`), maintenance mode toggle, database migration health.
- **Owned Tables**: `platform.HealthSnapshots`.
- **Public Contracts**: `IMaintenanceContract` (`CheckSystemReadinessAsync`).
- **Published Events**: `MaintenanceModeToggledDomainEvent`.
- **Consumed Events**: None.
