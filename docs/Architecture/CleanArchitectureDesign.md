# Clean Architecture Design Specification

## 1. Clean Architecture Principles & Layers

Each module inside the LMS Modular Monolith adheres strictly to the principles of Clean Architecture. Dependencies flow inwards toward the Domain:

```
[ Presentation (API / Endpoints) ]
               │
               ▼
   [ Application (CQRS / Use Cases) ]
               │
               ▼
      [ Domain (Core Invariants) ]
               ▲
               │
  [ Infrastructure (EF Core / Adapters) ]
```

---

## 2. Layer Responsibilities & Constraints

### 2.1 Domain Layer (`LMS.Modules.{ModuleName}.Domain`)
- **Responsibilities**:
  - Encapsulates business entities, value objects, domain events, domain exceptions, and business rules.
  - Controls state mutations through explicit domain methods (e.g., `copy.MarkAsIssued(loanId)`, `loan.AssessOverdueFine(fineAmount)`).
  - Maintains domain invariants (e.g., BR-002, BR-004, BR-023).
- **Prohibitions**:
  - No references to Entity Framework, ASP.NET Core, SQL Server, MediatR, or third-party libraries.
  - Zero public property setters that allow uncontrolled external state mutations.

### 2.2 Application Layer (`LMS.Modules.{ModuleName}.Application`)
- **Responsibilities**:
  - Implements CQRS use cases: Commands, Queries, Request Handlers.
  - Implements input validation rules via FluentValidation.
  - Defines output DTOs and projections.
  - Coordinates domain entity retrieval, state mutation, and persistence via repository/DbContext abstractions.
  - Publishes domain events to the outbox.
- **Prohibitions**:
  - No direct SQL queries or database driver dependencies.
  - No HTTP request/response dependencies (`HttpContext`, `HttpRequest`).

### 2.3 Infrastructure Layer (`LMS.Modules.{ModuleName}.Infrastructure`)
- **Responsibilities**:
  - Implements EF Core `IEntityTypeConfiguration<T>` for relational schema mapping.
  - Configures table names, schema assignments (e.g. `circulation`, `catalog`), column types, and composite indexes.
  - Implements external adapters (e.g., email notification sender, barcode printer adapter, file storage adapter).
- **Prohibitions**:
  - Cannot bypass domain validation rules or manipulate foreign module tables directly.

### 2.4 Presentation Layer (`LMS.Host.Api` / Module Endpoints)
- **Responsibilities**:
  - Defines RESTful endpoint routes mapping incoming HTTP requests to MediatR commands/queries.
  - Enforces `[HasPermission("...")]` and `[Authorize]` attributes.
  - Formats responses into standardized JSON envelopes or ProblemDetails.
- **Prohibitions**:
  - Zero business logic, validation rules, or database calls directly in endpoints.

---

## 3. Allowed and Forbidden Project References

| Project Layer | May Reference | Strictly Prohibited From Referencing |
| :--- | :--- | :--- |
| **Domain** | `BuildingBlocks.Common`, `BuildingBlocks.Domain` | Application, Infrastructure, Presentation, EF Core, ASP.NET Core |
| **Application** | Domain, `BuildingBlocks.Application`, `BuildingBlocks.Contracts` | Infrastructure, Presentation, EF Core SQL drivers |
| **Infrastructure** | Domain, Application, `BuildingBlocks.Infrastructure` | Presentation Layer |
| **Presentation (Host)** | Application, Infrastructure, `BuildingBlocks.*` | Cannot bypass Application to write directly to DB |

*Enforced in automated CI pipeline via `NetArchTest.Rules` architecture tests.*
