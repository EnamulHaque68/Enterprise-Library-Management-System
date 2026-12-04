# Development Workflow & Phased Lifecycle

## 1. Incremental Phased Delivery Workflow

This project strictly follows the 24-Phase Sequential Development Process (Phases 0 through 23). Under no circumstances are subsequent phases initiated until all critical requirements, tests, and documentation of the current phase are verified and approved.

```
[Phase 0: Workspace & Requirements] --> APPROVED
  |
  v
[Phase 1: Architecture & Technical Design]
  |
  v
[Phase 2: Database Design & ERD Validation]
  |
  v
[Phase 3: Solution Skeleton & Build Pipeline]
  |
  v
[Phase 4: Multi-Tenant Foundation]
  |
  v
[Phase 5: Auth & RBAC] -> [Phase 6: Branch Setup] -> [Phase 7: Catalog & Inventory]
  |
  v
[Circulation & Patron Lifecycle: Phases 8-11]
  |
  v
[Procurement, Notifications, Portals, Operations: Phases 12-21]
  |
  v
[Phase 22: Testing & Security Audit] -> [Phase 23: Deployment & Production Readiness]
```

---

## 2. Phase Execution Protocol (Per Phase)

For every phase (e.g. Phase 4, Phase 7, Phase 8):
1. **Scope Definition**: Revisit corresponding functional requirements from the SRS and Master Prompt.
2. **Domain Modeling**: Build or expand domain entities, value objects, and domain events.
3. **Application Logic**: Implement CQRS Commands, Queries, FluentValidation rules, and handlers.
4. **Data Access**: Configure EF Core entity configurations, indexes, and migrations.
5. **API Endpoints**: Implement RESTful controllers/endpoints with permission attributes.
6. **Frontend Integration**: Implement Angular components, services, reactive forms, and route guards.
7. **Automated Testing**: Write and execute Unit & Integration tests for all new domain rules and workflows.
8. **Compilation & Verification**: Verify clean build of both Backend and Frontend.
9. **Phase Completion Report**: Deliver the comprehensive 14-point Phase Completion Report for stakeholder review.

---

## 3. Definition of Done (DoD)

A phase or feature is marked **Done** only when:
- Domain invariants and business rules are fully implemented and covered by unit tests.
- EF Core mappings, unique constraints, and tenant query filters are verified.
- Server-side authorization and branch scoping are enforced.
- Input validation (FluentValidation) is active.
- Frontend screen provides all states (loading, empty, error, success, validation feedback).
- Code builds cleanly with zero compilation warnings/errors.
- Documentation in `/docs` is updated.
- Phase Completion Report is submitted.

