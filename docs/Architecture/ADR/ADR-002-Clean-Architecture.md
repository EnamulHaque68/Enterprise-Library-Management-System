# ADR-002: Clean Architecture

- **Status**: Accepted
- **Requirements Affected**: NFR-011, BR-017.
- **Context**: Domain business logic (e.g. loan limits, fine calculations, condition rules) must remain independent of external UI frameworks and database persistence engines.
- **Problem**: Coupling business rules to Entity Framework Core or ASP.NET Core controllers makes automated testing difficult and leads to brittle, unmaintainable code.
- **Decision**: Implement **Clean Architecture** inside each module: Domain (Core Invariants), Application (Use Cases/CQRS), Infrastructure (EF Core/Adapters), and Presentation (Thin Endpoints).
- **Alternatives Considered**: Active Record Pattern; Transaction Script; Traditional 3-Tier.
- **Consequences**:
  - *Positive*: Independent testability of domain rules; easily swappable infrastructure adapters; pure domain logic free from framework dependencies.
  - *Risks*: Additional mapping boilerplate between domain entities and DTOs.
