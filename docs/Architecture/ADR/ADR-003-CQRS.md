# ADR-003: CQRS Strategy

- **Status**: Accepted
- **Requirements Affected**: NFR-001, NFR-002, BR-011, BR-012.
- **Context**: Write operations (book issue, return, payment) require rigorous validation, concurrency tokens, and transactions. Read operations (catalog search, member portal, active loans) require high performance without entity change tracking.
- **Problem**: A single unified domain model for both read and write use cases leads to bloated entities and sluggish read performance.
- **Decision**: Adopt **CQRS (Command Query Responsibility Segregation)** using MediatR in-memory dispatching. Commands modify state through aggregate roots; Queries project directly to DTOs via `AsNoTracking()`.
- **Alternatives Considered**: Standard CRUD Repositories; Separate Read/Write Databases (Event Sourcing).
- **Consequences**:
  - *Positive*: Clear separation of write validation from read projections; fast, unburdened queries; pipeline behaviors for cross-cutting logging and validation.
  - *Risks*: Slight duplication of data structures between commands and queries.
