# Coding Standards & Best Practices

## 1. General Principles
- **Clarity over cleverness**: Write clean, readable, self-documenting code.
- **Fail fast, fail safely**: Validate inputs at boundary layers using FluentValidation; guard against nulls and invalid states early.
- **No business logic in presentation**: Controllers and Minimal API endpoints must remain thin orchestrators dispatching to MediatR/CQRS handlers.
- **Encapsulate domain invariants**: Domain entities control their state mutations via domain methods (e.g., `copy.MarkAsIssued(loanId)`), not public setters.

---

## 2. C# & .NET Standards
- **Naming Conventions**:
  - `PascalCase` for classes, methods, properties, public constants.
  - `camelCase` with leading underscore for private fields (e.g. `_tenantContextAccessor`).
  - Suffix commands with `Command` (e.g., `IssueBookCommand`) and queries with `Query` (e.g., `GetOverdueLoansQuery`).
  - Suffix handlers with `Handler` (e.g., `IssueBookCommandHandler`).
- **Dependency Injection**:
  - Register services by interface (`Scoped` for request-bound services like `ITenantContext`, `DbContext`; `Singleton` for cache providers, clocks).
  - Prefer constructor injection. Avoid Service Locator patterns (`IServiceProvider.GetService()` in business code).
- **Asynchronous Code**:
  - Always use `async` / `await` for I/O-bound operations (database queries, network calls).
  - Pass `CancellationToken` through all handler and repository methods.
- **Null Safety**:
  - Enable C# nullable reference types (`<Nullable>enable</Nullable>`).
- **Money & Numbers**:
  - Always use `decimal` for currency, fines, and payments. Never use `float` or `double`.
- **Date & Time**:
  - Use `DateTimeOffset` or UTC `DateTime` for persisted data. Never use local machine time `DateTime.Now`.

---

## 3. TypeScript & Angular Standards
- **Standalone Components**: Use Angular standalone component architecture.
- **Signals & RxJS**: Use Angular Signals for component-local reactivity and state; use RxJS for asynchronous event streams and HTTP pipelines.
- **Reactive Forms**: Use strongly typed Reactive Forms (`FormGroup`, `FormControl`) for all user input forms.
- **No Direct HTTP in Components**: Components interact strictly with Injectable feature services (e.g., `CirculationService`), never `HttpClient` directly.
- **Routing & Lazy Loading**: Load all feature modules/components lazily via `loadComponent` or `loadChildren`.

