# ADR-004: SQL Server and Entity Framework Core 9

- **Status**: Accepted
- **Requirements Affected**: NFR-004, NFR-005, BR-002, BR-015.
- **Context**: Enterprise libraries demand strict ACID transactional guarantees, row-level concurrency tokens, and enterprise relational constraints.
- **Problem**: NoSQL databases lack relational foreign key integrity, cross-entity transactional consistency, and filtered unique index support necessary for circulation invariants.
- **Decision**: Use **Microsoft SQL Server 2022+** with **Entity Framework Core 9** as the primary ORM.
- **Alternatives Considered**: PostgreSQL; MongoDB; MySQL.
- **Consequences**:
  - *Positive*: Enterprise ACID reliability; native EF Core Global Query Filters; filtered unique indexes; temporal table support; proven rowversion concurrency.
  - *Risks*: Licensing costs at scale (mitigated by Azure SQL / SQL Server Standard / containerized editions).
