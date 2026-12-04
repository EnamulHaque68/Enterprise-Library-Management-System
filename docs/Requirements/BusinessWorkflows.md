# Comprehensive End-to-End Business Workflows

This document models the 30 core business workflows for the Enterprise Multi-Tenant Library Management System.

---

## Workflow Index (30 Workflows)

1. WF-01: Tenant Onboarding
2. WF-02: Institution Setup
3. WF-03: Library & Branch Setup
4. WF-04: Staff Creation
5. WF-05: User Authentication
6. WF-06: Role Assignment
7. WF-07: Book Catalog Creation
8. WF-08: Physical Copy Registration
9. WF-09: Member Registration
10. WF-10: Membership Activation
11. WF-11: Book Issue
12. WF-12: Book Return
13. WF-13: Book Renewal
14. WF-14: Book Reservation
15. WF-15: Reservation Queue Advancement
16. WF-16: Fine Calculation
17. WF-17: Payment Collection
18. WF-18: Lost Book Handling
19. WF-19: Damaged Book Handling
20. WF-20: Book Acquisition Request
21. WF-21: Purchase Order Approval
22. WF-22: Stock Receiving
23. WF-23: Inventory Stocktake
24. WF-24: Notification Delivery
25. WF-25: Member Self-Service Discovery & Renewal
26. WF-26: Public OPAC Search
27. WF-27: Report Generation & Export
28. WF-28: Audit Review
29. WF-29: Tenant Suspension & Reactivation
30. WF-30: Database Backup & Recovery

---

## Detailed Workflow Specifications

### WF-01: Tenant Onboarding
- **Trigger**: New institution subscribes to the LMS SaaS platform.
- **Actor**: Platform Super Admin.
- **Preconditions**: Super Admin is authenticated with global platform permissions.
- **Main Steps**:
  1. Super Admin inputs institution name, unique identifier/subdomain, subscription tier, and primary administrator contact.
  2. System validates subdomain uniqueness across the platform.
  3. System creates `platform.Tenants` record with status `Active`.
  4. System provisions default institutional roles (Admin, Librarian, Staff, Member) and default borrowing policies.
  5. System generates activation link and sends welcome email to the institutional admin.
- **Business Rules**: BR-021, BR-026.
- **Success Outcome**: New tenant is active and ready for institutional setup.
- **Failure Scenarios**: Subdomain already exists; invalid contact email.
- **Data Changes**: New row in `platform.Tenants`, default rows in `identity.Roles`, `settings.Policies`.
- **Notifications**: Email dispatched to institutional admin.
- **Audit Requirements**: Audited in platform security log.

---

### WF-11: Book Issue (Desk Circulation)

```mermaid
sequenceDiagram
    autonumber
    actor Librarian
    participant UI as Librarian Web Portal
    participant API as Circulation API
    participant Engine as Policy & Eligibility Engine
    participant DB as SQL Server (ACID)
    participant Outbox as Transactional Outbox

    Librarian->>UI: Scan Member Library Card Barcode
    UI->>API: GET /api/v1/members/by-card/{barcode}
    API-->>UI: Member Standing (Active, 1 Loan, $0 Fines)

    Librarian->>UI: Scan Book Copy Barcode
    UI->>API: POST /api/v1/circulation/issue (MemberId, Barcode)
    
    API->>Engine: Validate Member Eligibility & Loan Limits
    Engine-->>API: Eligible (Under max loan limit, not suspended)
    
    API->>Engine: Validate BookCopy Status
    Engine-->>API: Status == Available

    API->>Engine: Calculate Due Date (Tenant Calendar & Policy)
    Engine-->>API: Due Date = Today + 14 Days (excluding holidays)

    API->>DB: Atomically Create Loan & Update BookCopy.Status = 'Issued'
    DB-->>API: Commit Success (RowVersion updated)

    API->>Outbox: Write LoanIssuedDomainEvent
    API-->>UI: Return Issue Confirmation & Digital Receipt
    UI-->>Librarian: Display Green Success & Beep Audio
```

- **Trigger**: Patron presents physical book copy at circulation desk.
- **Actor**: Librarian / Assistant Librarian.
- **Preconditions**: Member account is active; copy is physically present and Available.
- **Main Steps**:
  1. Librarian scans member library card barcode. System loads member profile and borrowing standing.
  2. Librarian scans physical book copy barcode.
  3. Server validates:
     - Member status is `Active` and expiration date >= today (BR-003, BR-007).
     - Member active loan count < tier limit (BR-006).
     - Member outstanding fine balance < blocking fine threshold.
     - Book copy status == `Available` (BR-004, BR-005).
     - Copy belongs to user's authorized branch scope (BR-018).
  4. Server calculates loan due date based on membership tier and institution holiday calendar (BR-014).
  5. Inside a single database transaction:
     - Insert record into `circulation.Loans` with `Status = Active`.
     - Update `inventory.BookCopies` status to `Issued` and update `RowVersion`.
     - Enforce single active loan constraint (BR-002, BR-012, BR-024).
  6. Outbox interceptor writes `BookIssuedEvent`.
  7. Return loan confirmation and printable receipt number to UI.
- **Failure Scenarios**: Member suspended; copy already issued (concurrency collision HTTP 409); overdue fines block borrowing.
- **Data Changes**: Insert `circulation.Loans`, update `inventory.BookCopies`, insert `platform.OutboxMessages`.
- **Notifications**: Optional checkout confirmation email/SMS.
- **Audit**: Logged with Librarian ID, Member ID, Copy ID, Due Date, and Correlation ID.

---

### WF-12: Book Return Processing

```mermaid
sequenceDiagram
    autonumber
    actor Librarian
    participant UI as Librarian Web Portal
    participant API as Circulation API
    participant DB as SQL Server
    participant Outbox as Transactional Outbox
    participant Worker as LMS.Worker

    Librarian->>UI: Scan Book Copy Barcode
    UI->>API: POST /api/v1/circulation/return (Barcode, Condition)

    API->>DB: Find Active Loan & Lock Row
    API->>API: Calculate Overdue Days (ReturnDate - DueDate)
    
    alt Overdue Days > Grace Period
        API->>DB: Create FineCharge (Days * DailyRate, Capped)
    end

    API->>DB: Update Loan (ReturnedAt = Now, Status = Returned)
    API->>DB: Update BookCopy (Status = 'Available', Condition = Condition)
    API->>Outbox: Save BookReturnedDomainEvent
    DB-->>API: Commit Transaction

    API-->>UI: Return Success (Fine Assessed: $X)
    
    Worker->>Outbox: Poll BookReturnedDomainEvent
    Worker->>DB: Check Pending Reservation Queue for BookId
    alt Reservation Exists
        Worker->>DB: Allocate Next Hold (BookCopy.Status = 'Reserved')
        Worker->>Worker: Dispatch Member Hold Notification (SMS/Email)
    end
```

- **Trigger**: Patron returns borrowed book copy to circulation desk or drop box.
- **Actor**: Librarian.
- **Preconditions**: Copy is currently marked as `Issued`.
- **Main Steps**:
  1. Librarian scans copy barcode and inspects condition (New, Good, Worn, Damaged).
  2. Server identifies active loan for the copy.
  3. Server evaluates return date against due date:
     - If returned late, calculates overdue fine based on tenant policy (BR-009).
  4. In a single atomic transaction:
     - Update `circulation.Loans` status to `Returned`, set `ReturnedAt = UTC`, record condition.
     - If overdue, insert record into `finance.FineCharges`.
     - Update `inventory.BookCopies` status to `Available` (or `Damaged` if damaged).
     - Save `BookReturnedDomainEvent` to Outbox (BR-011).
  5. Background worker (`LMS.Worker`) detects `BookReturnedDomainEvent`:
     - Checks if an active reservation queue exists for the bibliographic book.
     - If a reservation exists, changes copy status to `Reserved/Held`, assigns hold expiration timer, and notifies the waiting member (BR-023).
- **Failure Scenarios**: No active loan found for copy; concurrency token mismatch.
- **Data Changes**: Update `circulation.Loans`, update `inventory.BookCopies`, insert `finance.FineCharges` (if overdue), insert `platform.OutboxMessages`.
- **Notifications**: Hold ready notification to next reserved patron; return confirmation receipt to returning patron.
- **Audit**: Logged in `audit.AuditLogs`.

---

### WF-13: Book Renewal
- **Trigger**: Member or librarian requests extension of active loan due date.
- **Actor**: Member (via self-service portal) or Librarian (at desk).
- **Preconditions**: Loan is currently `Active`; renewal count < max allowed renewals.
- **Main Steps**:
  1. User selects active loan and requests renewal.
  2. Server verifies:
     - Current renewal count < allowed limit (e.g. max 2 renewals).
     - No other member has placed an active reservation on the bibliographic title (BR-008).
     - Member has no blocking overdue fines or suspensions.
  3. Server computes new due date by adding loan duration days to current due date or today.
  4. Server increments `RenewalCount` and updates `DueAt` on `circulation.Loans`.
  5. Audit entry created.
- **Failure Scenarios**: Renewal limit reached; active hold queue exists for title; membership expired.

---

### WF-14: Book Reservation
- **Trigger**: Member wants a book title that has 0 available physical copies.
- **Actor**: Member / Librarian.
- **Preconditions**: Member has an active membership; no copies currently available.
- **Main Steps**:
  1. Member locates title in catalog and clicks "Reserve".
  2. Server verifies member has not exceeded maximum active reservations limit.
  3. Server verifies member does not already hold an active reservation for this book (BR-013).
  4. Server creates `reservations.Reservations` record with deterministic queue priority (FIFO timestamp).
  5. System informs member of their queue position.
- **Success Outcome**: Reservation queued; member receives confirmation.

---

### WF-15: Reservation Queue Advancement
- **Trigger**: A held copy expires without pickup or reservation is cancelled.
- **Actor**: Background Worker (`LMS.Worker`) or Librarian.
- **Main Steps**:
  1. Scheduled worker queries `reservations.Reservations` for holds where `HoldExpiresAt < UtcNow` and `Status = HoldAllocated`.
  2. Mark expired reservation as `Expired`.
  3. Check if subsequent reservations exist in the queue for the book.
  4. If yes: allocate copy to the next member in priority order, set new hold expiration, and dispatch notification.
  5. If no: set `BookCopy.Status = Available`.

---

### WF-16: Fine Calculation & Assessment
- **Trigger**: Return of an overdue book OR daily midnight batch fine assessment job.
- **Actor**: System (Automatic) / Librarian.
- **Main Steps**:
  1. Calculate `DaysOverdue = ReturnDate - DueDate`.
  2. If `DaysOverdue > GracePeriod`:
     - `ChargeableDays = DaysOverdue - GracePeriod`.
     - `CalculatedFine = MIN(ChargeableDays * DailyRate, MaxCap)`.
  3. Post charge record to `finance.FineCharges`.
  4. Member outstanding balance increases by calculated fine.

---

### WF-17: Payment Collection
- **Trigger**: Member pays outstanding library fines at the desk or online.
- **Actor**: Librarian / Member.
- **Preconditions**: Member has outstanding fine balance > 0; payment amount > 0 (BR-022).
- **Main Steps**:
  1. Librarian retrieves member balance and selects unpaid/partially paid charges.
  2. Librarian enters payment amount, payment method (Cash, Card, Online), and external reference.
  3. Server validates payment amount does not exceed balance.
  4. In a transaction:
     - Insert record into `finance.Payments`.
     - Generate sequential unique receipt number (e.g. `RCP-2026-000492`).
     - Allocate payment against charges (`finance.PaymentAllocations`), marking fully paid charges as `Paid`.
     - Update member total outstanding fine balance.
  5. System generates printable digital receipt.

---

### WF-18: Lost Book Handling
- **Trigger**: Member reports book lost or loan is 60+ days overdue.
- **Actor**: Librarian.
- **Main Steps**:
  1. Librarian selects active loan and marks as "Reported Lost".
  2. Inside an atomic transaction:
     - Update `circulation.Loans.Status = 'Lost'`.
     - Update `inventory.BookCopies.Status = 'Lost'`.
     - Assess lost book replacement fee + processing charge into `finance.FineCharges`.
  3. Outbox event written; audit record logged.

---

### WF-19: Damaged Book Handling
- **Trigger**: Physical copy returned with severe damage (water, torn pages).
- **Actor**: Librarian.
- **Main Steps**:
  1. Librarian inspects copy during return, captures condition and damage notes.
  2. Close loan, update `inventory.BookCopies.Status = 'Damaged'`.
  3. Assess damage fee according to institutional schedule into `finance.FineCharges`.
  4. Copy sent to maintenance or withdrawn from circulation.

---

### WF-20: Book Acquisition Request
- **Trigger**: Faculty or librarian requests purchase of new titles.
- **Actor**: Staff / Faculty / Acquisition Officer.
- **Main Steps**:
  1. Staff submits purchase request with title, author, ISBN, estimated cost, and quantity.
  2. Request created with status `PendingApproval`.
  3. Routing notification sent to Library Administrator.

---

### WF-21: Purchase Order Approval
- **Trigger**: Acquisition administrator reviews pending purchase requests.
- **Actor**: Institution Admin / Head Librarian.
- **Main Steps**:
  1. Admin inspects request line items and budget availability.
  2. Approves or rejects request with recorded reason.
  3. If approved, system generates official Purchase Order (PO) assigned to selected vendor.

---

### WF-22: Stock Receiving (Procurement to Accession)
- **Trigger**: Physical shipment of ordered books arrives at the library.
- **Actor**: Acquisition Officer / Librarian.
- **Main Steps**:
  1. Staff opens PO and matches received items against PO line items.
  2. Enters invoice number, unit cost, and actual received quantity.
  3. System automatically generates physical `BookCopy` records with unique Accession Numbers and barcodes.
  4. Copies assigned to initial receiving branch and shelf location; status set to `Available`.
  5. PO marked as `PartiallyReceived` or `Closed`.

---

### WF-23: Inventory Stocktake
- **Trigger**: Annual or periodic shelf inventory audit.
- **Actor**: Librarian.
- **Main Steps**:
  1. Librarian creates stocktake session selecting Branch, Floor, and Section.
  2. System snapshots expected copies currently located on those shelves.
  3. Librarian scans copy barcodes sequentially.
  4. System computes:
     - Present (Scanned as expected)
     - Missing (Expected but not scanned)
     - Misplaced (Scanned here, but registered on another shelf)
  5. Discrepancy report reviewed; authorized administrator reconciles system status.

---

### WF-24: Notification Delivery
- **Trigger**: Transaction event (checkout, hold ready, overdue) or scheduled job.
- **Actor**: System (`LMS.Worker`).
- **Main Steps**:
  1. Worker reads pending notification from queue.
  2. Formats message using tenant-specific template.
  3. Sends via configured provider (In-App, SMTP Email, SMS API).
  4. Updates delivery status (`Sent`, `Failed`) with timestamp and retry counter.

---

### WF-25: Member Self-Service Discovery & Renewal
- **Trigger**: Member logs into Member Portal.
- **Actor**: Member.
- **Main Steps**:
  1. Member views personalized dashboard (active loans, due dates, fines).
  2. Clicks "Renew" on an eligible active loan.
  3. Server validates renewal criteria (BR-008, BR-033) and extends due date.
  4. UI updates instantly with new due date.

---

### WF-26: Public OPAC Search
- **Trigger**: Anonymous public visitor searches library catalog online.
- **Actor**: Public Visitor.
- **Main Steps**:
  1. Visitor types search keywords into OPAC search bar.
  2. Server queries indexed bibliographic catalog matching title, author, ISBN, or subject.
  3. Server aggregates physical availability (e.g., "3 of 5 copies available at Central Branch").
  4. Returns public results; no member names or private data are accessed or exposed (BR-020).

---

### WF-27: Report Generation & Export
- **Trigger**: Administrator requests monthly circulation or financial report.
- **Actor**: Institution Admin / Reporting User.
- **Main Steps**:
  1. User selects report type (e.g. Overdue Aging Report), date range, and branch filter.
  2. Server generates aggregated report within permitted branch scope.
  3. User requests export (CSV, Excel, or PDF).
  4. Server streams generated file download.

---

### WF-28: Audit Review
- **Trigger**: Investigation of a financial adjustment or security event.
- **Actor**: Institution Admin / Super Admin.
- **Main Steps**:
  1. Admin opens Audit Trail screen and filters by Entity (`FineAdjustment`), Date Range, or Actor.
  2. Inspects immutable log showing who performed the action, timestamp, correlation ID, and before/after diff.

---

### WF-29: Tenant Suspension & Reactivation
- **Trigger**: Tenant subscription lapse or administrative order.
- **Actor**: Platform Super Admin.
- **Main Steps**:
  1. Super Admin toggles tenant status to `Suspended`.
  2. Tenant cache invalidated in Redis.
  3. Subsequent requests from any user belonging to that tenant are immediately rejected with HTTP 403 `TENANT_SUSPENDED`.
  4. Background workers pause scheduled tasks for that tenant.
  5. Reactivation restores normal operations immediately upon Super Admin action.

---

### WF-30: Database Backup & Recovery
- **Trigger**: Automated nightly schedule OR disaster recovery incident.
- **Actor**: Automated DBA Job / DevOps Engineer.
- **Main Steps**:
  1. Automated job executes Full SQL Server backup, differential every 4 hours, transaction logs every 15 minutes.
  2. In disaster scenario: restore latest full backup, roll forward differential and log backups to desired recovery point.
  3. Verify database integrity via `DBCC CHECKDB`.
  4. Perform smoke test verification.
