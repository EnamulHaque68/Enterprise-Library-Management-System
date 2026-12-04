# HTTP Middleware Pipeline Specification
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Pipeline Execution Flow

The order of HTTP middleware execution in `LMS.Api` is critical to ensuring security, multi-tenancy, and observability:

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant Ex as ExceptionHandlingMiddleware
    participant Corr as CorrelationIdMiddleware
    participant Route as EndpointRouting
    participant Cors as UseCors
    participant Ten as TenantResolutionMiddleware
    participant Auth as AuthorizationMiddleware
    participant Health as HealthCheckEndpoints
    participant Ctrl as SystemController

    Client->>Ex: HTTP Request
    Ex->>Corr: Invoke
    Note over Corr: Extract or generate X-Correlation-Id
    Corr->>Route: Invoke (BeginScope with CorrelationId)
    Route->>Cors: Invoke
    Cors->>Ten: Invoke
    Note over Ten: Resolve X-Tenant-Id header into TenantContext
    Ten->>Auth: Invoke
    Auth->>Ctrl: Invoke Action / Health Check
    Ctrl-->>Client: HTTP 200 / 400 / 500 Response (with X-Correlation-Id)
```

---

## 2. Middleware Invariants

1. **ExceptionHandlingMiddleware is FIRST**: Ensures that any exception thrown by downstream middlewares (including routing, authentication, or controller execution) is trapped and formatted as RFC 7807 ProblemDetails.
2. **CorrelationIdMiddleware is SECOND**: Ensures all subsequent middlewares and handlers have access to the ambient correlation ID for logging and tracing.
3. **TenantResolutionMiddleware precedes Controllers**: Guarantees `ITenantContext` is populated before any business action or query handler executes.
