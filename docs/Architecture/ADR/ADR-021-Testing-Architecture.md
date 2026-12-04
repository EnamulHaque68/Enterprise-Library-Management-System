# ADR-021: Testing Architecture

- **Status**: Accepted
- **Requirements Affected**: NFR-011, All Acceptance Criteria.
- **Context**: The LMS encompasses 25 modules with strict concurrency, tenant isolation, and financial accuracy requirements.
- **Problem**: Relying solely on manual testing or basic unit tests fails to detect cross-tenant data leakage, concurrency race conditions, or architecture rule violations.
- **Decision**: Enforce a **5-Tier Automated Testing Pyramid**: Architecture Tests (`NetArchTest`), Unit Tests (`xUnit`), Real-Database Integration Tests (`Testcontainers`), Security Tests, and E2E Tests (`Playwright`).
- **Alternatives Considered**: Unit testing only; Manual QA only.
- **Consequences**:
  - *Positive*: Automated verification of zero cross-tenant leakage; verified concurrent issue prevention; guaranteed modular boundaries.
  - *Risks*: Integration tests require Docker for SQL Server testcontainers in CI.
