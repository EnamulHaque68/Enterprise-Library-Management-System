# ADR-017: Redis Adoption Criteria

- **Status**: Accepted
- **Requirements Affected**: NFR-001, NFR-003.
- **Context**: High-speed caching, distributed rate-limiting, and idempotency tracking are required for multi-tenant scalability.
- **Problem**: Over-relying on Redis adds infrastructure complexity; under-utilizing it forces repeated database queries for tenant configuration and token checks.
- **Decision**: Adopt **Redis 7+** strictly for: Tenant context caching, Idempotency keys, Rate-limiting buckets, and SignalR backplane. Fall back gracefully to SQL Server if Redis is unavailable.
- **Alternatives Considered**: In-memory `IMemoryCache` only; Memcached.
- **Consequences**:
  - *Positive*: Fast sub-millisecond tenant resolution; protection against double-submit idempotency collisions.
  - *Risks*: Additional operational infrastructure component.
