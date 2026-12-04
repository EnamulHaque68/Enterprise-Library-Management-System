# High-Level System Architecture Design

## 1. Executive Architecture Summary

The Enterprise Multi-Tenant Library Management System (LMS) is designed as a **Modular Monolith** applying **Clean Architecture** and **CQRS (Command Query Responsibility Segregation)** principles, hosted on ASP.NET Core (.NET 9) with an Angular 21+ responsive frontend, backed by Microsoft SQL Server (Shared Database + Shared Schema + TenantId isolation), Redis caching, SignalR real-time communications, and a dedicated background worker implementing the Transactional Outbox pattern.

The platform provides an enterprise SaaS solution serving diverse institutional profiles (schools, colleges, universities, public libraries, research centers) while strictly guaranteeing:
- Zero cross-tenant data leakage.
- Strict physical copy (`BookCopy`) vs. bibliographic (`Book`) segregation.
- Single active loan concurrency invariants.
- Server-authoritative business rules and fine calculation reproducibility.
- Deterministic reservation queues.
- Auditable, immutable transaction ledgers.

---

## 2. High-Level Architectural Layers

```
+---------------------------------------------------------------------------------------------------+
|                                        1. PRESENTATION LAYER                                      |
|  - Angular 21+ Standalone SPA (Responsive, Reactive Forms, Route Guards, Permission Menus)         |
|  - Layouts: Platform Super Admin, Institution Admin, Librarian Desk, Member Portal, Public OPAC   |
|  - ASP.NET Core 9 Web API Controllers & Minimal Endpoints (Thin Dispatchers)                      |
|  - SignalR Hubs (Desk notifications, real-time hold alerts, circulation broadcasts)               |
+---------------------------------------------------------------------------------------------------+
                                                  │
                                                  ▼
+---------------------------------------------------------------------------------------------------+
|                                 2. HOST & MIDDLEWARE PIPELINE                                     |
|  - ExceptionHandlingMiddleware (RFC 7807 ProblemDetails mapping)                                  |
|  - CorrelationIdMiddleware (Distributed tracing & log enrichment)                                 |
|  - TenantResolutionMiddleware (Subdomain / Custom Header / JWT claim -> ITenantContext)           |
|  - Authentication & Authorization Middleware (JWT Bearer, RBAC, Branch Scope Clearance)           |
|  - RateLimiting & SecurityHeadersMiddleware                                                       |
+---------------------------------------------------------------------------------------------------+
                                                  │
                                                  ▼
+---------------------------------------------------------------------------------------------------+
|                            3. CROSS-CUTTING BUILDING BLOCKS & SHARED KERNEL                       |
|  - BuildingBlocks.Common (Result<T>, Error, IClock, PagedResult<T>, Guard)                        |
|  - BuildingBlocks.Domain (BaseEntity, BaseTenantEntity, AggregateRoot, IDomainEvent)               |
|  - BuildingBlocks.Application (CQRS ICommand/IQuery, MediatR Pipeline Behaviors)                  |
|  - BuildingBlocks.Infrastructure (BaseDbContext, EF Interceptors, OutboxStore)                    |
|  - BuildingBlocks.MultiTenancy (ITenantContext, ITenantResolver, TenantValidation)                |
|  - BuildingBlocks.Authorization (HasPermissionAttribute, BranchScopeRequirement)                 |
|  - BuildingBlocks.Messaging (Transactional Outbox, In-Memory Event Dispatcher)                    |
|  - BuildingBlocks.Observability (Serilog, OpenTelemetry, HealthChecks)                           |
|  - BuildingBlocks.Contracts (Strict cross-module public service contracts & DTOs)                |
+---------------------------------------------------------------------------------------------------+
                                                  │
                                                  ▼
+---------------------------------------------------------------------------------------------------+
|                               4. 25 MODULAR BUSINESS DOMAINS (MODULAR MONOLITH)                   |
|  +--------------------+---------------------+--------------------+--------------------+           |
|  | M01: Identity/Auth | M02: Users & Roles  | M03: Library/Branch| M04: Book Catalog  |           |
|  | M05: Copy/Accession| M06: Member Mgmt    | M07: Policy Engine | M08: Circulation   |           |
|  | M09: Reservations  | M10: Finance/Fines  | M11: Stocktake/Inv | M12: Procurement   |           |
|  | M13: Notifications | M14: Public OPAC    | M15: Member Portal | M16: Digital Lib   |           |
|  | M17: Reports/Export| M18: Dashboards     | M19: Audit Trail   | M20: Settings      |           |
|  | M21: Global Search | M22: Events/Reading | M23: Advanced Ops  | M24: Integrations  |           |
|  | M25: Maintenance   |                     |                    |                    |           |
|  +--------------------+---------------------+--------------------+--------------------+           |
+---------------------------------------------------------------------------------------------------+
                                                  │
                                                  ▼
+---------------------------------------------------------------------------------------------------+
|                                 5. DATA ACCESS & INFRASTRUCTURE LAYER                             |
|  - Microsoft SQL Server (Single DB, 16 Logical Schemas, Shared Schema, TenantId Partitioning)     |
|  - Entity Framework Core 9 (Fluent Mappings, Global Query Filters, Optimistic Concurrency Tokens)  |
|  - Redis 7+ (Distributed Cache, Idempotency Store, Distributed Locks, Rate-Limit Buckets)         |
|  - File Storage Abstraction (Local Disk for Dev / Azure Blob / S3 for Prod)                       |
+---------------------------------------------------------------------------------------------------+
                                                  │
                                                  ▼
+---------------------------------------------------------------------------------------------------+
|                             6. ASYNCHRONOUS WORKER HOST (LMS.Worker)                              |
|  - Dedicated BackgroundService polling platform.OutboxMessages every 5 seconds                   |
|  - Scheduled Jobs: Midnight Overdue Fine Assessment, 48-Hour Hold Expiration, Expiry Notices     |
|  - Multi-tenant timezone-aware job evaluation                                                     |
+---------------------------------------------------------------------------------------------------+
```

---

## 3. Communication Invariants Across Tiers

1. **Top-Down Dependency**: The Presentation layer depends on the Application layer; the Application layer orchestrates Domain entities and accesses Infrastructure via interfaces. The Domain layer has zero external dependencies.
2. **Horizontal Boundary Strictness**: Module A cannot directly query or update Module B's database tables. All cross-module communication is mediated via strongly typed contracts in `BuildingBlocks.Contracts` or asynchronous domain events dispatched via the Transactional Outbox.
3. **Thin API Endpoints**: Endpoints act strictly as translation adapters between HTTP protocol concerns and MediatR commands/queries. Zero business logic is permitted in controllers.
4. **Authoritative Server**: The client UI is purely a presentation projection. Every validation rule, authorization constraint, fee calculation, and due date is computed authoritatively on the server.
