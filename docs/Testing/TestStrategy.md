# Enterprise Testing Strategy

## 1. Test Pyramid & Automation Levels

To guarantee enterprise-grade stability, zero cross-tenant leakage, and infallible circulation operations, the testing strategy is structured across five layers:

```
          / \
         / E2E \           (End-to-End User Journey Tests)
        /-------\
       / Security\         (Cross-Tenant, AuthZ, Privilege Escalation)
      /-----------\
     / Integration \       (EF Core DB, CQRS Handlers, Concurrency)
    /---------------\
   /   Unit Tests    \     (Domain Invariants, Fines, Due Dates, Policies)
  /-------------------\
 /  Architecture Tests \   (ArchUnit / NetArchTest: Module Boundaries)
+-----------------------+
```

---

## 2. Testing Responsibilities by Category

### 2.1 Architecture Tests (`tests/ArchitectureTests`)
- Validates that modules do not reference internal implementation classes of other modules.
- Ensures domain entities do not depend on external frameworks.
- Enforces CQRS naming and project dependency rules using `NetArchTest.Rules`.

### 2.2 Unit Tests (`tests/UnitTests`)
- **Domain Business Rules**:
  - `BookCopy` state transitions (`Available` -> `Issued` -> `Available`).
  - Prohibition of issuing copies in `Lost`, `Damaged`, `Withdrawn` status.
  - Member borrowing eligibility (active membership, under loan limit, no blocking overdue balance).
  - Deterministic fine calculation: `DaysOverdue * DailyRate` with grace period and maximum cap.
  - Reservation priority and deterministic queue ordering.

### 2.3 Integration Tests (`tests/IntegrationTests`)
- Uses Testcontainers for Microsoft SQL Server or local SQL Server test instance.
- Validates EF Core entity configurations, foreign keys, unique filtered indexes, and optimistic locking tokens (`RowVersion`).
- **Concurrent Issue Test**: Simulates 10 concurrent requests to issue the same physical copy; asserts exactly 1 succeeds and 9 fail with concurrency/eligibility errors.

### 2.4 Security & Cross-Tenant Isolation Tests (`tests/SecurityTests`)
- **Tenant Isolation Verification**:
  - Sets up Tenant A and Tenant B.
  - Authenticates as Tenant A; attempts to read, issue, or delete Tenant B's books, members, and loans.
  - Asserts all queries return empty or 404/403, and no data is modified.
- **Privilege Escalation**: Verifies a Librarian cannot grant themselves Administrator roles or adjust fines without explicit permission.

### 2.5 End-to-End (E2E) Smoke Tests (`tests/EndToEndTests`)
- Validates complete user journeys from Angular UI through API to Database:
  - Register Member -> Catalog Book -> Register Copy -> Issue Copy -> Return Copy -> Pay Fine.

