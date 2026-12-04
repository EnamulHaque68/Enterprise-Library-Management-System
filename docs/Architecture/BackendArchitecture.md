# Backend Architecture Design (.NET 9 Web API)

## 1. Solution & Project Structure Recommendation

### 1.1 Structural Evaluation
Two structural patterns were evaluated for the Modular Monolith:
1. *Pattern A (Deep Project Splitting)*: 4 separate `.csproj` projects per module (e.g. `M08.Domain`, `M08.Application`, `M08.Infrastructure`, `M08.Api`) = 100+ projects in solution.
   - *Verdict*: Rejected due to severe compilation overhead, solution loading slowdowns, and excessive project file clutter.
2. *Pattern B (Layered Functional Modules with Feature Folders)*: Recommended.
   - Core technical cross-cutting concerns reside in 9 `BuildingBlocks.*` projects.
   - High-cohesion domain clusters reside in cleanly partitioned module projects (or organized module projects containing `Domain/`, `Application/`, `Infrastructure/`, and `Endpoints/` folders).
   - *Verdict*: **Adopted**. Delivers strict compiler boundary separation where needed, fast compilation, and high maintainability.

### 1.2 Solution Tree Layout
```
LMS.sln
├── src/
│   ├── Host/
│   │   └── LMS.Api/                       # ASP.NET Core Web API Host, Middleware & Endpoints
│   ├── BuildingBlocks/
│   │   ├── BuildingBlocks.Common/         # Result<T>, Error, IClock, PagedResult<T>, Guard
│   │   ├── BuildingBlocks.Domain/         # BaseEntity, BaseTenantEntity, AggregateRoot, IDomainEvent
│   │   ├── BuildingBlocks.Application/    # CQRS abstractions, MediatR Pipeline Behaviors
│   │   ├── BuildingBlocks.Infrastructure/ # BaseDbContext, EF Interceptors, OutboxStore
│   │   ├── BuildingBlocks.MultiTenancy/   # ITenantContext, TenantResolutionMiddleware
│   │   ├── BuildingBlocks.Authorization/  # HasPermissionAttribute, BranchScopeRequirement
│   │   ├── BuildingBlocks.Messaging/      # DomainEventDispatcher, Outbox Abstractions
│   │   ├── BuildingBlocks.Observability/  # Serilog, HealthChecks, OpenTelemetry
│   │   └── BuildingBlocks.Contracts/      # Cross-Module Public DTOs & Service Contracts
│   ├── Modules/
│   │   ├── LMS.Modules.Identity/          # M01, M02
│   │   ├── LMS.Modules.LibraryStructure/  # M03
│   │   ├── LMS.Modules.Catalog/           # M04, M05
│   │   ├── LMS.Modules.Members/           # M06, M07
│   │   ├── LMS.Modules.Circulation/       # M08, M09
│   │   ├── LMS.Modules.Finance/           # M10
│   │   ├── LMS.Modules.Inventory/         # M11
│   │   ├── LMS.Modules.Procurement/       # M12
│   │   ├── LMS.Modules.Communication/     # M13
│   │   ├── LMS.Modules.Digital/           # M16
│   │   ├── LMS.Modules.Reporting/         # M17, M18
│   │   ├── LMS.Modules.Audit/             # M19
│   │   ├── LMS.Modules.Settings/          # M20
│   │   ├── LMS.Modules.Search/            # M21
│   │   ├── LMS.Modules.Events/            # M22
│   │   ├── LMS.Modules.AdvancedOps/       # M23
│   │   └── LMS.Modules.Maintenance/       # M25
│   └── Workers/
│       └── LMS.Worker/                    # Background Worker polling Outbox & Scheduling
└── tests/
    ├── LMS.UnitTests/
    ├── LMS.IntegrationTests/
    ├── LMS.ArchitectureTests/
    └── LMS.SecurityTests/
```

---

## 2. Conventions & Design Standards

### 2.1 Namespaces & Naming Conventions
- Root namespace: `LMS.*`
- Modules: `LMS.Modules.{ModuleName}.{Layer}`
- Commands: `Verb+Noun+Command` (e.g. `IssueBookCommand`, `ReturnBookCommand`).
- Queries: `Get+Noun+Query` or `Search+Noun+Query` (e.g. `GetActiveLoansQuery`).
- Handlers: `{Command/Query}Handler` (e.g. `IssueBookCommandHandler`).
- FluentValidation: `{Command/Query}Validator` (e.g. `IssueBookCommandValidator`).
- DTOs: `{Resource}Dto` or `{Action}Response` (e.g. `BookCatalogDto`, `LoanReceiptDto`).

### 2.2 Dependency Injection Conventions
- Register services via module extension methods: `services.AddCirculationModule(configuration)`.
- Scoped lifetime for `ITenantContext`, `DbContext`, and MediatR handlers.
- Singleton lifetime for caches, clocks, and thread-safe crypto providers.
- Prohibit `IServiceProvider.GetService()` in business code (avoid Service Locator).

### 2.3 Centralized Error Handling & ProblemDetails
- ASP.NET Core `ExceptionHandlerMiddleware` intercepts all unhandled exceptions.
- Domain and validation failures return RFC 7807 ProblemDetails format:
```json
{
  "type": "https://errors.lms.enterprise/validation-error",
  "title": "Validation Failed",
  "status": 400,
  "errorCode": "CIRCULATION_VALIDATION_ERROR",
  "detail": "One or more validation errors occurred.",
  "correlationId": "01934f8e-7112-789a-bc01-923481230192",
  "errors": {
    "copyBarcode": ["Barcode must not be empty."],
    "memberId": ["Member does not exist or is suspended."]
  }
}
```

### 2.4 Pagination, Filtering & Sorting Standards
- Request DTO: `PagedQuery : IQuery<PagedResult<T>>` containing `Page` (default 1), `PageSize` (default 25, max 100), `SortBy`, `SortDirection` (`ASC`/`DESC`).
- Response Envelope: `PagedResult<T>` containing `Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`, `HasNextPage`, `HasPreviousPage`.
- Sorting is strictly deterministic; fallback secondary sort is always by `Id`.
