# ADR-001: Modular Monolith Selection

- **Status**: Accepted
- **Requirements Affected**: NFR-003, NFR-005, NFR-011, All 25 Modules.
- **Context**: The LMS platform covers 25 functional modules for schools, colleges, universities, and public libraries requiring strong consistency, low operational overhead, and strict multi-tenant isolation.
- **Problem**: Microservices introduce excessive operational complexity, network latency, distributed transaction failure risks (sagas), and multi-repository version drift. Conversely, an unstructured monolith becomes unmaintainable.
- **Decision**: Adopt a **Modular Monolith** architecture with Clean Architecture inside each module and zero direct database joins across modules.
- **Alternatives Considered**: Microservices Architecture; Traditional Layered N-Tier Monolith.
- **Consequences**:
  - *Positive*: ACID transactional consistency across circulation and copy state; single deployment unit; in-memory query speed; future microservice extraction capability.
  - *Risks*: Risk of boundary erosion if developers bypass contracts. Mitigated by `NetArchTest` automated architecture tests.
