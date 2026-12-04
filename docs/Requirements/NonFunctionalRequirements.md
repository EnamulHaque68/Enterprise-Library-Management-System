# Non-Functional Requirements (NFR) Specification

This document details the Non-Functional Requirements (NFR) governing performance, scalability, security, reliability, availability, accessibility, and maintainability for the Enterprise Multi-Tenant Library Management System.

---

## 1. NFR Catalogue

| ID | Quality Attribute | Specification / Requirement | Verification Method |
| :--- | :--- | :--- | :--- |
| **NFR-001** | **Performance (Interactive API)** | Interactive API requests (barcode lookup, book issue, return, member lookup) shall respond with p95 latency < 500ms under standard operational load. | Automated Load Test (k6 / JMeter) |
| **NFR-002** | **Performance (Search)** | Catalog search queries with faceted filters over 100,000 titles shall respond within 800ms. | Database Query Plan / Benchmark |
| **NFR-003** | **Scalability (Multi-Tenant)** | The system shall support at least 500 concurrent tenants and 10,000 concurrent active users without architectural changes. | Stress Testing / Resource Profiling |
| **NFR-004** | **Availability** | The SaaS platform shall target 99.9% uptime during operational library hours, excluding scheduled maintenance windows. | Monitoring / Health Probes |
| **NFR-005** | **Reliability & ACID Integrity** | All circulation transactions (issue, return, renewal, hold allocation) shall be strictly atomic and transactional. No partial state writes allowed. | Automated Concurrency Integration Tests |
| **NFR-006** | **Security (Data Isolation)** | Cross-tenant data access shall be strictly prevented at the database and application levels. Tenant A shall never read or modify Tenant B data. | Automated Security Penetration Tests |
| **NFR-007** | **Security (Authentication)** | Passwords shall be hashed using adaptive cryptographic algorithms. JWT access tokens shall expire within 60 minutes. Refresh tokens shall support rotation. | Security Audit / Static Analysis |
| **NFR-008** | **Security (Authorization)** | All protected API endpoints shall enforce server-side RBAC and branch scoping. Hiding a frontend button is not accepted as security. | Authorization Unit / API Tests |
| **NFR-009** | **Data Privacy (OPAC)** | The Public OPAC shall never expose private member information, member names, active loans, or borrowing history under any query condition. | Public OPAC Leakage Test Suite |
| **NFR-010** | **Concurrency Protection** | Concurrent issue requests targeting the same physical copy shall prevent double-borrowing via `ROWVERSION` optimistic locking. | Multi-Threaded Stress Test |
| **NFR-011** | **Maintainability (Clean Architecture)** | The codebase shall maintain strict modular boundaries. Zero circular project dependencies; zero direct database cross-joins across modules. | Architecture Unit Tests (`NetArchTest`) |
| **NFR-012** | **Observability** | Structured JSON logging with Serilog shall capture `TenantId`, `UserId`, `CorrelationId`, and execution timestamps for all requests. | Centralized Log Verification |
| **NFR-013** | **Accessibility** | The user interface shall adhere to WCAG 2.1 Level AA standards (keyboard navigation, high-contrast ratios, screen-reader semantic elements). | Axe Core / Lighthouse Audit |
| **NFR-014** | **Responsive Design** | The web application shall provide fully functional responsive layouts across mobile (375px+), tablet (768px+), and desktop (1280px+) viewports. | Responsive UI Layout Test |
| **NFR-015** | **Disaster Recovery (RPO/RTO)** | Target Recovery Point Objective (RPO) <= 15 minutes; target Recovery Time Objective (RTO) <= 60 minutes for catastrophic database restoration. | Simulated Disaster Recovery Drill |
| **NFR-016** | **Localization & Timezone** | The system shall persist all timestamps in UTC while formatting dates, times, currency, and calculating fines according to the institution's local timezone. | Multi-Timezone Unit Tests |
