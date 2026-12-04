# Measurable Acceptance Criteria (AC) Catalogue

This document defines the testable, unambiguous acceptance criteria (AC) governing all 25 modules and critical business workflows of the Enterprise Multi-Tenant Library Management System.

---

## 1. Authentication, Security & Tenancy

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-001** | Multi-Tenant Isolation | **Given** a user authenticated under Tenant A, **When** they attempt to read or modify any resource belonging to Tenant B, **Then** the server must return HTTP 404 (Not Found) or 403 (Forbidden), and zero data from Tenant B must be disclosed or modified. |
| **AC-002** | Secure Authentication | **Given** a registered user, **When** valid credentials and tenant context are submitted, **Then** the server returns an access token valid for <= 60 minutes and an encrypted refresh token; passwords are never returned in payloads. |
| **AC-003** | Account Lockout | **Given** a user account, **When** 5 consecutive failed login attempts occur within 10 minutes, **Then** the account is locked for at least 15 minutes, and subsequent login attempts return HTTP 429 / 400 with lockout message. |
| **AC-004** | Privilege Escalation Block | **Given** a Librarian user, **When** they attempt to assign roles or permissions to themselves or other users, **Then** the server rejects the request with HTTP 403 Forbidden. |
| **AC-005** | Branch Scope Enforcement | **Given** a Librarian assigned exclusively to Branch "North", **When** they attempt to issue a copy located at Branch "South", **Then** the server rejects the request with HTTP 403 `BRANCH_ACCESS_DENIED`. |

---

## 2. Catalog & Physical Inventory

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-006** | Bibliographic & Copy Separation | **Given** a bibliographic `Book` record, **When** multiple physical copies are registered, **Then** each copy receives an independent, unique accession number and barcode, while referencing the same bibliographic parent. |
| **AC-007** | Copy Status Integrity | **Given** a physical copy in `Lost`, `Damaged`, `Maintenance`, or `Withdrawn` status, **When** an issue command is dispatched, **Then** the server rejects the issue with HTTP 400 `INVALID_COPY_STATUS`. |
| **AC-008** | Accession Uniqueness | **Given** an existing accession number in Tenant A, **When** another copy is registered with the same accession number under Tenant A, **Then** the server rejects creation with HTTP 409 Conflict. |

---

## 3. Circulation & Concurrency

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-009** | Atomic Book Issue | **Given** an available copy and eligible member, **When** issue command executes, **Then** the copy status becomes `Issued`, active loan count increments, due date is calculated according to policy, and an active `Loan` record is created atomically. |
| **AC-010** | Concurrent Issue Prevention | **Given** a single available copy, **When** two librarians concurrently submit issue requests for different members, **Then** exactly one request succeeds (HTTP 200/201) and the second request fails with HTTP 409 Conflict or 400 Not Available. |
| **AC-011** | Loan Limit Enforcement | **Given** a member with active loans equal to their tier maximum limit, **When** another issue is attempted for that member, **Then** the server rejects the command with HTTP 400 `LOAN_LIMIT_EXCEEDED`. |
| **AC-012** | Atomic Return & Overdue Assessment | **Given** an active loan returned 5 days past due date with a 2-day grace period and $1.00/day fine, **When** return command executes, **Then** the loan status becomes `Returned`, a fine of $3.00 is posted, and the copy status is updated in a single transaction. |
| **AC-013** | Renewal Block by Hold Queue | **Given** an active loan, **When** another member holds an active pending reservation for that title, **Then** renewal requests for the active loan are rejected with HTTP 400 `RENEWAL_BLOCKED_BY_RESERVATION`. |

---

## 4. Reservations & Queue Management

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-014** | Deterministic Queue Position | **Given** multiple members reserving the same title, **When** reservations are placed, **Then** queue positions are assigned strictly in FIFO order based on creation timestamp and member priority tier. |
| **AC-015** | Hold Allocation on Return | **Given** an active reservation queue for Book X, **When** a copy of Book X is returned, **Then** the copy status is set to `Reserved/Held`, the hold is assigned to the next eligible reservation in queue, and hold expiration is set. |
| **AC-016** | Hold Expiration & Queue Advance | **Given** an allocated hold that reaches its expiration timestamp without pickup, **When** background job executes, **Then** the hold is marked `Expired`, and the copy is automatically reallocated to the subsequent waiting reservation. |

---

## 5. Finance & Payments

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-017** | Deterministic Fine Formula | **Given** an overdue loan, **When** fine is assessed, **Then** `FineAmount == MIN(MAX(0, DaysOverdue - GracePeriod) * DailyRate, MaxCap)` without floating-point rounding errors. |
| **AC-018** | Payment Collection & Receipts | **Given** an unpaid fine balance of $10.00, **When** a payment of $6.00 is posted, **Then** remaining balance becomes $4.00, a unique receipt number is generated, and payment allocation is logged. |
| **AC-019** | Financial Adjustment Audit | **Given** a fine adjustment or waiver, **When** executed by an authorized administrator, **Then** the record captures the actor, original amount, adjusted amount, mandatory reason string, and timestamp. |

---

## 6. Public OPAC & Privacy

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-020** | Public OPAC Privacy | **Given** an unauthenticated request to `/api/v1/opac/search` or `/api/v1/opac/books/{id}`, **Then** the response contains bibliographic metadata and available copy count, but strictly ZERO member names, borrower IDs, or loan history. |
| **AC-021** | Member Self-Service Scoping | **Given** Member A authenticated in the Member Portal, **When** requesting loans or fines, **Then** Member A can see only their own records, and requesting Member B's ID returns HTTP 403 Forbidden. |

---

## 7. Procurement, Inventory & Background Workers

| ID | Feature / Area | Measurable Acceptance Criteria |
| :--- | :--- | :--- |
| **AC-022** | Purchase Order Receiving | **Given** an approved Purchase Order for 5 copies of Title Y, **When** goods are received, **Then** exactly 5 new physical `BookCopy` records with unique accession numbers are created and linked to the receiving invoice. |
| **AC-023** | Idempotent Background Jobs | **Given** a scheduled worker job executing overdue fine assessment or hold expiration, **When** the job runs twice in succession, **Then** zero duplicate fines or double queue advancements are created. |
| **AC-024** | Stocktake Discrepancy Reporting | **Given** a stocktake session where expected copies = 50 and scanned copies = 48, **Then** the system flags exactly the 2 unscanned copies as `Missing` in the discrepancy report. |
| **AC-025** | System Health Probes | **Given** operational infrastructure, **When** `GET /health/ready` is probed, **Then** HTTP 200 OK is returned only if SQL Server, Redis, and Background Worker are all healthy and connected. |
