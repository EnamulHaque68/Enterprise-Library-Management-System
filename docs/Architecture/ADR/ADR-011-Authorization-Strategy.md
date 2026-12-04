# ADR-011: Authorization Strategy

- **Status**: Accepted
- **Requirements Affected**: NFR-008, BR-018, BR-019.
- **Context**: Library staff require fine-grained privileges (e.g. issuing books, adjusting fines, cataloging) coupled with physical branch scoping.
- **Problem**: Simple role checks (e.g. `[Authorize(Roles = "Librarian")]`) are too coarse and fail to enforce branch scoping or custom permission assignments.
- **Decision**: Adopt **Policy-Based Authorization** using fine-grained permissions (`Module.Resource.Action`) and a dedicated `BranchScopeAuthorizationHandler`.
- **Alternatives Considered**: Hardcoded role strings; Claims-only authorization without policies.
- **Consequences**:
  - *Positive*: Complete administrative control over custom roles; strict server-side branch scope enforcement.
  - *Risks*: Requires evaluation of permission arrays during authorization.
