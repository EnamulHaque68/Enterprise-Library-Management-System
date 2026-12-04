# ADR-022: Deployment Topology

- **Status**: Accepted
- **Requirements Affected**: NFR-003, NFR-004.
- **Context**: The SaaS platform must deploy reliably across cloud and on-premise environments with high availability, SSL termination, and subdomain routing.
- **Problem**: Hardcoding hosting assumptions to a single proprietary cloud vendor creates vendor lock-in.
- **Decision**: Adopt a **Containerized Docker / Kubernetes Topology** with Nginx ingress/reverse proxy, ASP.NET Core Web API containers, Angular SPA static asset containers, SQL Server, and Redis.
- **Alternatives Considered**: PaaS App Services only; Bare-metal virtual machines.
- **Consequences**:
  - *Positive*: Complete cloud-agnostic portability (Azure, AWS, GCP, or private clouds); identical local and production container environments.
  - *Risks*: Requires container orchestration knowledge.
