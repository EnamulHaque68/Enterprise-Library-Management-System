# Backend Project Dependency Map
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 03 (Backend Solution Foundation)*

---

## 1. Project Reference Graph

```mermaid
graph TD
    classDef bb fill:#e1f5fe,stroke:#0288d1,stroke-width:2px;
    classDef host fill:#e8f5e9,stroke:#388e3c,stroke-width:2px;
    classDef test fill:#fff3e0,stroke:#f57c00,stroke-width:2px;

    Common[BuildingBlocks.Common]:::bb
    Domain[BuildingBlocks.Domain]:::bb
    Contracts[BuildingBlocks.Contracts]:::bb
    App[BuildingBlocks.Application]:::bb
    Tenant[BuildingBlocks.MultiTenancy]:::bb
    Auth[BuildingBlocks.Authorization]:::bb
    Msg[BuildingBlocks.Messaging]:::bb
    Obs[BuildingBlocks.Observability]:::bb
    Infra[BuildingBlocks.Infrastructure]:::bb

    Host[LMS.Api]:::host

    UT[LMS.UnitTests]:::test
    Arch[LMS.ArchitectureTests]:::test
    IT[LMS.IntegrationTests]:::test

    Domain --> Common
    Contracts --> Common
    App --> Common & Domain & Contracts
    Tenant --> Common & Contracts
    Auth --> Common & Contracts
    Msg --> Common & Domain
    Obs --> Common
    Infra --> Common & Domain & App & Tenant & Msg

    Host --> Common & Domain & Contracts & App & Tenant & Auth & Msg & Obs & Infra

    UT --> Common & Domain & Contracts & App & Tenant & Auth & Msg & Obs & Infra & Host
    Arch --> Common & Domain & Contracts & App & Tenant & Auth & Msg & Obs & Infra & Host
    IT --> Host
```

---

## 2. Dependency Rules Enforcement
- **Rule 1**: No BuildingBlock may depend on `Host/LMS.Api`.
- **Rule 2**: `BuildingBlocks.Domain` may never depend on `Infrastructure`, `Application`, or external frameworks.
- **Rule 3**: `BuildingBlocks.Common` may never depend on any other BuildingBlock.
- **Rule 4**: Any violation of these dependency rules immediately fails `LMS.ArchitectureTests`.
