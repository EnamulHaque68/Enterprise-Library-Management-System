# Modular Monolith Development Standards

## 1. Module Development Guardrails

To preserve modular monolith cohesion and avoid circular dependencies:
1. **Module Autonomy**: Each module owns its internal domain entities, repository configurations, and CQRS handlers.
2. **Encapsulation Rules**: Internal classes (e.g., entity mappings, internal domain services) should be declared `internal` within the module assembly. Only public contracts and DTOs in `BuildingBlocks.Contracts` or module contract interfaces may be referenced externally.
3. **Zero Cross-Module Direct Joins**: A LINQ query in `Circulation` must never perform `.Include(loan => loan.Member)` across module boundaries. Instead, `Circulation` references `MemberId` (as a foreign identifier) and invokes `IMemberContract.GetMemberStandingAsync()` when cross-module data is needed.
4. **Side-Effect Inversion**: Cross-module side-effects are decoupled using domain events and the Transactional Outbox.
