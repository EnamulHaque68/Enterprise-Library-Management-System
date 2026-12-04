# Testing Architecture & Quality Strategy

## 1. Five-Tier Testing Pyramid

The LMS test strategy enforces a comprehensive quality pyramid to verify domain invariants, concurrency, tenant isolation, and UI accessibility:

```
                  / \
                 / E2E \              (Cypress / Playwright User Journeys)
                /-------\
               / Security\            (Cross-Tenant Penetration, AuthZ, IDOR)
              /-----------\
             / Integration \          (SQL Server, EF Core, Concurrency Locks)
            /---------------\
           /   Unit Tests    \        (Domain Rules, Fine Formulas, Result<T>)
          /-------------------\
         /  Architecture Tests \      (NetArchTest: Clean Architecture & Boundaries)
        +-----------------------+
```

---

## 2. Test Suite Responsibilities & Frameworks

### 2.1 Architecture Tests (`LMS.ArchitectureTests`)
- **Tool**: `NetArchTest.Rules`
- **Scope**: Asserts that Domain projects have zero external dependencies; asserts that no module references another module's internal implementation classes; asserts that CQRS naming conventions are strictly observed.

### 2.2 Unit Tests (`LMS.UnitTests`)
- **Tool**: `xUnit`, `FluentAssertions`, `NSubstitute`
- **Scope**:
  - Fine calculation formulas (grace period, daily rate, max cap).
  - Due date calculations with holiday exclusions.
  - Member borrowing eligibility rules.
  - `Result<T>` and `Error` handling.
  - Reservation FIFO priority logic.

### 2.3 Integration Tests (`LMS.IntegrationTests`)
- **Tool**: `xUnit`, `Testcontainers` (Microsoft SQL Server container)
- **Scope**:
  - Real database constraints, unique filtered indexes, foreign key enforcement.
  - EF Core Global Query Filter verification.
  - **Multi-Threaded Concurrency Test**: Spawns 10 parallel threads executing `IssueBookCommand` on the same copy. Asserts exactly 1 succeeds and 9 fail with concurrency errors.

### 2.4 Security Tests (`LMS.SecurityTests`)
- **Scope**:
  - Cross-Tenant Penetration: User under Tenant A requests Tenant B resources -> asserts HTTP 404/403.
  - Privilege Escalation: Librarian attempts role assignment -> asserts HTTP 403.
  - Public OPAC Leakage: Asserts zero member fields are returned by OPAC endpoints.

### 2.5 End-to-End Tests (`LMS.EndToEndTests`)
- **Tool**: `Playwright`
- **Scope**: Automated browser user journeys from login, book search, desk checkout, return, to fine payment.
