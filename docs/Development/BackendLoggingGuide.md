# Backend Logging Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Overview and Objectives

The LMS platform implements structured, contextual logging to ensure complete observability across all SaaS operations, multi-tenant transactions, and distributed traces.

---

## 2. Structured Logging Principles

1. **Semantic Message Templates**: Never concatenate strings. Always use named parameters:
   ```csharp
   // Correct:
   _logger.LogInformation("Tenant {TenantId} executed command {CommandName} in {ElapsedMs} ms", tenantId, commandName, elapsedMs);

   // Prohibited:
   _logger.LogInformation($"Tenant {tenantId} executed command {commandName}");
   ```
2. **Correlation ID Scope**:
   Every incoming HTTP request is assigned a unique `X-Correlation-Id` via `CorrelationIdMiddleware`.
   All log statements within the request lifecycle automatically inherit this scope:
   ```csharp
   using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
   {
       await _next(context);
   }
   ```
3. **CQRS Pipeline Logging**:
   `LoggingPipelineBehavior<TRequest, TResponse>` automatically logs every Command and Query start, execution duration, and failure.

---

## 3. Log Levels

| Level | Usage in LMS |
| :--- | :--- |
| **Trace** | High-volume diagnostic information (SQL parameter binding in development). |
| **Debug** | Internal operational flow (tenant resolution checks, pipeline dispatch). |
| **Information** | Normal milestone events (application start, command completion, scheduled jobs). |
| **Warning** | Expected but anomalous events (validation failure, degraded health, unauthorized attempt). |
| **Error** | Request failures, unhandled exceptions, database timeouts. |
| **Critical** | Fatal application failure, persistent database unreachable, host termination. |
