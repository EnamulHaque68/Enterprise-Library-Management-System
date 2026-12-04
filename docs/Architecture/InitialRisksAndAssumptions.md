# Initial Risks and Assumptions

## 1. Project Assumptions

1. **Infrastructure Assumption**: Production deployment will provide Microsoft SQL Server 2022+ and a Redis 7+ instance accessible via secure connection strings.
2. **Multi-Tenancy Model**: Shared Database with Shared Schema and `TenantId` discriminator column is accepted as the primary data isolation model across all institutions.
3. **Client Timezone Independence**: The server captures and stores all timestamps in UTC (`DateTimeOffset`). Institution policies (e.g., library opening hours, due dates, overdue grace periods) are evaluated using each institution's configured IANA/Windows Timezone.
4. **Barcode/QR Operation**: Barcode readers operate as standard keyboard-wedge HID devices. The web application will capture barcode input streams without requiring proprietary vendor drivers.
5. **Initial External Integrations**: Email (SMTP/SendGrid) and SMS gateways will be implemented behind provider-neutral interfaces. Sandbox mock providers will be used in development.
6. **Single vs Multi-Branch Operating Model**: The software must support both single-branch libraries and complex multi-branch university library networks seamlessly.

---

## 2. Risk Register

| Risk ID | Description | Probability | Impact | Severity | Mitigation Strategy | Responsible Area |
| :--- | :--- | :---: | :---: | :---: | :--- | :--- |
| **RSK-001** | Cross-tenant data leakage via direct queries or missing filters | Low | Critical | **High** | Enforce EF Core Global Query Filters on all `BaseTenantEntity` models. Use automated security integration tests to assert Tenant A cannot read Tenant B data. | Architecture / Security |
| **RSK-002** | Race conditions during concurrent book issues (duplicate active loans) | Medium | High | **High** | Implement SQL Server `ROWVERSION` concurrency tokens on `BookCopy` and `Loan` entities, combined with a filtered unique index: `WHERE Status IN ('Active', 'Overdue')`. | Database / Circulation |
| **RSK-003** | Financial discrepancy due to client-side manipulation of fine totals | Low | High | **Medium** | Server-authoritative fine calculation; balances are derived exclusively from posted charge and payment ledgers. | Finance / Application |
| **RSK-004** | Barcode scan latency in high-volume desk circulation | Medium | Medium | **Medium** | Rapid barcode lookup endpoint with indexed accession/barcode columns; keyboard-friendly autofocus UX. | Frontend / API |
| **RSK-005** | Public OPAC leaking private member information or borrowing history | Low | Critical | **High** | Complete separation of public OPAC endpoints (`/api/v1/opac`) from internal circulation/member data models. | Security / OPAC |
| **RSK-006** | Outbox message processing failure leading to stalled background events | Medium | Medium | **Medium** | Retry mechanism with exponential backoff, dead-letter logging, and transaction logs. | Worker / Messaging |
| **RSK-007** | Performance degradation in large catalog queries across tenants | Medium | High | **Medium** | Composite indexes beginning with `TenantId`; server-side pagination with enforced maximum page size. | Database / Performance |
| **RSK-008** | Unauthorized fine waiver or financial adjustment | Low | High | **Medium** | Require privileged permission (`Fines.Adjust`) and mandatory audit justification reason for all financial changes. | Security / Governance |
