# Enterprise Security Threat Model & Defense Strategy

## 1. Scope & Methodology

This security threat model evaluates the LMS application attack surface using the **STRIDE** methodology (Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege).

---

## 2. Comprehensive Threat Evaluation Matrix

| Threat ID | STRIDE Category | Target Asset | Attack Scenario | Likelihood | Impact | Severity | Primary Mitigation |
| :--- | :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| **SEC-T01** | Information Disclosure | Tenant Data | Tenant A attempts to read Tenant B's member directory or loans via URL IDOR manipulation | Medium | Critical | **High** | EF Core Global Query Filter automatically injects `WHERE TenantId = @currentTenantId`. Client TenantId input is strictly ignored. |
| **SEC-T02** | Elevation of Privilege | Staff Accounts | Librarian assigns themselves the `Platform Super Admin` role | Low | Critical | **High** | Server-side role hierarchy verification prevents assigning roles above user's rank (BR-019). |
| **SEC-T03** | Tampering | Circulation Data | Concurrent desk checkout creates duplicate active loans on one physical copy | Medium | High | **High** | Optimistic concurrency tokens (`RowVersion`) on `BookCopy` + filtered unique index `WHERE Status IN ('Active', 'Overdue')`. |
| **SEC-T04** | Repudiation | Financial Ledger | Cashier collects fine payment and subsequently deletes the transaction record | Low | High | **High** | Financial payments are append-only. Hard-deletion is prohibited by EF Core interceptor; adjustments require reason and create immutable audit logs. |
| **SEC-T05** | Information Disclosure | OPAC Catalog | Public visitor queries public OPAC to scrape patron borrowing history | Medium | Critical | **High** | OPAC endpoints query dedicated read model projecting only bibliographic and copy count metadata. Zero member fields exposed. |
| **SEC-T06** | Denial of Service | Auth API | Attacker brute-forces passwords using high-volume dictionary attacks | High | Medium | **Medium** | Rate limiting (5 attempts/min) + temporary account lockout after 5 consecutive failures. |
| **SEC-T07** | Spoofing | JWT Access Token | Stolen refresh token replayed to generate new access tokens | Low | High | **High** | Refresh token rotation with family revocation: reusing a revoked token immediately invalidates all active sessions for that user. |
| **SEC-T08** | Tampering | Digital Resources | Malicious user uploads executable payload disguised as a book cover | Medium | Critical | **High** | Strict MIME-type inspection, extension whitelisting, file size limits, and storage in non-executable paths. |
