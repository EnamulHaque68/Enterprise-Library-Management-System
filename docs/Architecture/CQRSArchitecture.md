# CQRS Architecture & Pipeline Specification

## 1. CQRS Design Principles

The LMS applies Command Query Responsibility Segregation (CQRS) to completely separate state-modifying operations (Commands) from read-only projections (Queries).

```
                      +-------------------+
                      |   Client Request  |
                      +---------+---------+
                                │
                 +──────────────┴──────────────+
                 ▼                             ▼
       [ COMMAND PIPELINE ]           [ QUERY PIPELINE ]
      (Write / State Change)         (Read / Projection)
                 │                             │
                 ▼                             ▼
       - FluentValidation             - Direct ProjectTo<DTO>
       - Domain Invariant Check       - AsNoTracking()
       - Optimistic Locking           - Tenant Query Filter
       - Transactional Save           - Cached in Redis (if ref)
       - Domain Event -> Outbox       - Paginated Result
                 │                             │
                 ▼                             ▼
       +───────────────────────────────────────+
       |   Microsoft SQL Server (Shared DB)    |
       +---------------------------------------+
```

---

## 2. Command Pipeline & MediatR Behaviors

Every command dispatched via `IMediator.Send(command)` passes sequentially through the following pipeline behaviors:

1. **`CorrelationIdBehavior<TRequest, TResponse>`**:
   Enriches the execution context with `X-Correlation-ID` for distributed tracing and structured log correlation.
2. **`LoggingBehavior<TRequest, TResponse>`**:
   Logs `Executing Command {CommandName} for Tenant {TenantId} by User {UserId}` with serialized safe payload.
3. **`ValidationBehavior<TRequest, TResponse>`**:
   Finds all registered `IValidator<TRequest>` (FluentValidation). If validation errors exist, short-circuits the pipeline and immediately returns `Result.Failure(ValidationError)`. Domain logic is never invoked with invalid data.
4. **`PerformanceBehavior<TRequest, TResponse>`**:
   Tracks execution time using `Stopwatch`. If execution exceeds 500ms, logs a performance warning log with execution metadata.
5. **`TransactionBehavior<TRequest, TResponse>`**:
   For commands (implementing `ICommand<T>`), opens an atomic EF Core `IDbContextTransaction`. If handler succeeds and domain invariants pass, commits the transaction. If an exception occurs, automatically rolls back all database modifications.

---

## 3. Result Pattern (`Result<T>`) vs Exceptions

In accordance with ADR-007, business validation and expected operational failures use the functional `Result<T>` pattern rather than throwing C# exceptions:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T Value { get; }
    public Error Error { get; }

    public static Result<T> Success(T value) => new(true, value, Error.None);
    public static Result<T> Failure(Error error) => new(false, default!, error);
}

public record Error(string Code, string Message, ErrorType Type);
public enum ErrorType { Failure, Validation, NotFound, Conflict, Forbidden }
```

### HTTP Status Code Mapping:
- `ErrorType.Validation` -> HTTP 400 Bad Request
- `ErrorType.NotFound` -> HTTP 404 Not Found
- `ErrorType.Conflict` -> HTTP 409 Conflict (Concurrency / Uniqueness collision)
- `ErrorType.Forbidden` -> HTTP 403 Forbidden (Branch scope / Role clearance failure)

---

## 4. Idempotency for Sensitive Financial & Circulation Commands

To prevent duplicate loan creation or double payment processing from accidental browser double-clicks or network retries:
1. Commands include an optional or mandatory `Idempotency-Key` header (UUID).
2. `IdempotencyBehavior` checks Redis for key `idempotency_{tenantId}_{idempotencyKey}`:
   - If present and completed: returns cached response payload immediately.
   - If present and in-flight: returns HTTP 409 Conflict ("Request in-flight").
   - If not present: stores key with 120-second TTL and proceeds with execution.
