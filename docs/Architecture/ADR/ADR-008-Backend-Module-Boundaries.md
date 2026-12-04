# ADR-008: Backend Module Boundaries

- **Status**: Accepted
- **Requirements Affected**: NFR-011, All 25 Modules.
- **Context**: The modular monolith comprises 25 functional modules that must not degrade into a tangled monolithic codebase.
- **Problem**: Developers may directly instantiate or query classes belonging to other modules, breaking encapsulation.
- **Decision**: All cross-module synchronous communication is mediated strictly via interfaces in `BuildingBlocks.Contracts`. Direct cross-module project references are prohibited.
- **Alternatives Considered**: Shared monolithic services; Direct entity joins.
- **Consequences**:
  - *Positive*: True architectural decoupling; independent module maintainability; enforced by architecture tests.
  - *Risks*: Additional contract DTO definitions.
