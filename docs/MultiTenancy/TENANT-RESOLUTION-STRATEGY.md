# Tenant Resolution Strategy

## 1. Overview & Strategy

Tenant resolution is the deterministic process of identifying which institutional tenant an incoming HTTP request or execution scope belongs to. Because the LMS platform serves diverse client archetypes—from mobile OPAC apps and single-page web clients to edge webhooks and external library integrations—a flexible, multi-tiered resolution strategy is implemented.

---

## 2. Resolution Chain & Priority

The resolution engine implements a **Composite Chain of Responsibility Pattern** through `CompositeTenantResolver`. The resolvers are evaluated in strict priority order:

```
Incoming Request
      │
      ▼
┌────────────────────────────────────────────────────────┐
│ 1. JwtClaimTenantResolver                              │
│    Is user authenticated?                              │
│    Does ClaimsPrincipal have 'tenant_id' claim?       │
└───────────────────────────┬────────────────────────────┘
                            │ No / Not Authenticated
                            ▼
┌────────────────────────────────────────────────────────┐
│ 2. HeaderTenantResolver                                │
│    Does request header have 'X-Tenant-Id' (GUID)?      │
│    Or 'X-Tenant-Code' (slug / code)?                   │
└───────────────────────────┬────────────────────────────┘
                            │ No
                            ▼
┌────────────────────────────────────────────────────────┐
│ 3. HostTenantResolver                                  │
│    Does request header have 'X-Tenant-Domain'?         │
│    Does Host header have a tenant subdomain?           │
│    (e.g., 'stanford.lms.domain.com' -> 'stanford')     │
└───────────────────────────┬────────────────────────────┘
                            │ No
                            ▼
               Tenant Unresolved / Anonymous
```

### Detailed Resolver Specifications

| Priority | Resolver Type | Extraction Mechanism | Target Use Case |
|---|---|---|---|
| **1** | `JwtClaimTenantResolver` | `User.FindFirst("tenant_id")` | Authenticated users in web portals, mobile apps, and administrative consoles. Prevents header spoofing once a token is issued. |
| **2** | `HeaderTenantResolver` | `X-Tenant-Id` (GUID) or `X-Tenant-Code` (string) | Pre-auth endpoints, B2B API integrations, developer tools, automated test harnesses, and Postman collections. |
| **3** | `HostTenantResolver` | Custom domain header (`X-Tenant-Domain`) or Host subdomain (e.g. `*.lms.domain.com`) | Public OPAC portals, tenant-branded login pages, and vanity domains (`library.oxford.ac.uk`). Ignores `localhost`, `www`, and `api`. |

---

## 3. Resolution Result Model

When a resolver identifies tenant data, it yields a `TenantResolutionResult`:

```csharp
public sealed record TenantResolutionResult(
    Guid TenantId, 
    string? TenantCode = null, 
    string? TenantName = null, 
    string? Source = null);
```

- If `TenantId` is resolved as a GUID, the `ITenantStore` validates the tenant's current lifecycle status.
- If `TenantCode` or `Domain` is resolved, the `ITenantStore` translates the identifier into a `TenantInfo` record containing the canonical `TenantId`.

---

## 4. Security Considerations & Spoofing Prevention

- **Token Superiority**: For authenticated requests, claims in the cryptographically signed JWT take absolute precedence over client-supplied headers. An attacker cannot access Tenant B by passing `X-Tenant-Id: Tenant-B` while holding a JWT issued for Tenant A.
- **Tamper Detection**: Any request presenting an unrecognized `TenantId` or invalid `TenantCode` is immediately rejected with HTTP 400 Bad Request ProblemDetails.
