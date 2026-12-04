# Caching Architecture & Redis Integration

## 1. Caching Philosophy & Justification

Redis is integrated as a distributed cache and coordination store strictly where justified:
- **Tenant Context Metadata**: Caching tenant status, tier, and timezone to avoid querying `platform.Tenants` on every HTTP request.
- **Rate-Limiting Counters**: Fast in-memory atomic increment operations.
- **Idempotency Store**: Deduplication of sensitive financial and circulation requests.
- **Frequently Accessed Reference Taxonomies**: Book categories, languages, and library holiday schedules.

---

## 2. Tenant-Aware Cache Key Strategy

Every cache key strictly prefixes the `TenantId` to prevent cross-tenant data collisions:
```
lms:{tenantId}:{resource}:{identifier}
```

### Examples:
- `lms:01934f8e:tenant_config:oxford` -> Active tenant metadata.
- `lms:01934f8e:categories:all` -> Category hierarchy tree.
- `lms:01934f8e:idempotency:c6238b14-0418` -> Idempotency payload.

---

## 3. Cache Invalidation & Failover Resilience

1. **Mutation Invalidation**: When an administrator updates categories or policies, the application handler evicts the matching Redis cache key.
2. **Cache Stampede Defense**: Uses Redis distributed locks (`RedLock` or probabilistic early expiration) on heavy queries.
3. **Graceful Degeneration**: If Redis is offline or unreachable, the application logs a warning and falls back to querying SQL Server directly. Redis downtime never brings down core desk circulation.
