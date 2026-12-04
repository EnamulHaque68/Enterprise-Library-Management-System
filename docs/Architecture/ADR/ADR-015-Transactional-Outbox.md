# ADR-015: Transactional Outbox Pattern

- **Status**: Accepted
- **Requirements Affected**: NFR-005, BR-011, BR-012.
- **Context**: State mutations (e.g. returning a book) must reliably trigger downstream actions (hold allocation, fine calculation, patron SMS) without risking dual-write inconsistencies.
- **Problem**: If the database commits but the external notification service fails or times out, messages are lost. If external calls happen inside the transaction, database locks are held too long.
- **Decision**: Implement the **Transactional Outbox Pattern** (`platform.OutboxMessages`) written within the same database transaction as domain changes and dispatched asynchronously by `LMS.Worker`.
- **Alternatives Considered**: Direct synchronous HTTP/SMTP calls; Two-Phase Commit (2PC).
- **Consequences**:
  - *Positive*: Guaranteed at-least-once delivery; fast transaction completion; zero lost events.
  - *Risks*: Requires consumers to be idempotent to handle potential retries.
