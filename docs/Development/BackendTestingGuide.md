# Backend Testing Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Testing Strategy

The LMS backend adheres to the **Test Pyramid** model:

```mermaid
flowchart TD
    E2E["End-to-End & API Integration Tests (WebApplicationFactory)"]
    Arch["Architecture Boundary Tests (Reflection / NetArchTest)"]
    Unit["Unit Tests (Domain Entities, Results, Guards, Behaviors)"]

    E2E --> Arch
    Arch --> Unit
```

---

## 2. Test Suites

### 2.1 LMS.UnitTests
- **Focus**: Pure logic verification in isolation without network, database, or external processes.
- **Coverage**:
  - Functional `Result<T>`, `Error`, and `ErrorType` behavior.
  - `Guard` clauses against null, empty strings, and negative values.
  - Domain `Entity` equality, ID generation, and audit timestamps.
  - `AggregateRoot` domain event staging and clearing.
  - `TenantContext` lifecycle (resolve, clear).
  - `CorrelationIdAccessor` ambient context tracking.

### 2.2 LMS.ArchitectureTests
- **Focus**: Automated structural enforcement of Clean Architecture rules.
- **Rules Asserted**:
  - `Domain` has zero references to `Application`, `Infrastructure`, or `Host`.
  - `Common` has zero references to any other `BuildingBlocks`.
  - `Contracts` has zero references to `Infrastructure` or `Host`.
  - `Application` has zero references to `Infrastructure` or `Host`.
  - All domain entities inherit from `IEntity` / `Entity<T>`.

### 2.3 LMS.IntegrationTests
- **Focus**: In-memory end-to-end HTTP pipeline testing using `WebApplicationFactory<Program>`.
- **Endpoints Verified**:
  - `GET /health/live` returns HTTP 200 OK ("Healthy").
  - `GET /health/ready` returns HTTP 200 OK ("Healthy").
  - `GET /api/v1/system/info` returns HTTP 200 with runtime diagnostics.
  - `GET /api/v1/system/status` returns HTTP 200 with operational metrics.
  - `GET /api/v1/system/error-test` returns HTTP 500 with RFC 7807 ProblemDetails and CorrelationId.
  - `POST /api/v1/system/validation-test` with valid command returns HTTP 200.
  - `POST /api/v1/system/validation-test` with invalid command returns HTTP 400 ProblemDetails with property errors.
  - `X-Correlation-Id` header round-trip preservation.

---

## 3. Running Tests

```powershell
# Run entire test suite
dotnet test LMS.sln --no-build -v normal

# Run specific test project
dotnet test tests/LMS.UnitTests/LMS.UnitTests.csproj
dotnet test tests/LMS.ArchitectureTests/LMS.ArchitectureTests.csproj
dotnet test tests/LMS.IntegrationTests/LMS.IntegrationTests.csproj
```
