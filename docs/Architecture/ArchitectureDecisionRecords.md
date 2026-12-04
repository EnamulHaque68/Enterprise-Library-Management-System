# Architecture Decision Records (ADRs)

## ADR-001: Modular Monolith vs. Microservices Architecture

- **Status**: Approved
- **Context**: The requirements specify a multi-tenant enterprise LMS covering 25 modules for schools, universities, public and specialist libraries. The system must support high data integrity, strict ACID transactions (e.g., issue/return atomic status changes), and low operational maintenance for SaaS deployment.
- **Decision**: Adopt a **Modular Monolith** architecture with Clean Architecture inside each module.
- **Consequences**:
  - *Positive*: Simplifies transactional consistency across circulation and copy status; eliminates distributed transaction complexity (two-phase commit / saga overhead); easy local debugging and single-step deployment; maintains clean module boundaries that can be extracted into microservices in the future if warranted.
  - *Mitigations*: Enforce strict boundary rules (no cross-module database foreign keys or direct table joins). All inter-module communication is mediated via public interfaces and domain events.

---

## ADR-002: Multi-Tenancy Isolation Strategy (Shared Database + Shared Schema + TenantId)

- **Status**: Approved
- **Context**: The platform will host hundreds of institutions (tenants) with varying catalog and transaction sizes. The cost-to-serve, migration simplicity, and operational manageability must remain optimal while guaranteeing strict zero-data-leakage isolation.
- **Decision**: Implement a **Shared Database with Shared Schema and TenantId discriminator** strategy.
- **Consequences**:
  - *Positive*: Cost-effective deployment; single database migration pipeline across all tenants; simplified platform-level reporting and health monitoring.
  - *Mitigations*: Enforce EF Core Global Query Filters on all tenant-owned entities; inject validated `ITenantContext` from server-side resolution middleware; apply composite indexes with `(TenantId, ...)` to ensure optimized query plans and prevent index pollution. Explicitly disallow client-supplied TenantId for authorization.

---

## ADR-003: Separation of Bibliographic Book vs. Physical BookCopy

- **Status**: Approved
- **Context**: Libraries frequently hold multiple physical copies of the same book title, potentially distributed across multiple branches, floors, and shelves, each with distinct condition, accession number, and borrowing status.
- **Decision**: Model `Book` (bibliographic record) and `BookCopy` (physical inventory unit) as strictly separated entities.
- **Consequences**:
  - *Positive*: Supports arbitrary copy counts per title; allows individual accession numbers, barcodes, physical location tracking, condition grading, and independent lifecycle states (Available, Issued, Held, Lost, Damaged, Withdrawn).
  - *Mitigations*: Catalog search queries project aggregated copy counts (total, available, issued) for seamless UI display.

---

## ADR-004: CQRS & MediatR / In-Memory Command Pipeline

- **Status**: Approved
- **Context**: Circulation workflows (issue, return, renew) have rigorous domain invariant validation, concurrency requirements, and audit requirements. Conversely, catalog discovery, member portals, and dashboards require high-performance, denormalized read queries.
- **Decision**: Use **CQRS** (Command Query Responsibility Segregation) with explicit Commands, Queries, and Pipeline Behaviors (Validation, Logging, Concurrency, Auditing).
- **Consequences**:
  - *Positive*: Decouples write validation from read projections; facilitates fast read models without compromising domain invariants.
  - *Mitigations*: Keep single database storage for both read and write sides; avoid redundant read-database synchronization complexity until measured scaling thresholds require read replicas.

---

## ADR-005: Optimistic Concurrency Control for Physical Copies & Loans

- **Status**: Approved
- **Context**: Two librarians scanning the same physical copy concurrently at different desks must never create duplicate active loans or assign conflicting holds.
- **Decision**: Apply **Optimistic Concurrency Control** via SQL Server `ROWVERSION` / EF Core concurrency tokens (`byte[] RowVersion`) on `BookCopy` and `Loan` entities.
- **Consequences**:
  - *Positive*: Prevents race conditions and double-issuing without holding heavy database table locks.
  - *Mitigations*: When a concurrency conflict occurs, the API returns a structured HTTP 409 Conflict with a clear message requesting the user refresh their screen.

---

## ADR-006: Server-Authoritative Policy Engine & Timezone Normalization

- **Status**: Approved
- **Context**: Libraries operate across different timezones and enforce differing loan periods, grace periods, and fine calculation policies.
- **Decision**:
  - All timestamps are captured and persisted in **UTC** (`DateTimeOffset` / UTC `DateTime`).
  - Business calendar policies (e.g., closing hours, holidays, due dates, overdue grace periods) are computed using the institution's configured **IANA / Windows TimeZone**.
  - Client timestamps or client-supplied fee calculations are never trusted.
- **Consequences**:
  - *Positive*: Unambiguous audit trails, reliable background worker processing, and fair policy execution tailored to the institution's local schedule.

---

## ADR-007: Result Pattern (`Result<T>`) vs Exceptions for Business Logic

- **Status**: Approved
- **Context**: Handling validation and business rule violations via thrown C# exceptions introduces significant runtime performance overhead, pollutes exception monitoring, and muddles expected business outcomes with unhandled crashes.
- **Decision**: Adopt the functional **Result Pattern (`Result<T>` and `Result`)** for all application command handlers and domain service methods.
- **Consequences**:
  - *Positive*: Explicit error returns; railway-oriented flow; fast execution without CLR stack unwinding; clear HTTP status code mapping (400 for validation, 404 for not found, 409 for conflict).
  - *Mitigations*: Exceptions are reserved strictly for unexpected infrastructure or runtime failures (database unreachable, null pointer bugs).

---

## ADR-008: Transactional Outbox Pattern for Asynchronous Events & Notifications

- **Status**: Approved
- **Context**: In multi-step workflows like book return, several downstream side-effects must occur (e.g. allocating reservation holds, generating overdue fines, sending member email/SMS notifications). Direct synchronous calls risk distributed transaction failures if an email provider or external service fails.
- **Decision**: Implement the **Transactional Outbox Pattern** with a dedicated background worker (`LMS.Worker`).
- **Consequences**:
  - *Positive*: Guaranteed at-least-once event delivery; decoupling of critical transactional writes from external notification latency; zero risk of lost events.
  - *Mitigations*: Handlers must be idempotent; worker uses exponential backoff and dead-letter status for repeatedly failing jobs.

---

## ADR-009: In-Memory MediatR Pipeline for Modular Monolith CQRS

- **Status**: Approved
- **Context**: In a modular monolith, commands and queries need a clean dispatch mechanism that enforces cross-cutting concerns (logging, validation, transactions) without tightly coupling controllers to business handlers.
- **Decision**: Use **MediatR** as the in-memory CQRS mediator.
- **Consequences**:
  - *Positive*: Standardized `IPipelineBehavior` for FluentValidation, structured logging, and database transactions; clear separation of requests and handlers.
  - *Mitigations*: Avoid cascading MediatR commands inside handlers (no command-calling-command chains); use domain events for side-effects instead.

---

## ADR-010: SignalR Hub Grouping by Tenant and Branch

- **Status**: Approved
- **Context**: Real-time notifications (hold ready, overdue alert, active desk circulation updates) must be pushed instantly to connected frontend clients without broadcasting to users in other institutions or unauthorized branches.
- **Decision**: Organize **SignalR Hubs** with security groups formatted as `tenant_{tenantId}` and `branch_{tenantId}_{branchId}`.
- **Consequences**:
  - *Positive*: Strict real-time multi-tenant isolation; immediate UI refresh upon barcode scans and circulation events.
  - *Mitigations*: Hub connections require valid JWT token authorization; client connection is bound only to permitted tenant and branch groups.

---

## ADR-011: FluentValidation Pipeline Integration

- **Status**: Approved
- **Context**: Incoming commands and queries require robust, declarative validation of inputs before reaching domain logic.
- **Decision**: Integrate **FluentValidation** via an automatic MediatR `ValidationBehavior<TRequest, TResponse>`.
- **Consequences**:
  - *Positive*: Centralized, declarative validation rules; consistent error format across all endpoints; short-circuits execution before database access.
  - *Mitigations*: Complex business state validation (e.g. checking whether a member is currently suspended) remains inside domain/application handlers, not in static validation rules.

---

## ADR-012: Branch-Scoped Data Access & Authorization Strategy

- **Status**: Approved
- **Context**: Large multi-branch institutions employ branch librarians who must only perform desk circulation, inventory audits, and local copy adjustments for their specific branch.
- **Decision**: Implement a **Branch Scope Authorization Handler** and apply branch scoping filters in command handlers and queries.
- **Consequences**:
  - *Positive*: Prevents staff at North Branch from mistakenly or maliciously issuing, returning, or adjusting stock assigned to South Branch.
  - *Mitigations*: Institution Administrators retain multi-branch clearance (`IsMainBranchAdmin` or wildcard branch permission).
