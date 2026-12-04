# Permission & Authorization Caching Strategy

## 1. Caching Model & Rationale

Evaluating user permissions on every HTTP request requires high throughput and minimal latency:

```
Database Query (Users + Roles + RolePermissions)  ~ 10-30 ms
JWT In-Token Claim Evaluation                       ~ 0.05 ms  (600x faster)
Distributed Redis Cache Evaluation                  ~ 1-2 ms   (15x faster)
```

---

## 2. Token-Level Permission Packing

In the current architecture, permissions are embedded directly into the signed JWT access token as `permission` claims:
1. **Zero Database Overhead on Reads**: Protected endpoints validate the digital signature and read `ClaimsPrincipal.FindAll("permission")` in-memory.
2. **Short Access Token Lifespan (15 minutes)**: Any permission modification takes effect on the client as soon as the access token is refreshed.
3. **Stateless Scalability**: Endpoints require no distributed session state or Redis cluster for basic permission validation.

---

## 3. Distributed Cache Roadmap (Redis)

For deployments requiring instant (sub-second) permission invalidation without waiting for token refresh:

1. **Cache Key Pattern**:
   ```
   tenant:{tenantId}:user:{userId}:permissions
   ```
2. **Invalidation Events**:
   - `RoleUpdatedEvent`: Evicts all cached user permissions belonging to users assigned that role.
   - `UserRoleAssignedEvent` / `UserRoleRevokedEvent`: Evicts cached permissions for that specific user.
3. **Fallback Strategy**: Cache miss falls back to reading through `LmsDbContext` with write-through cache population.
