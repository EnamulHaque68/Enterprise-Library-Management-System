# Tenant Context Design

## 1. Architectural Role

The `ITenantContext` interface and its implementation `TenantContext` provide the request-scoped ambient state describing the tenant identity for the active execution thread. It acts as the single source of truth for:

- EF Core Global Query Filters (`LmsDbContext.CurrentTenantId`)
- Save-Time validation routines (`LmsDbContext.SaveChangesAsync`)
- Audit logging and telemetry enrichment (`CorrelationIdMiddleware`, Serilog logging contexts)
- Cache key generators (`ITenantCacheKeyGenerator`)
- Domain event dispatching and outbox message authoring

---

## 2. Interface Contract

Located in `LMS.BuildingBlocks.Contracts.Tenancy.ITenantContext`:

```csharp
namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantContext
{
    Guid? TenantId { get; }
    Guid? InstitutionId { get; }
    string? TenantCode { get; }
    string? TenantName { get; }
    string? TenantStatus { get; }
    string? ResolutionSource { get; }
    bool IsResolved { get; }
    bool IsBypassEnabled { get; }

    void SetTenant(
        Guid tenantId, 
        string? tenantCode = null, 
        string? tenantName = null, 
        Guid? institutionId = null, 
        string? status = "Active", 
        string? resolutionSource = null);

    void EnableBypass();
    void DisableBypass();
    void Clear();
}
```

---

## 3. Immutability & Thread Safety

- **Scope Lifetime**: `TenantContext` is registered as a **Scoped** service (`services.AddScoped<TenantContext>()`). In ASP.NET Core, a new instance is created for each HTTP request and disposed of at request termination.
- **Internal Mutability, Public Immutability**: Only the framework middleware (`TenantResolutionMiddleware`) and execution scopes (`TenantScopeExecutor`) have authority to invoke `SetTenant()` or `EnableBypass()`.
- **Reset Capability**: In pooled or long-running worker scenarios, `Clear()` resets all properties to null/default, preventing state contamination across successive tasks.

---

## 4. Administrative Bypass Mode

Certain privileged platform operations require accessing data across multiple tenants:
- Platform Super Admin maintenance routines
- Automated multi-tenant billing calculations
- Nightly database indexing and vacuuming tasks
- System reference data seeding (`LmsDbContextSeeder`)

When `EnableBypass()` is invoked:
- `IsBypassEnabled` becomes `true`.
- Global Query Filters evaluate to `true` for all records regardless of `TenantId`.
- Save-time validations permit persisting and modifying records belonging to any valid tenant.
