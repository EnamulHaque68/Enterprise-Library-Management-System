# SYSTEM TEST PLAN
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 25 — Complete System Testing, Security & Performance Optimization

---

## 1. Document Overview & Test Strategy
This System Test Plan establishes the comprehensive quality assurance, verification strategy, performance benchmarks, and security audit procedures for the Enterprise Multi-Tenant Library Management System before production readiness sign-off.

### 1.1 Scope of Testing
The system test scope encompasses all 25 core functional modules (M01 to M25) spanning 24 foundational and business phases:
- Multi-tenancy isolation and database query filter enforcement.
- Role-based and permission-based access control (RBAC).
- Complete catalog, inventory, circulation, reservations, and finance lifecycles.
- Acquisition/procurement, notifications, digital resources, events, reading programs, global search, and import/export.
- System administration, 4-tier cascading settings, immutable audit trail, and platform SuperAdmin telemetry.
- RESTful Web API contracts and Angular 22+ frontend standalone component interfaces.

### 1.2 Testing Levels & Methodologies
1. **Unit Testing**:
   - Backend: Domain logic, service methods, validation guards, and error result patterns tested with xUnit, FluentAssertions, and Moq.
   - Frontend: Component creation, reactive signals, user actions, and error states tested with Vitest and Jasmine mocks.
2. **Architecture Testing**:
   - Clean Architecture dependency rules, domain decoupling, and interface boundary adherence verified via NetArchTest.Rules.
3. **Integration & End-to-End Workflow Testing**:
   - Multi-step business journeys across multi-tenant contexts, including Tenant Onboarding, Catalog Setup, Circulation, Reservations/Fines, Digital Library, Events, Reports/Export, and Settings Administration.
4. **Security & Penetration Audit**:
   - Multi-tenant tenant ID cross-contamination tests, OWASP Top 10 defenses (SQL injection, XSS, CSV formula injection, PBKDF2 password hashing, sensitive field masking).
5. **Database Concurrency & Integrity Testing**:
   - Anti-double-checkout concurrency invariants, deterministic reservation queue ordering, and unique constraint verification.
6. **Performance & Query Optimization Benchmarking**:
   - Linq projection efficiency, pagination memory footprint, and high-volume query latency (<300ms thresholds).

---

## 2. Test Environment & Infrastructure Configuration

| Component | Target Specification | Test Environment Setup |
| :--- | :--- | :--- |
| **Backend Runtime** | .NET 9.0 (C# 13) | ASP.NET Core Web API, EF Core 9.0, In-Memory DbContext / SQL Server 2022 |
| **Frontend Framework** | Angular 22+ (Standalone) | Node 20+, Vitest 5.1.2, Angular CLI Build Engine |
| **Database Engine** | Microsoft SQL Server 2022 | In-Memory EF Core Test DBs per test fixture with isolated Guids |
| **Security Layer** | JWT Bearer, PBKDF2 Hashing | `MockCurrentUser`, ClaimsPrincipal verification, Permission authorization guards |
| **Reporting & Export** | ClosedXML / CsvHelper | RFC 4180 CSV Engine with OWASP DDE sanitization prefixing |

---

## 3. End-to-End User Journeys (Workflows A – H)

| Workflow ID | Business Journey Title | Primary Modules Involved | Validation Objective |
| :--- | :--- | :--- | :--- |
| **WF-A** | Tenant Provisioning & Institution Setup | M01, M02, M03, M25 | Verify tenant creation, initial institution and branch hierarchy establishment, and admin role provisioning. |
| **WF-B** | Catalog Authoring & Physical Inventory Ingestion | M04, M05, M06, M11 | Verify book metadata registration, classification, and physical copy accessioning with barcode generation. |
| **WF-C** | Circulation Lending & Return Lifecycle | M07, M08, M09, M20 | Verify patron membership eligibility, copy checkout, due date calculation, loan return, and copy status restoration. |
| **WF-D** | Reservation Queue & Fines Settlement | M09, M10, M12 | Verify waitlist placement, copy allocation on return, overdue fine assessment, and payment receipt generation. |
| **WF-E** | Digital Resource Ingestion & Access Control | M15, M20 | Verify secure digital resource metadata upload, tenant isolation, and access policy evaluation. |
| **WF-F** | Events & Reading Programs Lifecycle | M16, M17 | Verify library event publishing, patron registration, capacity enforcement, reading program challenge tracking. |
| **WF-G** | Bulk Import/Export & Analytical Reporting | M18, M22, M23 | Verify report generation across circulation/inventory, OWASP-safe CSV export, and batch import validation. |
| **WF-H** | Settings Precedence & Immutable Audit Trails | M19, M20, M24 | Verify 4-tier configuration cascading, value overrides, batch updates, and immutable audit log diff recording. |

---

## 4. Multi-Tenant Security & Isolation Audit Plan
Every business entity across all 25 modules implements `BaseTenantEntity` and is secured by automatic EF Core Global Query Filters (`e => e.TenantId == CurrentTenantId`).
The audit verifies:
1. **Query Filter Verification**: Ensure Tenant B queries cannot discover Tenant A records across Books, Copies, Members, Loans, Fines, Digital Resources, Events, Settings, and Audit Logs.
2. **Direct Entity Fetch Penetration**: Attempting to fetch a Tenant A entity using its known GUID while authenticated as Tenant B must return `null` or 404 Not Found.
3. **Cross-Tenant Save Tampering**: Submitting an entity modification or insertion with Tenant A's `TenantId` while authenticated as Tenant B must be intercepted and rejected or rebound to Tenant B.

---

## 5. OWASP Security Hardening Verification Plan
1. **OWASP A01: Broken Access Control**: Verify endpoint RBAC and granular permission checks (`Permissions.*`). Ensure patrons cannot execute librarian or administrative commands.
2. **OWASP A02: Cryptographic Failures**: Verify password hashing uses ASP.NET Core Identity PBKDF2 with HMAC-SHA512 and unique per-user cryptographic salts. Verify sensitive tokens and secrets are redacted from audit logs.
3. **OWASP A03: Injection**: Verify all database access uses parameterized EF Core LINQ queries, eliminating SQL injection vectors.
4. **OWASP CSV Formula Injection (DDE)**: Verify all CSV export outputs sanitize leading formula trigger characters (`=`, `+`, `-`, `@`, `\t`, `\r`) by prefixing with a single quote (`'`).

---

## 6. Database Concurrency & Invariant Verification Plan
1. **Anti-Double-Loan Concurrency**: Verify that a physical copy flagged as `Issued` cannot be checked out simultaneously by another borrower.
2. **Reservation FIFO Determinism**: Verify that reservations for a title maintain strict chronological ordering (`QueuePosition` and `ReservedDateUtc`).
3. **Unique Membership Number**: Verify that uniqueness constraints on member accession codes and library card numbers prevent collisions.

---

## 7. Performance & Latency Benchmarks
1. **N+1 Query Elimination**: Ensure high-volume queries utilize Linq `.Select()` projections and `.AsNoTracking()` to retrieve only required fields in a single SQL operation.
2. **Latency Thresholds**: Read and search queries across 100+ entities must execute within 300ms.
3. **Efficient Pagination**: Database queries must use `.Skip()` and `.Take()` at the database query level to prevent loading large tables into memory.

---

## 8. Defect Severity & Exit Criteria

### 8.1 Defect Classification
- **Critical (P0)**: Data loss, cross-tenant leak, authentication bypass, unhandled crash in core circulation/finance.
- **High (P1)**: Major business logic failure without workaround, broken workflow step.
- **Medium (P2)**: UI formatting defect, non-blocking validation inconsistency.
- **Low (P3)**: Minor cosmetic or label discrepancy.

### 8.2 Phase 25 Production Exit Criteria
- 100% of Backend Tests must pass (0 failed, 0 skipped).
- 100% of Frontend Tests must pass (0 failed, 0 skipped).
- 100% of Angular Production Build (`ng build`) bundles must generate cleanly.
- Zero Critical (P0) or High (P1) defects remaining.
- All 9 required testing and readiness reports published in `docs/Testing/`.
