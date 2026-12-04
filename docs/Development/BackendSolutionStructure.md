# Backend Solution Structure Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Executive Summary

This document describes the architectural layout, directory organization, and structural principles governing the ASP.NET Core backend solution for the Enterprise Multi-Tenant Library Management System (LMS).

The solution strictly adheres to **Clean Architecture** and **Modular Monolith** principles, organized around isolated **BuildingBlocks**, an API **Host**, and distinct **Test Suites**.

---

## 2. Solution Topology

```text
LibraryManagementSystems/
├── LMS.sln                                          # Master Visual Studio / .NET CLI Solution
├── Directory.Build.props                            # Centralized compiler flags & target framework (.NET 9)
├── src/
│   ├── BuildingBlocks/                              # Reusable cross-cutting infrastructure libraries
│   │   ├── BuildingBlocks.Common/                   # Functional Results, Error types, Guards, Pagination, Clock
│   │   ├── BuildingBlocks.Domain/                   # Base entities, Aggregate roots, Domain events, Exceptions
│   │   ├── BuildingBlocks.Contracts/                # Shared interfaces, TenantContext, CurrentUser, DTOs
│   │   ├── BuildingBlocks.Application/              # CQRS abstractions, Pipeline behaviors, Validation
│   │   ├── BuildingBlocks.MultiTenancy/             # Tenant context, Header resolvers, Multi-tenancy middleware
│   │   ├── BuildingBlocks.Authorization/            # Permission attributes, Handlers, Requirements
│   │   ├── BuildingBlocks.Messaging/                # Outbox pattern models, Stores, Domain event dispatchers
│   │   ├── BuildingBlocks.Observability/            # Correlation ID accessor & middleware, Health checks
│   │   └── BuildingBlocks.Infrastructure/           # SQL connection factories, Relational DB options
│   └── Host/
│       └── LMS.Api/                                 # ASP.NET Core Web API executable host application
│           ├── Commands/                            # System test commands & validators
│           ├── Controllers/                         # BaseApiController & SystemController
│           ├── Middleware/                          # ExceptionHandlingMiddleware (RFC 7807)
│           ├── Options/                             # Strongly typed configuration models
│           ├── Program.cs                           # Composition root, DI registration, HTTP pipeline
│           ├── appsettings.json                     # Environment configuration
│           └── appsettings.Development.json         # Local development configuration overrides
└── tests/
    ├── LMS.UnitTests/                               # Unit test suite (xUnit, FluentAssertions)
    ├── LMS.ArchitectureTests/                       # Architectural constraint & boundary verification
    └── LMS.IntegrationTests/                        # Full HTTP & WebApplicationFactory integration tests
```

---

## 3. Layer Separation and Boundaries

### 3.1 BuildingBlocks.Common
- Zero project dependencies across the solution.
- Houses fundamental primitives: `Result<T>`, `Error`, `ErrorType`, `Guard`, `SystemClock`, and `PagedList<T>`.

### 3.2 BuildingBlocks.Domain
- References only `BuildingBlocks.Common`.
- Pure business logic foundation: `Entity`, `BaseEntity`, `BaseTenantEntity`, `AggregateRoot`, `IDomainEvent`, and `DomainException`.
- Free of any UI, database, or network framework dependencies.

### 3.3 BuildingBlocks.Contracts
- Defines cross-boundary contracts, including `ITenantContext`, `ICurrentUser`, `SystemInfoDto`, and `SystemStatusDto`.
- References only `BuildingBlocks.Common`.

### 3.4 BuildingBlocks.Application
- Implements CQRS command/query abstractions (`ICommand`, `IQuery`, `ICommandHandler`, `IQueryHandler`).
- Integrates `MediatR` and `FluentValidation` with automatic pipeline behaviors for logging and validation.
- References `Common`, `Domain`, and `Contracts`.

### 3.5 BuildingBlocks.MultiTenancy
- Provides multi-tenant resolution (`HeaderTenantResolver`), ambient tenant context (`TenantContext`), and pipeline middleware (`TenantResolutionMiddleware`).

### 3.6 BuildingBlocks.Authorization
- Provides permission-based security primitives: `[HasPermission]`, `PermissionRequirement`, and `PermissionAuthorizationHandler`.

### 3.7 BuildingBlocks.Messaging
- Implements the Transactional Outbox pattern foundation (`OutboxMessage`, `IOutboxStore`, `InMemoryOutboxStore`) and domain event dispatching.

### 3.8 BuildingBlocks.Observability
- Provides distributed request tracing via `CorrelationIdMiddleware` and `ICorrelationIdAccessor`.
- Implements container liveness and readiness health checks (`LivenessHealthCheck`, `ReadinessHealthCheck`).

### 3.9 BuildingBlocks.Infrastructure
- Encapsulates database connectivity (`IDatabaseConnectionFactory`, `SqlConnectionFactory`) and database options.

### 3.10 Host (LMS.Api)
- Acts as the runtime composition root.
- Wires all BuildingBlocks, registers controllers, configures CORS, ProblemDetails, and configures the HTTP middleware pipeline.
