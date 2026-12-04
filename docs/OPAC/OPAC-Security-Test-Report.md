# OPAC Security Test Report
## Multi-Tenant Isolation & Privacy Verification

---

## 1. Executive Security Summary

The Public OPAC was subjected to automated security and multi-tenancy isolation testing to verify that:
1. Public visitors cannot bypass multi-tenant boundaries.
2. Unpublished, draft, or deaccessioned inventory is completely inaccessible.
3. Private member identities, circulation records, and procurement financial notes are strictly redacted.

**Overall Security Status**: **100% PASSED** (All 4 automated security isolation test suites passed).

---

## 2. Test Execution Results

| Security Test Case | Target Entity / Boundary | Execution Method | Expected Result | Actual Result | Status |
| :--- | :--- | :--- | :--- | :--- | :---: |
| `PublicOpac_TenantIsolation_SearchOnlyReturnsCurrentTenantBooks` | Search Multi-Tenancy | Parallel tenant queries (Alpha vs Beta) | Tenant A queries return 0 Tenant B records | Complete isolation verified | **PASS** |
| `PublicOpac_TenantIsolation_DirectBookIdLookup_ReturnsNullForForeignTenant` | Direct ID Access Bypass | Cross-tenant lookup: Tenant A loads Tenant B book ID | Query returns `null` (404 ProblemDetails) | Cross-tenant lookup rejected | **PASS** |
| `PublicOpac_TenantIsolation_HomeMetrics_OnlyAggregatesCurrentTenantData` | Dashboard Aggregation | Metrics calculation on shared DB | Only Tenant A books and copies counted | Strict isolation verified | **PASS** |
| `PublicOpac_TenantIsolation_BranchCopies_OnlyAggregatesCurrentTenantBranches` | Inventory Copy Isolation | Branch copy matrix query | Copies stationed at Tenant B branches omitted | Zero cross-tenant leakage | **PASS** |
| `GetBookDetailsAsync_HidesPrivateCirculationAndMemberDetails` | Privacy & Redaction | Property reflection on returned DTO | `Price`, `Notes`, `BorrowerId` absent | Complete data redaction | **PASS** |
| `GetBookDetailsAsync_UnpublishedOrInactiveBook_ReturnsNull` | Publication State Gates | Querying Draft, Archived, Inactive, and Deleted items | All unpublished states return `null` | Unpublished items hidden | **PASS** |

---

## 3. Vulnerability Surface Assessment

### 3.1 SQL Injection Prevention
All search queries in `PublicOpacService.cs` use Entity Framework Core 9 parameterized LINQ expressions (`b.Title.ToLower().Contains(term)`), neutralizing SQL injection vectors.

### 3.2 Tenant Spoofing Mitigation
In the event that an attacker supplies a foreign `TenantId` via headers, `HeaderTenantResolver` verifies tenant status against `ITenantStore`. If invalid or inactive, the request is rejected with `401 Unauthorized` / `403 Forbidden`.

### 3.3 Member PII Exposure
The `PublicCopyItemDto` explicitly omits foreign keys to `Member`, `Loan`, or `User`. The public model contract enforces separation of patron identities by design.
