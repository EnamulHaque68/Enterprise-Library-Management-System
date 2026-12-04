# System Architecture — Enterprise Multi-Tenant Library Management System (LMS)

## 1. Executive Summary & Architectural Vision

The Enterprise Multi-Tenant Library Management System (LMS) is a software-as-a-service (SaaS) platform built to serve diverse educational and institutional libraries (schools, colleges, universities, public libraries, research institutions, and multi-branch library systems).

The system architecture is designed around a **Modular Monolith** pattern following **Clean Architecture** and **CQRS (Command Query Responsibility Segregation)** principles. It guarantees strict multi-tenant isolation, enterprise-grade security, deterministic operational workflows, and high performance without the operational complexity and network latency of microservices.

---

## 2. High-Level Architectural Blueprint

```
+-----------------------------------------------------------------------------------+
|                                  CLIENT LAYER                                     |
|  Angular 21+ SPA (Responsive, Standalone Components, Reactive Forms, Lazy Routes)  |
|  +--------------------+---------------------+-------------------+-----------------+
|  | Super Admin Portal | Inst. Admin Portal  | Librarian Portal  | Member/OPAC     |
+--+--------------------+---------------------+-------------------+-----------------+--+
                                        | (HTTPS / REST API / SignalR)
                                        v
+-----------------------------------------------------------------------------------+
|                         HOST / ENTRY LAYER (LMS.Api)                              |
|  - Middleware Pipeline: Exception Handling, Tenant Resolution, AuthN/AuthZ, CORS |
|  - Swagger / OpenAPI Documentation                                                |
|  - SignalR Hubs                                                                   |
|  - Rate Limiting & Security Headers                                               |
+-----------------------------------------------------------------------------------+
                                        |
+-----------------------------------------------------------------------------------+
|                       CROSS-CUTTING / BUILDING BLOCKS                             |
|  - BuildingBlocks.Common: Result<T>, Error, IClock, PagedResult<T>               |
|  - BuildingBlocks.Domain: BaseEntity, BaseTenantEntity, AggregateRoot, IDomainEvt |
|  - BuildingBlocks.Application: CQRS (ICommand, IQuery), Pipeline Behaviors        |
|  - BuildingBlocks.Infrastructure: BaseDbContext, EF Interceptors, OutboxStore     |
|  - BuildingBlocks.MultiTenancy: ITenantContext, TenantResolutionMiddleware        |
|  - BuildingBlocks.Authorization: HasPermissionAttribute, BranchScopeRequirement  |
|  - BuildingBlocks.Messaging: DomainEventDispatcher, Outbox Processor              |
|  - BuildingBlocks.Observability: Serilog, HealthChecks, OpenTelemetry            |
|  - BuildingBlocks.Contracts: Cross-Module Shared Interfaces and DTOs              |
+-----------------------------------------------------------------------------------+
                                        |
+-----------------------------------------------------------------------------------+
|                       25 BUSINESS MODULES (MODULAR MONOLITH)                     |
|  +-------------------+--------------------+-------------------+------------------+
|  | M01: Identity     | M02: User & Roles  | M03: Branch Mgmt  | M04: Catalog     |
|  | M05: Inventory    | M06: Members       | M07: Policies     | M08: Circulation |
|  | M09: Reservations | M10: Finance       | M11: Stock Mgmt   | M12: Procurement |
|  | M13: Notification | M14: Public OPAC   | M15: Member Portal| M16: Digital Lib |
|  | M17: Reports      | M18: Dashboards    | M19: Audit Trail  | M20: Settings    |
|  | M21: Search Engine| M22: Events        | M23: Advanced Ops | M24: Integration |
|  | M25: Maintenance  |                    |                   |                  |
+--+-------------------+--------------------+-------------------+------------------+--+
                                        |
+-----------------------------------------------------------------------------------+
|                                DATA & CACHE LAYER                                 |
|  - Microsoft SQL Server: Single DB + Shared Schema + TenantId + Row-Level Filter |
|  - Entity Framework Core 9: Fluent Mappings, Value Converters, Global Filters     |
|  - Redis: Distributed Caching, Idempotency Store, Distributed Locks               |
|  - Transactional Outbox Pattern for Reliable Background Processing               |
+-----------------------------------------------------------------------------------+
                                        |
+-----------------------------------------------------------------------------------+
|                       BACKGROUND PROCESSING (LMS.Worker)                         |
|  - Scheduled Jobs: Overdue fine calculation, reservation hold expiry             |
|  - Membership status updates, Outbox event processing, email/SMS dispatch         |
+-----------------------------------------------------------------------------------+
```

---

## 3. Detailed BuildingBlocks Specifications

The `BuildingBlocks` layer contains reusable, zero-business-domain infrastructure and contracts shared across all 25 modules:

### 3.1 `BuildingBlocks.Common`
- **`Result<T>` and `Result`**: Functional railway-oriented result objects encapsulating success data or structured error descriptions without throwing expensive business exceptions.
- **`Error`**: Strongly typed error definition (`Code`, `Description`, `ErrorType` enum: `Validation`, `NotFound`, `Conflict`, `Forbidden`, `Critical`).
- **`IClock` / `SystemClock`**: Time abstraction returning UTC `DateTimeOffset` to guarantee deterministic unit testing.
- **`PagedList<T>` / `PagedResult<T>`**: Reusable pagination metadata contract (`Page`, `PageSize`, `TotalCount`, `TotalPages`, `HasNextPage`).
- **`Guard`**: Defensive precondition validation helpers.

### 3.2 `BuildingBlocks.Domain`
- **`Entity<TId>`**: Base entity with equality comparisons based on primary key `Id`.
- **`BaseEntity`**: Inherits `Entity<Guid>`, provides standard audit properties: `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`.
- **`BaseTenantEntity`**: Inherits `BaseEntity`, adds `Guid TenantId` for SaaS multi-tenancy partitioning.
- **`AggregateRoot<TId>`**: Inherits `Entity<TId>`, maintains internal collection of `IDomainEvent` (`AddDomainEvent`, `ClearDomainEvents`).
- **`IDomainEvent`**: Marker interface for domain events with `EventId`, `OccurredOnUtc`.
- **`IRepository<T>`**: Generic repository abstraction for aggregate roots.

### 3.3 `BuildingBlocks.Application`
- **CQRS Abstractions**:
  - `ICommand<TResponse>` / `ICommand`: Represents intent to change state.
  - `IQuery<TResponse>`: Represents intent to read data.
  - `ICommandHandler<TCommand, TResponse>`, `IQueryHandler<TQuery, TResponse>`.
- **Pipeline Behaviors**:
  1. `LoggingBehavior`: Structured logging of request name, correlation ID, execution duration.
  2. `ValidationBehavior`: Pre-execution validation via FluentValidation; short-circuits with `ValidationResult`.
  3. `PerformanceBehavior`: Triggers warning logs for queries exceeding 500ms threshold.
  4. `TransactionBehavior`: Wraps commands in an atomic database transaction.

### 3.4 `BuildingBlocks.Infrastructure`
- **`BaseDbContext`**: Implements EF Core `DbContext`, registers global query filters for `BaseTenantEntity` (`TenantId == CurrentTenantId && !IsDeleted`).
- **EF Core Interceptors**:
  - `AuditableEntityInterceptor`: Automatically stamps `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` on save.
  - `TenantEntityInterceptor`: Automatically sets `TenantId = CurrentTenantId` on added entities.
  - `OutboxInterceptor`: Automatically converts aggregate domain events into `OutboxMessage` rows in the same transaction.

### 3.5 `BuildingBlocks.MultiTenancy`
- **`ITenantContext`**: Scoped service providing `TenantId`, `Identifier`, `Name`, `Timezone`, `IsActive`.
- **`TenantResolutionMiddleware`**: Resolves tenant from:
  1. Subdomain (e.g., `oxford.lms.enterprise.com` -> `oxford`).
  2. Custom Domain header (`X-Tenant-Domain`).
  3. Validated JWT Token claim (`tenant_id`).
- **Tenant Validation**: Caches active tenant metadata in Redis; rejects suspended or deleted institutions immediately.

### 3.6 `BuildingBlocks.Authorization`
- **`HasPermissionAttribute`**: Decorator for endpoints specifying required permissions (e.g. `[HasPermission("Circulation.Issue")]`).
- **`PermissionAuthorizationHandler`**: Evaluates effective permissions derived from assigned roles.
- **`BranchScopeRequirement` & `BranchScopeHandler`**: Enforces that staff restricted to a specific branch cannot access or mutate records belonging to another branch.

### 3.7 `BuildingBlocks.Messaging`
- **Transactional Outbox**:
  - Table: `platform.OutboxMessages` (`Id`, `OccurredOnUtc`, `Type`, `PayloadJson`, `ProcessedOnUtc`, `Error`).
  - Worker: `LMS.Worker` polls unprocessed outbox messages every 5 seconds, dispatches to event handlers, and flags as processed.
- **In-Memory Event Bus**: Supports synchronous dispatch of notifications within the same process.

### 3.8 `BuildingBlocks.Observability`
- **Serilog**: Structured JSON logging with enriched properties (`TenantId`, `UserId`, `CorrelationId`, `MachineName`).
- **OpenTelemetry**: Distributed tracing across HTTP requests, EF Core SQL queries, and Redis commands.
- **Health Checks**: `/health/live` (liveness probe) and `/health/ready` (readiness probe checking SQL Server, Redis, Outbox worker).

### 3.9 `BuildingBlocks.Contracts`
- Public cross-module service interfaces and DTOs:
  - `IBookCatalogContract`: Exposes `GetBookAvailabilityAsync(Guid bookId)`.
  - `IMemberStandingContract`: Exposes `CheckMemberLoanEligibilityAsync(Guid memberId)`.
  - `IBranchContract`: Exposes `ValidateBranchActiveAsync(Guid branchId)`.

---

## 4. CQRS Pipeline Execution Sequence

```
[ Client Request ]
       |
       v
[ ExceptionHandlingMiddleware ]  <-- Catches unhandled exceptions, returns ProblemDetails
       |
       v
[ CorrelationIdMiddleware ]       <-- Injects or forwards X-Correlation-ID
       |
       v
[ TenantResolutionMiddleware ]    <-- Resolves ITenantContext from subdomain/header/JWT
       |
       v
[ Authentication & Authorization] <-- Validates JWT, permissions, and branch scope
       |
       v
[ MediatR / Pipeline Behaviors ]
  1. LoggingBehavior             <-- Logs request start with TenantId and CorrelationId
  2. ValidationBehavior          <-- Executes FluentValidation rules; returns Result.Failure if invalid
  3. PerformanceBehavior         <-- Measures execution time; warns if > 500ms
  4. TransactionBehavior         <-- Begins EF Core transaction for ICommand
       |
       v
[ Command / Query Handler ]      <-- Executes domain logic or read projection
       |
       v
[ SaveChangesAsync Interceptors] <-- Sets TenantId, updates Audit fields, saves OutboxMessages
       |
       v
[ Commit Transaction ]           <-- Commits atomic database changes
       |
       v
[ Formatted API Response ]       <-- Returns HTTP 200/201/400/409 with standardized JSON contract
```

---

## 5. Security & Isolation Architecture

1. **Defense-in-Depth Multi-Tenancy**:
   - `TenantResolutionMiddleware` resolves the tenant context before authentication/authorization.
   - JWT tokens include `tenant_id`, `user_id`, `branch_id`, and granted permissions.
   - EF Core Global Query Filters guarantee no cross-tenant read leak.
   - Domain repositories and handlers enforce `TenantId` consistency during all create, update, and delete actions.
2. **Branch Scoping**:
   - Institutional users assigned to specific branches can only execute branch-level mutations (e.g., book issuing, physical inventory count).
3. **Permission-Level RBAC**:
   - Granular permissions (e.g., `Circulation.Issue`, `Fines.Adjust`) evaluated at the API gateway layer using policy-based authorization.
