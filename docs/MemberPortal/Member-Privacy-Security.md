# Member Privacy & Security

## 1. Multi-Tenant Patron Data Isolation
Patron data within the LMS represents highly sensitive Personal Identifiable Information (PII) including physical addresses, phone numbers, loan histories, and financial balances. Multi-tenant security is enforced at multiple defense-in-depth levels:

1. **Database Schema & Global Filters**: Every `Member`, `Loan`, `Reservation`, `FineCharge`, and `Payment` entity inherits from `BaseTenantEntity` containing an immutable `TenantId`.
2. **Entity Framework Global Query Filters**: All queries automatically append `WHERE TenantId = @CurrentTenantId` unless explicitly bypassed by system administrative workers.
3. **Save-Time Tenant Validation**: During `SaveChangesAsync`, the EF Core change tracker verifies that no entity assigned to Tenant A can be persisted or modified while running under Tenant B's context.

---

## 2. Server-Side Ownership Enforcement (Anti-IDOR)
Insecure Direct Object Reference (IDOR) attacks are completely eliminated by design:
- Patrons cannot supply a `memberId` parameter in API calls. The server resolves the patron record exclusively from the cryptographically verified `ICurrentUser.UserId` claim in the Bearer JWT token.
- Before performing any state mutation (renewing a loan, cancelling a reservation, viewing a receipt), the system queries the target entity and asserts that `entity.MemberId == currentPatron.Id`.
- Violations trigger an immediate HTTP `403 Forbidden` response and write an audit security event to observability logs.

---

## 3. Data Protection & Privacy Compliance (GDPR / FERPA)
- **Controlled Contact Updates**: Patrons can only update their personal phone number and residential address. Identity and academic records remain managed by registrar systems.
- **Audit Trails**: All status changes, renewals, and financial waivers record the acting principal's User ID and UTC timestamp.
- **Password Security**: Passwords are never stored in plaintext or reversible encryption; they are protected by ASP.NET Core Identity's PBKDF2 with HMAC-SHA256 and salted hashes.
