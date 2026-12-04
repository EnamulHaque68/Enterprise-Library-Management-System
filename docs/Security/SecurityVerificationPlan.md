# Security Verification & Automated Audit Plan

## 1. Automated Security Verification Suites

To guarantee that security rules cannot be regressed during future development phases, an automated security verification suite is designed:

### 1.1 Cross-Tenant Penetration Suite (`LMS.SecurityTests.CrossTenant`)
- **Test Scenarios**:
  - `TenantA_Cannot_Read_TenantB_Books()`: Authenticates as Tenant A, queries `GET /api/v1/books/{tenantB_BookId}` -> asserts HTTP 404 Not Found.
  - `TenantA_Cannot_Issue_TenantB_Copy()`: Submits issue command referencing Tenant B copy -> asserts HTTP 400 / 404.
  - `TenantA_Cannot_Access_TenantB_Member()`: Attempts member card lookup across tenants -> asserts HTTP 404 Not Found.

### 1.2 Privilege Escalation Suite (`LMS.SecurityTests.PrivilegeEscalation`)
- **Test Scenarios**:
  - `Librarian_Cannot_Assign_Administrator_Role()` -> asserts HTTP 403 Forbidden.
  - `Librarian_Without_Permission_Cannot_Waive_Fine()` -> asserts HTTP 403 Forbidden.

### 1.3 Public OPAC Privacy Suite (`LMS.SecurityTests.OpacPrivacy`)
- **Test Scenarios**:
  - `Opac_Catalog_Search_Excludes_Member_Data()` -> Inspects serialized JSON payload, asserting that fields `MemberId`, `BorrowerName`, `LoanId`, and `Email` are completely absent.
