# ADR-019: Logging and Audit Separation

- **Status**: Accepted
- **Requirements Affected**: NFR-012, BR-010, BR-015, FR-066.
- **Context**: Developers need technical diagnostics and error traces. Institution stakeholders and auditors need an immutable, legally defensible audit trail of business and financial actions.
- **Problem**: Conflating technical application logs with business audit trails makes audit queries sluggish and risks losing critical audit history during standard log rotations.
- **Decision**: Strictly separate **Technical Application Logs (Serilog)** from **Business Audit Logs (SQL Server `audit.AuditLogs`)**.
- **Alternatives Considered**: Single Seq / Elasticsearch store for everything; Database table for all trace logs.
- **Consequences**:
  - *Positive*: Immutable, relational business audit trail queryable via UI; cost-effective ephemeral technical logging with log rotation.
  - *Risks*: Requires developers to distinguish between diagnostic logging and business audit events.
