# Multi-Tenant Cache Isolation Strategy

## 1. Cache Bleeding Threat

In a shared distributed cache (e.g., Redis or MemoryCache), using non-namespaced keys such as `book:9780132350884` or `categories:all` leads to catastrophic data leakage: Tenant A accesses cached bibliographic, circulation, or member data belonging to Tenant B.

---

## 2. ITenantCacheKeyGenerator Contract

Located in `LMS.BuildingBlocks.Contracts.Tenancy.ITenantCacheKeyGenerator`:

```csharp
namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantCacheKeyGenerator
{
    string GenerateKey(string entityOrKey, params object[] components);
    string GenerateTenantKey(Guid tenantId, string key);
}
```

---

## 3. Key Namespacing Standards

The cache key generator formats all keys according to deterministic prefixes:

| Context State | Generated Key Pattern | Example |
|---|---|---|
| **Tenant Resolved** | `tenant:{tenantId}:{key}:{components}` | `tenant:90000000-0000-0000-0000-000000000001:categories:toplevel` |
| **Unresolved / Global** | `global:{key}:{components}` | `global:systemsettings:maintenance_window` |
| **Explicit Tenant Scope** | `tenant:{tenantId}:{key}` | `tenant:80000000-0000-0000-0000-000000000002:branch:main:hours` |

### Key Invariants
- Case normalization: Keys and components are automatically normalized to lowercase (`ToLowerInvariant()`).
- Separation: Keys from Tenant A and Tenant B for the exact same entity identifier produce distinct hashes in Redis, guaranteeing zero collision or cross-tenant exposure.
