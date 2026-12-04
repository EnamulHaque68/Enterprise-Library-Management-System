# ADR-012: Database Key Strategy

- **Status**: Accepted
- **Requirements Affected**: NFR-001, NFR-005.
- **Context**: Entity primary keys must support distributed multi-tenant creation, secure external API URLs without exposing sequential enumeration, and minimal database index fragmentation.
- **Problem**: Auto-increment integer IDs (`INT IDENTITY`) leak business volume, are vulnerable to enumeration attacks, and complicate distributed seeding. Standard random `Guid.NewGuid()` causes severe SQL Server B-tree index fragmentation.
- **Decision**: Adopt **Sequential GUIDs** (`NEWSEQUENTIALID()` in SQL Server / Uuid v7 in .NET) for all primary keys.
- **Alternatives Considered**: Auto-increment INT; Random GUID (v4).
- **Consequences**:
  - *Positive*: High index insertion performance; unguessable IDs; client-side ID pre-generation capability.
  - *Risks*: 16-byte storage overhead compared to 4-byte integers.
