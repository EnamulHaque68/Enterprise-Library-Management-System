# Circulation Workflows
## Issue, Return & Renewal Processes
### Enterprise Multi-Tenant Library Management System

---

## 1. Book Checkout / Issue Workflow

```mermaid
flowchart TD
    Start(["Patron & Item Scan"]) --> VPatron["Validate Patron Eligibility"]
    VPatron --> CondPatron{"Patron Eligible?"}
    CondPatron -- "No" --> RejectPatron["Reject Checkout (Explain Reason)"]
    CondPatron -- "Yes" --> VCopy["Validate Book Copy Status"]
    VCopy --> CondCopy{"Copy Status == 'Available'?"}
    CondCopy -- "No" --> RejectCopy["Reject Checkout (Item Not Available)"]
    CondCopy -- "Yes" --> ConcurrencyCheck{"Active Loan Exists?"}
    ConcurrencyCheck -- "Yes" --> ConflictError["Reject (Already Checked Out)"]
    ConcurrencyCheck -- "No" --> CalcDue["Calculate Due Date (Membership Loan Period)"]
    CalcDue --> AtomicTx["Execute Atomic State Updates"]
    AtomicTx --> InsertLoan["1. Insert Loan Record (Status: Active)"]
    InsertLoan --> UpdateCopy["2. Update BookCopy Status to 'Issued'"]
    UpdateCopy --> AuditHistory["3. Add CopyStatusHistory & InventoryTransaction"]
    AuditHistory --> IncMember["4. Increment Member TotalActiveLoans"]
    IncMember --> SaveDB[("Commit Transaction (SaveChangesAsync)")]
    SaveDB --> Success(["Complete (Print/Display Loan Slip)"])
```

### Pre-Condition Eligibility Rules
Before any physical copy is checked out:
1. **Patron Standing**:
   - `Member.Status` must equal `Active` (not `Inactive`, `Suspended`, `Expired`, `Blacklisted`).
   - `Member.MembershipExpiryDate >= DateTime.UtcNow`.
   - `Member.OverdueLoansCount == 0` (patron has zero overdue unreturned items).
   - `Member.OutstandingFineBalance <= MembershipType.MaxFineThreshold`.
   - `Member.TotalActiveLoans < MembershipType.MaxSimultaneousLoans`.
2. **Item Availability**:
   - `BookCopy.IsDeleted == false` and `BookCopy.IsActive == true`.
   - `BookCopy.Status == "Available"`.
   - Concurrency safety check confirms no active loan exists for this `BookCopyId`.

---

## 2. Book Checkin / Return Workflow

```mermaid
flowchart TD
    RStart(["Scan Item Barcode"]) --> FindLoan["Lookup Active/Overdue Loan"]
    FindLoan --> LoanFound{"Loan Found?"}
    LoanFound -- "No" --> ErrNotFound["Error: No Active Loan Found"]
    LoanFound -- "Yes" --> Inspect["Staff Inspects Physical Condition"]
    Inspect --> CondCheck{"Condition Damaged?"}
    CondCheck -- "Yes" --> FlagDamage["Set Damaged Flag & Assess Fee"]
    CondCheck -- "No" --> GoodCondition["Condition: Good / Available"]
    FlagDamage --> AtomicReturn["Execute Atomic Return Transition"]
    GoodCondition --> AtomicReturn
    AtomicReturn --> MarkReturned["1. Loan.Status = 'Returned', ReturnDateUtc = UtcNow"]
    MarkReturned --> CreateInspection["2. Insert ReturnInspection Record"]
    CreateInspection --> UpdateCopyStatus["3. BookCopy.Status = (Damaged ? 'Damaged' : 'Available')"]
    UpdateCopyStatus --> DecMember["4. Decrement Member.TotalActiveLoans (& OverdueLoansCount if late)"]
    DecMember --> AssessFee["5. If Fee > 0, Add to Member.OutstandingFineBalance"]
    AssessFee --> SaveReturn[("Commit Transaction")]
    SaveReturn --> RDone(["Return Complete"])
```

### Damaged Item Return Handling
When a book is returned damaged or with missing pages:
1. Staff selects `ConditionOnReturn = "Damaged"` or checks `DamageNoted = true`.
2. Staff enters optional damage assessment fee (e.g. \$15.00).
3. System marks `BookCopy.Status = "Damaged"`.
4. System logs a `CopyStatusHistory` indicating damage and an `InventoryTransaction` of type `ConditionChange`.
5. Member's `OutstandingFineBalance` is immediately charged with the damage fee.

---

## 3. Book Renewal Workflow

```mermaid
flowchart TD
    RenewStart(["Patron Requests Extension"]) --> LookupLoan["Find Loan (by ID or Barcode)"]
    LookupLoan --> ActiveCheck{"Loan Active or Overdue?"}
    ActiveCheck -- "No" --> RejectReturned["Reject: Already Returned"]
    ActiveCheck -- "Yes" --> CapCheck{"RenewalCount < MaxRenewalCount?"}
    CapCheck -- "No" --> RejectCap["Reject: Max Renewals Exceeded"]
    CapCheck -- "Yes" --> MemberCheck{"Member Standing Valid?"}
    MemberCheck -- "No" --> RejectStanding["Reject: Membership Inactive or Expired"]
    MemberCheck -- "Yes" --> CalcNewDate["Calculate New Due Date"]
    CalcNewDate --> AddRenewal["1. Insert LoanRenewal Audit Record"]
    AddRenewal --> UpdateLoan["2. Increment RenewalCount, Update DueDateUtc"]
    UpdateLoan --> OverdueRestore["3. If Overdue, Restore Loan.Status to 'Active'"]
    OverdueRestore --> CommitRenew[("Commit Changes")]
    CommitRenew --> RenewSuccess(["Renewal Success"])
```

### Renewal Policy Rules
1. **Renewal Limit**: Cannot exceed `MembershipType.MaxRenewalCount` (default: 2 extensions).
2. **Membership Expiry**: Cannot renew if patron membership has expired.
3. **Calculation**: Extends due date by `MembershipType.LoanPeriodDays` from previous due date (or from current timestamp if already overdue).
