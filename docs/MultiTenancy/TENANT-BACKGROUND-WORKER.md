# Tenant Scopes in Background Workers & Async Processing

## 1. The Async Tenancy Challenge

Unlike standard HTTP requests where `TenantResolutionMiddleware` intercepts incoming headers or JWT claims to populate `ITenantContext`, asynchronous background tasks (such as scheduled overdue book scanners, outbox message dispatchers, report generators, and bulk patron emailers) operate outside any HTTP request lifecycle.

If a background worker executes without setting ambient tenant context, queries would either fail, return zero records, or inadvertently contaminate other tenant scopes.

---

## 2. ITenantScopeExecutor Architecture

To solve this, `ITenantScopeExecutor` and its implementation `TenantScopeExecutor` provide a scoped execution pattern:

```csharp
namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantScopeExecutor
{
    Task ExecuteInTenantScopeAsync(
        Guid tenantId, 
        Func<IServiceProvider, Task> action, 
        CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTenantScopeAsync<TResult>(
        Guid tenantId, 
        Func<IServiceProvider, Task<TResult>> action, 
        CancellationToken cancellationToken = default);

    Task ExecuteWithBypassAsync(
        Func<IServiceProvider, Task> action, 
        CancellationToken cancellationToken = default);

    Task<TResult> ExecuteWithBypassAsync<TResult>(
        Func<IServiceProvider, Task<TResult>> action, 
        CancellationToken cancellationToken = default);
}
```

---

## 3. Scope Isolation Workflow

When a background worker invokes `ExecuteInTenantScopeAsync(tenantId, action)`:

1. **Creates Fresh Service Scope**: Uses `IServiceScopeFactory.CreateScope()` to generate an isolated DI scope.
2. **Injects Scoped Context**: Resolves `TenantContext` within that scope and invokes `SetTenant(tenantId, ...)`.
3. **Executes Action**: Invokes the delegate with the scoped `IServiceProvider`. Any service resolved within the delegate (such as `LmsDbContext`, repositories, or domain services) automatically receives the properly configured `ITenantContext`.
4. **Scope Disposal**: Disposes of the DI scope upon completion, ensuring zero context leakage across subsequent jobs.

---

## 4. Transactional Outbox Tenant Context Propagation

For domain events and transactional outbox messages:
- The outbox table stores `TenantId` alongside the event payload:
  ```json
  {
    "eventId": "...",
    "tenantId": "90000000-0000-0000-0000-000000000001",
    "eventType": "BookCheckedOutEvent",
    "payload": { ... }
  }
  ```
- When the outbox processor reads pending messages, it wraps the event handler inside `ExecuteInTenantScopeAsync(message.TenantId, async sp => { ... })`.
