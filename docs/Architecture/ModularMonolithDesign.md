# Modular Monolith Architecture Design

## 1. Modular Monolith Architecture Rationale

The Modular Monolith pattern combines the operational simplicity, transactional consistency, and ease of deployment of a single deployable unit with the strict domain boundaries, low coupling, and high cohesion of microservices.

### Why Modular Monolith Over Microservices:
1. **Transactional Integrity**: Critical library operations (e.g. Book Return: updating physical copy status, closing active loan, assessing overdue fines, and allocating a reservation hold) require strict ACID atomicity. In microservices, this would require complex distributed sagas or two-phase commit protocols that add immense operational fragility.
2. **Zero Network Latency Between Modules**: Inter-module queries (e.g. checking member borrowing eligibility during book issue) occur in-memory within the same process.
3. **Single CI/CD Pipeline & Zero Distributed Drift**: Eliminates version skew across microservice repositories.
4. **Future-Proof Extraction**: If a specific module (e.g., Public OPAC or Digital Library streaming) requires independent scaling in the future, its strict boundary isolation allows straightforward extraction into a microservice.

---

## 2. Shared Kernel & BuildingBlocks Governance

To prevent the monolithic "Big Ball of Mud" anti-pattern:
- The **Shared Kernel (`BuildingBlocks.*`)** contains strictly domain-agnostic technical building blocks:
  - `BuildingBlocks.Common`: Result types, guards, time abstractions.
  - `BuildingBlocks.Domain`: Base classes (`Entity<TId>`, `BaseTenantEntity`, `AggregateRoot`).
  - `BuildingBlocks.Application`: CQRS interfaces, MediatR pipeline behaviors.
  - `BuildingBlocks.Infrastructure`: EF Core interceptors, base DbContext.
  - `BuildingBlocks.MultiTenancy`: `ITenantContext`, resolution middleware.
  - `BuildingBlocks.Contracts`: Cross-module DTOs.
- **Rule**: Business logic is NEVER placed inside the Shared Kernel. Every business rule belongs exclusively to one of the 25 domain modules.

---

## 3. Cross-Module Communication Mechanisms

Modules communicate across boundaries using two sanctioned mechanisms:

```
+-------------------------------------------------------------------------------------+
|                               CROSS-MODULE COMMUNICATION                            |
+-----------------------------------------+-------------------------------------------+
| 1. Synchronous Queries via Contracts    | 2. Asynchronous Side-Effects via Outbox   |
| - Used when Module A needs read-only    | - Used when Module A state change triggers|
|   state from Module B to proceed.       |   downstream actions in other modules.    |
| - Example: Circulation queries Member   | - Example: Book return triggers hold      |
|   standing before issuing a book.       |   allocation in Reservations (M09).       |
| - Implementation: In-memory service     | - Implementation: Domain Event written to |
|   interface in BuildingBlocks.Contracts |   Outbox, polled by LMS.Worker.           |
+-----------------------------------------+-------------------------------------------+
```

### Prohibited Cross-Module Practices:
- ❌ Direct SQL joins between tables of different schemas (e.g., `SELECT * FROM circulation.Loans l JOIN members.Members m`).
- ❌ Modifying another module's entity or calling another module's internal repository.
- ❌ Direct foreign keys between modules that create cascade-delete hazards across boundaries.
