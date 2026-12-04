# Comprehensive Requirements Traceability Matrix (RTM)

This matrix establishes end-to-end traceability between Functional Requirements (FR), Non-Functional Requirements (NFR), Business Rules (BR), Security Requirements (SEC), Multi-Tenant Requirements (TEN), API Contracts (API), UI Screens (UI), Test Cases (TC), and Acceptance Criteria (AC).

---

## 1. Traceability Index Table

| Requirement ID | Module | User Role | Business Rule | API Contract | UI Screen | Planned Phase | Test Case ID | Acceptance Criteria |
| :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- | :--- |
| **FR-001** (Auth) | M01 | All | BR-017, BR-026 | API-001 (`POST /auth/login`) | UI-001 (Login) | Phase 05 | TC-AUTH-01 | AC-001, AC-002 |
| **FR-002** (Password) | M01 | System | BR-017 | Internal Service | N/A | Phase 05 | TC-AUTH-02 | AC-002 |
| **FR-003** (JWT/Tokens) | M01 | All | BR-017 | API-002 (`POST /auth/refresh`) | N/A | Phase 05 | TC-AUTH-03 | AC-002 |
| **FR-004** (Lockout) | M01 | System | BR-017 | API-001 | UI-001 | Phase 05 | TC-AUTH-04 | AC-003 |
| **FR-007** (Staff Mgmt) | M02 | Admin | BR-018, BR-019 | API-003 (`GET/POST /users`) | UI-002 (Users) | Phase 05 | TC-USER-01 | AC-004 |
| **FR-008** (Roles/RBAC) | M02 | Admin | BR-019 | API-004 (`GET/POST /roles`) | UI-003 (Roles) | Phase 05 | TC-USER-02 | AC-004 |
| **FR-009** (Branch Scope) | M02 | Admin | BR-018 | API-003 | UI-002 | Phase 05 | TC-USER-03 | AC-005 |
| **FR-011** (Library Profile) | M03 | Admin | BR-014 | API-005 (`/library/profile`) | UI-004 (Library) | Phase 06 | TC-LIB-01 | AC-005 |
| **FR-012** (Branches) | M03 | Admin | BR-018 | API-006 (`/branches`) | UI-005 (Branches) | Phase 06 | TC-LIB-02 | AC-005 |
| **FR-013** (Locations) | M03 | Librarian | BR-018 | API-007 (`/locations`) | UI-006 (Locations)| Phase 06 | TC-LIB-03 | AC-005 |
| **FR-015** (Book Catalog) | M04 | Librarian | BR-001, BR-016 | API-008 (`GET/POST /books`) | UI-007 (Books) | Phase 07 | TC-CAT-01 | AC-006 |
| **FR-016** (ISBN Valid) | M04 | Librarian | BR-021 | API-008 | UI-008 (Add Book) | Phase 07 | TC-CAT-02 | AC-006 |
| **FR-019** (Copies/Accession)| M05 | Librarian | BR-001, BR-021 | API-009 (`/book-copies`) | UI-009 (Copies) | Phase 07 | TC-INV-01 | AC-006, AC-008 |
| **FR-020** (Copy Lifecycle) | M05 | Librarian | BR-004, BR-005 | API-010 (`/status`) | UI-009 | Phase 07 | TC-INV-02 | AC-007 |
| **FR-023** (Member Mgmt) | M06 | Librarian | BR-003, BR-020 | API-011 (`/members`) | UI-010 (Members) | Phase 08 | TC-MEM-01 | AC-001, AC-021 |
| **FR-024** (Library Cards) | M06 | Librarian | BR-021 | API-012 (`/cards`) | UI-011 (Card) | Phase 08 | TC-MEM-02 | AC-021 |
| **FR-027** (Tiers) | M07 | Admin | BR-006, BR-025 | API-013 (`/membership-types`)| UI-012 (Tiers) | Phase 08 | TC-POL-01 | AC-011 |
| **FR-028** (Loan Policies) | M07 | Admin | BR-006, BR-025 | API-014 (`/policies`) | UI-013 (Policies)| Phase 08 | TC-POL-02 | AC-011 |
| **FR-030** (Issue Book) | M08 | Librarian | BR-002, 003, 012 | API-015 (`POST /loans/issue`)| UI-014 (Desk) | Phase 09 | TC-CIRC-01 | AC-009, AC-010 |
| **FR-031** (Single Loan) | M08 | System | BR-002, BR-024 | API-015 | UI-014 | Phase 09 | TC-CIRC-02 | AC-010 |
| **FR-032** (Return Book) | M08 | Librarian | BR-009, 011 | API-016 (`POST /return`) | UI-014 | Phase 09 | TC-CIRC-03 | AC-012 |
| **FR-033** (Renewal) | M08 | Member/Staff | BR-008 | API-017 (`POST /renew`) | UI-014, UI-015 | Phase 09 | TC-CIRC-04 | AC-013 |
| **FR-035** (Reservations) | M09 | Member/Staff | BR-013 | API-018 (`POST /reservations`)| UI-016 (Queue)| Phase 10 | TC-RES-01 | AC-014 |
| **FR-037** (Hold Allocation)| M09 | System | BR-023 | Internal / Worker | UI-016 | Phase 10 | TC-RES-02 | AC-015 |
| **FR-038** (Hold Expiry) | M09 | System | BR-023 | Worker Task | UI-016 | Phase 10 | TC-RES-03 | AC-016 |
| **FR-039** (Fine Calc) | M10 | System | BR-009 | Internal Service | UI-017 (Fines) | Phase 11 | TC-FIN-01 | AC-017 |
| **FR-041** (Payments) | M10 | Librarian | BR-022 | API-019 (`POST /payments`)| UI-018 (Payment)| Phase 11 | TC-FIN-02 | AC-018 |
| **FR-042** (Adjustments) | M10 | Admin | BR-010, BR-015 | API-020 (`POST /adjust`)| UI-019 (Adjust)| Phase 11 | TC-FIN-03 | AC-019 |
| **FR-044** (Stocktake) | M11 | Librarian | BR-015, BR-024 | API-021 (`/inventory`) | UI-020 (Stock) | Phase 12 | TC-STK-01 | AC-024 |
| **FR-048** (PO Receiving) | M12 | Acq Officer | BR-001 | API-022 (`POST /receive`) | UI-021 (PO Rec)| Phase 12 | TC-PROC-01 | AC-022 |
| **FR-049** (Notifications) | M13 | System | BR-017 | API-023 (`/notifications`) | UI-022 (Inbox) | Phase 13 | TC-NOT-01 | AC-023 |
| **FR-052** (OPAC Search) | M14 | Public | BR-020 | API-024 (`GET /opac/search`)| UI-023 (OPAC) | Phase 14 | TC-OPAC-01 | AC-020 |
| **FR-055** (Member Portal) | M15 | Member | BR-020 | API-025 (`/member-portal`) | UI-024 (Portal)| Phase 14 | TC-PORT-01 | AC-021 |
| **FR-058** (Digital Lib) | M16 | Staff/Member | BR-017 | API-026 (`/digital-res`) | UI-025 (Digital)| Phase 15 | TC-DIG-01 | AC-001 |
| **FR-060** (Reports) | M17 | Admin/Staff | BR-018 | API-027 (`/reports`) | UI-026 (Reports)| Phase 17 | TC-REP-01 | AC-018 |
| **FR-063** (Dashboards) | M18 | All Roles | BR-018, BR-020 | API-028 (`/dashboards`) | UI-027 (Dash) | Phase 17 | TC-DASH-01 | AC-001 |
| **FR-066** (Audit Trail) | M19 | Admin | BR-010, BR-015 | API-029 (`/audit-logs`) | UI-028 (Audit) | Phase 18 | TC-AUD-01 | AC-019 |
| **FR-068** (Settings) | M20 | Admin | BR-014, BR-025 | API-030 (`/settings`) | UI-029 (Config)| Phase 18 | TC-SET-01 | AC-017 |
| **FR-070** (Omni Search) | M21 | Staff | BR-018 | API-031 (`/search/omni`) | UI-030 (Omni) | Phase 16 | TC-SRCH-01 | AC-001 |
| **FR-072** (Events) | M22 | Staff/Member | BR-017 | API-032 (`/events`) | UI-031 (Events)| Phase 18 | TC-EVT-01 | AC-001 |
| **FR-074** (Advanced Ops) | M23 | Staff/Member | BR-018 | API-033 (`/advanced-ops`) | UI-032 (AdvOps)| Phase 15 | TC-ADV-01 | AC-001 |
| **FR-076** (Integrations) | M24 | System | BR-011, BR-024 | SignalR / Worker | N/A | Phase 13 | TC-INT-01 | AC-023 |
| **FR-079** (Health Probes)| M25 | DevOps | BR-014, BR-026 | API-034 (`/health/ready`) | UI-033 (Health)| Phase 19 | TC-OPS-01 | AC-025 |

---

## 2. Multi-Tenant Requirements Mapping

| Tenant Requirement ID | Requirement Summary | Applied Entity / Component | Enforcement Mechanism |
| :--- | :--- | :--- | :--- |
| **TEN-001** | Subdomain & Custom Domain Resolution | `TenantResolutionMiddleware` | Server-side host header extraction + Redis lookup |
| **TEN-002** | Global EF Core Tenant Query Filtering | `BaseTenantEntity` (all tenant tables) | `WHERE TenantId = @currentTenantId` |
| **TEN-003** | Composite Tenant Indexing | All database tables | Indexes prefixed with `(TenantId, ...)` |
| **TEN-004** | SignalR Tenant Group Isolation | `CirculationHub` | Clients join `tenant_{id}` groups only |
| **TEN-005** | Tenant-Scoped Background Worker Jobs | `LMS.Worker` | Jobs partition and iterate by active tenant |
