# ADR-007: Tenant, Institution, Library and Branch Relationship

- **Status**: Accepted
- **Requirements Affected**: BR-018, BR-026, OD-01.
- **Context**: Institutions operate complex multi-campus and branch setups that must not be conflated into a single flat entity.
- **Problem**: Conflating Tenant and Branch causes confusion in circulation desks, physical copy shelving, and staff scoping.
- **Decision**: Establish a clean hierarchy: **Platform -> Tenant (Billing/Subscriber) -> Institution -> Library Organization -> Branch Network (Physical Facilities) -> Operational Data**.
- **Alternatives Considered**: Flat Tenant = Branch model.
- **Consequences**:
  - *Positive*: Seamlessly supports single-branch schools and multi-campus university library networks with central cataloging.
  - *Risks*: Slightly more complex foreign key hierarchy.
