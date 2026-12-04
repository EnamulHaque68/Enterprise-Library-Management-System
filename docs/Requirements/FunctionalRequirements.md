# Comprehensive Functional Requirements (FR) Catalogue

This document defines the complete functional requirements for the Enterprise Multi-Tenant Library Management System (LMS) across all 25 mandatory modules.

---

## M01: Authentication & Account Security

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-001** | Secure Multi-Tenant Login | All Users | The system shall authenticate users using username/email, password, and resolved tenant context. | Master SRS M01; Complete FR-AUTH-01 |
| **FR-002** | Password Hashing | System | Passwords shall be hashed using modern adaptive algorithms (PBKDF2 / Argon2 / ASP.NET Core Identity hasher); plaintext storage is prohibited. | Master SRS M01; Complete FR-AUTH-02 |
| **FR-003** | JWT & Refresh Token Rotation | All Users | The system shall issue short-lived JWT access tokens (15-60 min) and support refresh token rotation with family revocation on reuse. | Master SRS M01; Complete FR-AUTH-03 |
| **FR-004** | Account Lockout Protection | System | The system shall track failed login attempts per account and enforce temporary lockout after 5 consecutive failures. | Master SRS M01; Complete FR-AUTH-05 |
| **FR-005** | Secure Session Revocation | All Users | The system shall allow users to log out and revoke active refresh tokens and sessions. | Master SRS M01; Complete FR-AUTH-06 |
| **FR-006** | Password Reset Workflow | All Users | The system shall support secure password reset via time-limited, cryptographically random single-use tokens sent via email. | Master SRS M01; Complete FR-AUTH-07 |

---

## M02: User, Role & Permission Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-007** | Staff Account Management | Institution Admin | Administrators shall create, update, activate, and deactivate staff user accounts within their tenant. | Master SRS M02; Complete Sec 5 |
| **FR-008** | Granular RBAC Configuration | Institution Admin | Administrators shall create custom roles and assign fine-grained permissions using `Module.Resource.Action` notation. | Master SRS M02; Complete Sec 5 |
| **FR-009** | Branch Scope Assignment | Institution Admin | Administrators shall bind staff users to specific branches to restrict operational actions to assigned branches. | Master SRS M02; Master Sec 4 |
| **FR-010** | Privilege Escalation Prevention | System | Staff users shall be prevented from assigning themselves roles or permissions exceeding their own granted permissions. | Master SRS M02; BR-019 |

---

## M03: Library & Branch Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-011** | Institution Profile Configuration | Institution Admin | Maintain institutional profile, contact details, official branding, and operational timezone. | Master SRS M03; Complete Sec 6 |
| **FR-012** | Multi-Branch Hierarchy | Institution Admin | Create and manage branches/campuses with independent codes, physical addresses, and main branch flags. | Master SRS M03; Complete Sec 6 |
| **FR-013** | Physical Location Hierarchy | Librarian | Configure hierarchical shelving locations: Floor -> Room -> Section -> Shelf -> Rack. | Master SRS M03; Complete FR-INV-04 |
| **FR-014** | Institutional Calendar & Holidays | Institution Admin | Define operating days, hours, and scheduled holidays used for due date and fine calculations. | Master SRS M03; Complete Sec 6 |

---

## M04: Book Catalog Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-015** | Bibliographic Book Management | Librarian | Create, edit, view, and soft-delete/archive bibliographic titles (Title, Edition, Year, Language, Summary, Page Count, Cover Image). | Master SRS M04; Complete FR-CAT-01, 02 |
| **FR-016** | ISBN Validation & De-duplication | Librarian | Validate ISBN-10/ISBN-13 formats with check-digit validation and detect duplicate catalog entries. | Master SRS M04; Complete FR-CAT-04 |
| **FR-017** | Multi-Author & Category Taxonomy | Librarian | Associate multiple authors, publishers, categories, subjects, and series to a bibliographic title. | Master SRS M04; Complete FR-CAT-03 |
| **FR-018** | Bibliographic vs Physical Copy Separation | System | The system shall strictly maintain bibliographic `Book` records separate from physical `BookCopy` records. | Master SRS M04; BR-001 |

---

## M05: Physical Copy & Accession Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-019** | Accession & Barcode Generation | Librarian | Register individual physical copies (`BookCopy`) with unique accession numbers and scannable barcodes/QR codes. | Master SRS M05; Complete FR-INV-01, 02 |
| **FR-020** | Physical Copy Status Lifecycle | Librarian | Track copy status: `Available`, `Issued`, `Reserved`, `Lost`, `Damaged`, `Maintenance`, `Withdrawn`. | Master SRS M05; Complete FR-INV-03 |
| **FR-021** | Shelf Location Assignment | Librarian | Assign and update physical copy locations to specific branch shelves and racks. | Master SRS M05; Complete FR-INV-04 |
| **FR-022** | Copy Status History Tracking | System | Maintain an immutable audit log of all copy status transitions and condition changes over time. | Master SRS M05; Complete FR-INV-05 |

---

## M06: Member Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-023** | Patron Registration | Librarian | Register member profiles (Student, Faculty, Staff, Public) with unique Member Code, contact info, and profile metadata. | Master SRS M06; Complete FR-MEM-01, 02 |
| **FR-024** | Library Card Issuance | Librarian | Generate printable physical or digital library cards with unique scannable barcodes or QR codes. | Master SRS M06; Complete FR-MEM-07 |
| **FR-025** | Member Account Standing | System | Calculate active loan count, overdue loan count, and total outstanding unpaid fines dynamically. | Master SRS M06; Complete FR-MEM-06 |
| **FR-026** | Member Account Lifecycle | Librarian | Manage member statuses: `Active`, `Suspended`, `Expired`, `Inactive`. | Master SRS M06; Complete FR-MEM-04 |

---

## M07: Membership & Policy Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-027** | Membership Tier Configuration | Institution Admin | Configure membership types with validity duration, subscription fees, and renewal guidelines. | Master SRS M07; Complete FR-SET-01 |
| **FR-028** | Borrowing Policy Rules | Institution Admin | Define maximum active loan limits, loan durations (days), renewal limits, and reservation limits per tier and material type. | Master SRS M07; Complete FR-SET-02, 03 |
| **FR-029** | Fine Policy Rules | Institution Admin | Configure overdue fine rates per day, grace periods (days), and maximum fine caps per membership tier. | Master SRS M07; Complete FR-SET-04 |

---

## M08: Circulation Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-030** | Book Issue Transaction | Librarian | Atomically issue an available copy to an eligible member, validate loan limits, set status to `Issued`, and create `Loan`. | Master SRS M08; Complete FR-CIR-01, 04 |
| **FR-031** | Single Active Loan Constraint | System | Guarantee that a single physical copy cannot have more than one active loan at any time. | Master SRS M08; BR-002 |
| **FR-032** | Book Return Processing | Librarian | Atomically return an active loan, inspect condition, calculate overdue duration and fine, and update copy status. | Master SRS M08; Complete FR-CIR-05, 06 |
| **FR-033** | Loan Renewal | Librarian / Member | Renew an active loan if within renewal limit and no blocking reservation exists for the title. | Master SRS M08; Complete FR-CIR-09 |
| **FR-034** | High-Speed Barcode Circulation | Librarian | Provide keyboard-friendly desk screens optimized for rapid barcode scan-and-confirm issue/return workflows. | Master SRS M08; Master Sec 10 |

---

## M09: Reservation & Queue Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-035** | Reserve Unavailable Book | Member / Librarian | Allow eligible members to place a reservation on a currently unavailable book. | Master SRS M09; Complete FR-RES-01 |
| **FR-036** | Deterministic Queue Ordering | System | Order reservation requests deterministically based on member priority and FIFO creation timestamp. | Master SRS M09; Complete FR-RES-02 |
| **FR-037** | Automatic Hold Allocation | System | Upon book return, if an active reservation exists, allocate the returned copy as `Reserved/Held` for the next member. | Master SRS M09; Complete FR-RES-03 |
| **FR-038** | Hold Expiration & Queue Advance | System | Expire unclaimed holds after configured hold period (e.g. 48 hours) and advance to the next waiting member. | Master SRS M09; Complete FR-RES-05 |

---

## M10: Fines, Charges & Payments

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-039** | Deterministic Fine Calculation | System | Calculate overdue fines using the formula: `MAX(0, DaysOverdue - GracePeriod) * DailyRate`, capped at `MaxFineAmount`. | Master SRS M10; Complete FR-FIN-01, 02 |
| **FR-040** | Lost & Damaged Charges | Librarian | Assess replacement and administrative damage charges on physical copies. | Master SRS M10; Complete FR-FIN-03 |
| **FR-041** | Payment Collection & Receipts | Librarian | Record full or partial payments, generate unique receipt numbers, and reduce outstanding balances. | Master SRS M10; Complete FR-FIN-04, 05 |
| **FR-042** | Traceable Financial Adjustments | Institution Admin | Waive or adjust fines requiring privileged authorization, an audit reason, and before/after tracking. | Master SRS M10; Complete FR-FIN-06 |

---

## M11: Inventory & Stock Management

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-043** | Real-Time Stock Overview | Librarian / Admin | Display aggregate counts: total copies, available, issued, held, lost, damaged, maintenance, and withdrawn. | Master SRS M11; Complete Sec 6 |
| **FR-044** | Physical Stocktake Sessions | Librarian | Initiate stocktake sessions by shelf/branch, scan barcodes, and record counted vs expected inventory. | Master SRS M11; Master Sec 7 WF-11 |
| **FR-045** | Stock Reconciliation & Auditing | Institution Admin | Review stock discrepancies, apply authorized inventory adjustments, and reconcile system inventory. | Master SRS M11; Master Sec 7 WF-11 |

---

## M12: Acquisition & Procurement

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-046** | Vendor Profile Management | Acquisition Officer | Maintain book vendor profiles, contact details, payment terms, and vendor performance history. | Master SRS M12; Master Sec 5 |
| **FR-047** | Purchase Order Lifecycle | Acquisition Officer | Create purchase requests, route for administrative approval, and generate official Purchase Orders. | Master SRS M12; Master Sec 5 |
| **FR-048** | Goods Receiving into Accession | Acquisition Officer | Receive ordered book shipments, capture invoice details, and automatically create physical `BookCopy` records. | Master SRS M12; Master Sec 7 WF-10 |

---

## M13: Notifications & Communication

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-049** | Multi-Channel Notifications | System | Dispatch automated notifications via in-app alerts, email, and SMS for circulation and account events. | Master SRS M13; Complete FR-NOT-01, 02 |
| **FR-050** | Due-Soon & Overdue Reminders | System | Automated background execution of due-date reminders (3 days before due) and daily overdue notices. | Master SRS M13; Master Sec 14 |
| **FR-051** | Hold Ready Notifications | System | Notify members immediately when a reserved book copy becomes available and held for pickup. | Master SRS M13; Master Sec 14 |

---

## M14: Public OPAC (Online Public Access Catalog)

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-052** | Anonymous Catalog Search | Public User | Public discovery of books by title, author, ISBN, category, publisher, and language without authentication. | Master SRS M14; Complete Sec 3 |
| **FR-053** | Public Availability & Location | Public User | Display physical copy availability count and public shelf location without exposing member data. | Master SRS M14; BR-020 |
| **FR-054** | Public Library Information | Public User | Publicly view library profile, operating hours, holiday closures, contact details, and announcements. | Master SRS M14; Master Sec 5 |

---

## M15: Member Self-Service Portal

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-055** | Member Dashboard | Member | View active loans, upcoming due dates, reservation queue standings, outstanding fine balances, and notices. | Master SRS M15; Master Sec 3 |
| **FR-056** | Self-Service Renewal | Member | Request renewal of eligible active loans directly from the member portal subject to policy limits. | Master SRS M15; Complete Sec 4 |
| **FR-057** | Self-Service Reservation | Member | Request reservations for unavailable books and track position in the hold queue. | Master SRS M15; Complete Sec 4 |

---

## M16: Digital Library & Resources

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-058** | Digital Asset Catalog | Librarian | Catalog digital documents, research papers, and institutional PDFs with metadata and access rights. | Master SRS M16; Master Sec 5 |
| **FR-059** | Secure Asset Streaming / Download | Member | Provide secure, expiring signed URLs for authorized member viewing or downloading of digital assets. | Master SRS M16; Master Sec 5 |

---

## M17: Reports & Analytics

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-060** | Operational Circulation Reports | Admin / Librarian | Generate daily issue/return logs, active loans, due today, and overdue reports with branch filtering. | Master SRS M17; Complete FR-REP-02 |
| **FR-061** | Financial Reconciliation Reports | Institution Admin | Generate assessed fines vs collected payments reports, adjustments log, and outstanding balances ledger. | Master SRS M17; Complete FR-REP-02 |
| **FR-062** | Data Exporting | Admin / Librarian | Export reports to CSV, Excel, and PDF formats respecting user branch and permission scopes. | Master SRS M17; Complete FR-REP-04 |

---

## M18: Role-Specific Dashboards

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-063** | Super Admin Platform Dashboard | Super Admin | Overview of tenant counts, active subscriptions, total system loans, storage metrics, and platform health. | Master SRS M18; Master Sec 3 |
| **FR-064** | Institution Admin Dashboard | Institution Admin | Institutional KPIs: active catalog count, copies, active loans, overdue loans, revenue collected, staff activity. | Master SRS M18; Master Sec 3 |
| **FR-065** | Librarian Desk Dashboard | Librarian | Daily operational overview: today's issues, returns, items due today, pending holds, quick barcode actions. | Master SRS M18; Master Sec 3 |

---

## M19: Audit & Activity Monitoring

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-066** | Immutable Audit Trail Logging | System | Record actor, action, entity, entity ID, correlation ID, timestamp, and safe before/after snapshots. | Master SRS M19; Complete FR-AUD-01, 02 |
| **FR-067** | Privileged Action Audit Search | Institution Admin | Query and inspect audit trails for financial adjustments, permission modifications, overrides, and deletions. | Master SRS M19; Complete FR-AUD-04 |

---

## M20: System Settings & Policies

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-068** | Localization & Formatting Settings | Institution Admin | Configure institution currency symbol, date formatting, language, and barcode prefix conventions. | Master SRS M20; Complete FR-SET-06 |
| **FR-069** | Effective-Dated Policy Versioning | Institution Admin | Maintain policy change history with effective dates and audit timestamps for borrowing and fine rules. | Master SRS M20; BR-025 |

---

## M21: Search, Filtering & Global Search

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-070** | Omnibox Global Search | Staff | Single search box searching across titles, ISBNs, authors, member codes, and copy barcodes. | Master SRS M21; Master Sec 11 |
| **FR-071** | Server-Side Faceted Filtering | All Users | Filter catalog by category, author, branch, availability, language, and publication year with pagination. | Master SRS M21; Master Sec 11 |

---

## M22: Events & Reading Programs

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-072** | Event Publication | Librarian | Create and publish library workshops, author sessions, and reading challenges with capacity limits. | Master SRS M22; Master Sec 5 |
| **FR-073** | Member Event Registration | Member / Librarian | Register members for events, track waitlists, and record physical attendance. | Master SRS M22; Master Sec 5 |

---

## M23: Advanced Library Operations

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-074** | Inter-Library Loan (ILL) Workflow | Librarian | Request and track book loans transferred between participating library institutions. | Master SRS M23; Master Sec 5 |
| **FR-075** | Study Seat & Room Reservation | Member / Librarian | Reserve library study carrels, reading rooms, and conference desks subject to operating hours. | Master SRS M23; Master Sec 5 |

---

## M24: Integrations & Automation

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-076** | Barcode / QR Scanner Integration | Librarian | Support plug-and-play USB/Bluetooth barcode scanners using standard keyboard input emulation. | Master SRS M24; Master Sec 15 |
| **FR-077** | Real-Time SignalR Broadcasts | System | Push real-time desk circulation notifications and hold alerts to connected staff and member clients. | Master SRS M24; Master Sec 14 |
| **FR-078** | Transactional Outbox Background Worker | System | Execute scheduled background jobs: overdue fine assessment, hold expiration, email dispatch via `LMS.Worker`. | Master SRS M24; Master Sec 14 |

---

## M25: Backup, Deployment & Maintenance

| ID | Title | User Role | Description | Source SRS |
| :--- | :--- | :--- | :--- | :--- |
| **FR-079** | System Health Probes | DevOps / Admin | Expose `/health/live` and `/health/ready` endpoints checking database connectivity, Redis, and workers. | Master SRS M25; Master Sec 12 |
| **FR-080** | Platform Maintenance Mode | Super Admin | Enable maintenance mode to safely perform database migrations while displaying friendly maintenance UI. | Master SRS M25; Master Sec 26 |
