# Modular Monolith Module Boundaries
## Enterprise Multi-Tenant Library Management System (LMS)

**Version:** 1.0 (Professional Refinement Baseline)  
**Architecture Style:** Clean Architecture Modular Monolith with Shared-Database, Shared-Schema Multi-Tenancy (`TenantId` isolation)

---

## 1. Layering & Solution Topology

The backend solution (`LMS.sln`) separates cross-cutting building blocks, domain contracts, infrastructure implementations, and the API host:

| Assembly | Layer | Responsibility | Allowed Dependencies |
| :--- | :--- | :--- | :--- |
| `BuildingBlocks.Common` | Core Kernel | `Result<T>`, `Error`, `PagedList<T>`, `IClock`, guard clauses | None |
| `BuildingBlocks.Domain` | Domain | Entities (`Entity<Guid>`, `BaseEntity`, `BaseTenantEntity`), domain exceptions, business invariants | `BuildingBlocks.Common` |
| `BuildingBlocks.Contracts` | Contracts / API Port | Service interfaces (`I*Service`), DTOs, Permission catalogue, `ITenantContext`, `ICurrentUser` | `BuildingBlocks.Common` |
| `BuildingBlocks.Application` | Application | CQRS abstractions (`ICommand`, `IQuery`), MediatR pipeline behaviors (`ValidationBehavior`) | `Common`, `Domain`, `Contracts` |
| `BuildingBlocks.Authorization` | Cross-Cutting Security | `[HasPermission]`, `PermissionPolicyProvider`, `PermissionAuthorizationHandler`, `BranchScopeRequirement` | `Common`, `Contracts` |
| `BuildingBlocks.MultiTenancy` | Cross-Cutting Tenancy | `TenantContext`, `TenantResolutionMiddleware`, resolvers, `ITenantStore`, `ITenantScopeExecutor`, `ITenantCacheKeyGenerator` | `Common`, `Contracts` |
| `BuildingBlocks.Messaging` | Cross-Cutting Async | `IDomainEventDispatcher`, `IOutboxStore`, transactional outbox entities | `Common`, `Domain` |
| `BuildingBlocks.Observability` | Cross-Cutting Ops | Correlation ID propagation, readiness/liveness health checks | `Common` |
| `BuildingBlocks.Infrastructure` | Infrastructure & Module Services | EF Core `LmsDbContext`, configurations, migrations, seeders, 25 module service implementations, file storage, SignalR/Email adapters, background workers | `Common`, `Domain`, `Contracts`, `Application`, `MultiTenancy`, `Messaging` |
| `LMS.Api` | Presentation / Host | Versioned REST controllers (`/api/v1/*`), SignalR hub (`/hubs/notifications`), auth/cors/headers/exception middleware, DI composition | All `BuildingBlocks.*` |

### Strict Dependency Rules (Verified by `LMS.ArchitectureTests`)
1. `BuildingBlocks.Domain` MUST NEVER reference `Application`, `Infrastructure`, or `LMS.Api`.
2. `BuildingBlocks.Contracts` MUST NEVER reference `Infrastructure` or `LMS.Api`.
3. `BuildingBlocks.Application` MUST NEVER reference `Infrastructure` or `LMS.Api`.
4. `BuildingBlocks.Common` MUST NOT reference any other `BuildingBlocks.*` assembly.
5. Controllers MUST NOT inject `LmsDbContext` directly; all persistence flows through explicit `BuildingBlocks.Contracts` interfaces or `ISender` commands/queries.

---

## 2. All 25 Functional Modules — Ownership, Contracts & Dependencies

Each functional module owns a dedicated SQL Server schema (or shared schema table set), explicit `Contracts` interface(s), and dedicated API controller(s).

| Module ID | Module Name | Owning Schema(s) | Public Contract Interfaces (`Contracts.*`) | Primary Dependencies | Owning Persona(s) |
| :---: | :--- | :--- | :--- | :--- | :--- |
| **M01** | Authentication & Account Security | `identity` | `IAuthService`, `ITokenService`, `IPasswordHasherService`, `ICurrentUser` | `MultiTenancy`, `Members` (self-reg card provisioning), `Communication` | Public / All Roles |
| **M02** | User, Role & Permission Management | `identity` | `IUserService`, `IRoleService`, `IUserInvitationService` | `Authorization`, `MultiTenancy`, `Audit` | SuperAdmin, InstitutionAdmin |
| **M03** | Library & Branch Hierarchy | `library` | `IInstitutionService`, `ILibraryService`, `IBranchService`, `IOrganizationHierarchyService` | `MultiTenancy`, `Audit` | InstitutionAdmin |
| **M04** | Book Catalog & Taxonomies | `catalog` | `IBookService`, `IAuthorService`, `IPublisherService`, `ICategoryService`, `IClassificationService`, `ISubjectService`, `ILanguageService` | `MultiTenancy`, `Audit` | Librarian, InstitutionAdmin |
| **M05** | Physical Inventory & Copies | `inventory` | `IBookCopyService`, `IAccessionService`, `IBarcodeService`, `IPhysicalLocationService` | `M04 (Books)`, `M03 (Branches/Locations)` | Librarian |
| **M06** | Member Management & Cards | `members` | `IMemberService`, `ILibraryCardService`, `IMemberIdGenerator` | `M07 (MembershipTypes)`, `M03 (Branch)` | Librarian, InstitutionAdmin |
| **M07** | Membership Types & Borrowing Policies | `membership` | `IMembershipTypeService`, `IMembershipLifecycleService` | `M06 (Members)`, `M20 (Policies)` | InstitutionAdmin |
| **M08** | Circulation & Loans | `circulation` | `ICirculationService` | `M05 (BookCopy)`, `M06/M07 (Member/Policy)`, `M09 (Reservations)`, `M10 (Fines)` | Librarian |
| **M09** | Reservations & Hold Queues | `reservations` | `IReservationService` | `M04 (Books)`, `M05 (BookCopy)`, `M06 (Members)`, `M13 (Notifications)` | Librarian, Member |
| **M10** | Fines, Charges & Payments | `finance` | `IFinanceService` | `M06 (Members)`, `M08 (Loans)`, `M19 (Audit)` | Librarian, Finance Staff |
| **M11** | Stocktake & Reconciliation | `inventory` | `IInventoryTransactionService`, `IStocktakeService` | `M05 (BookCopy)`, `M03 (Branch)` | Librarian, Inventory Clerk |
| **M12** | Acquisition & Procurement | `procurement` | `IProcurementService` | `M04 (Books)`, `M05 (Accession/BookCopy)`, `M03 (Branch)` | Acquisition Officer, Admin |
| **M13** | Centralized Notifications & Outbox | `communication` | `INotificationService`, `IEmailService`, `IRealtimeNotifier` | `Messaging (Outbox)`, `SignalR Hub` | System / Background Workers |
| **M14** | Public OPAC Discovery | `catalog`, `inventory` (read) | `IPublicOpacService` | `M03`, `M04`, `M05` (public projection only, zero PII) | Public Visitor |
| **M15** | Member Self-Service Portal | `members`, `circulation`, `reservations`, `finance` (scoped read/action) | `IMemberPortalService` | `M01 (ICurrentUser)`, `M06`, `M08`, `M09`, `M10`, `M13` | Member |
| **M16** | Digital Library & Access Logs | `digital` | `IDigitalLibraryService`, `IFileStorageService` | `M01`, `Storage`, `M06` | Librarian, Member |
| **M17** | Reports & Export | Read-only views across operational schemas | `IReportService` | `M04–M12`, `M23 (CSV Export)` | InstitutionAdmin, Reporting User |
| **M18** | Role-Specific Dashboards & Analytics | Aggregated projections | `IDashboardService`, `IAnalyticsService` | `M03–M16`, `M25` | SuperAdmin, InstitutionAdmin, Librarian |
| **M19** | Audit Trail & Activity Monitoring | `audit` | `IAuditService` | `M01 (ICurrentUser)`, `M02`, `M20` | SuperAdmin, InstitutionAdmin |
| **M20** | System Settings & Effective Policies | `settings`, `membership` | `ISettingsService`, `ILibraryPolicyService` | `MultiTenancy`, `M19 (Audit)` | InstitutionAdmin, SuperAdmin |
| **M21** | Global Enterprise Search | Read-only search projections | `IGlobalSearchService` | `M04`, `M05`, `M06 (Permission-gated)` | Staff / Librarian / Admin |
| **M22** | Library Events & Reading Programs | `events` | `ILibraryEventService`, `IReadingProgramService` | `M03 (Branch)`, `M06 (Members)`, `M13 (Notifications)` | Librarian, Member |
| **M23** | Bulk Import & Tabular Export | `integrations` | `IImportExportService` | `M04 (Books)`, `M05 (Copies)`, `M06 (Members)` | InstitutionAdmin, Librarian |
| **M24** | External Integrations & Webhooks | `integrations` | `IIntegrationService` | `M04 (OpenLibrary metadata)`, HTTP Clients | InstitutionAdmin, PlatformAdmin |
| **M25** | Platform Administration & Jobs | `platform` | `IPlatformAdminService` | `MultiTenancy (ITenantStore)`, `M03–M06`, `M19 (Audit)` | SuperAdmin |

---

## 3. Inter-Module Communication Rules

1. **No Cross-Module Direct Controller Calling:** Controllers call only their own contract service(s).
2. **Domain State Integrity:** State changes touching another domain (e.g., Circulation issuing a copy -> updating `BookCopy.Status` and `Member.TotalActiveLoans`, or Procurement receiving a PO -> creating `BookCopy` records) occur inside an explicit database transaction or domain helper, ensuring `BookCopy.Status`, active `Loan`, and `ReservationHold` never drift.
3. **Tenant-Scoped Background Processing:** Background workers (`ScheduledTasksWorker`, `OutboxProcessorWorker`) MUST establish tenant scope via `ITenantScopeExecutor` per active tenant rather than relying on HTTP middleware or implicit query filter bypasses.
4. **Cross-Tenant Reads Restricted Strictly to Platform Admin:** Only `PlatformAdminService` and `DashboardService.GetPlatformAdminDashboardAsync` may use `IgnoreQueryFilters()` and only after verifying `SuperAdmin` / `Permissions.Platform.*` authorization.
