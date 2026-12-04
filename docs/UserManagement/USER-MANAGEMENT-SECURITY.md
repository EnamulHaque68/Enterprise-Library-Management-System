# User Management Security Architecture

## 1. Threat Modeling & Mitigation Matrix

| Threat Category | Potential Vector | Mitigation Strategy |
| :--- | :--- | :--- |
| **Privilege Escalation** | Tenant admin attempts to assign `SuperAdmin` role | `UserService` and `RoleService` verify `role.Scope != "Platform"` unless caller is SuperAdmin. |
| **Cross-Tenant Breach** | Malicious request manipulates `roleId` from another tenant | Query verifies `role.TenantId == tenantContext.TenantId` or is a shared system role. |
| **Brute Force Onboarding**| Attackers guess invitation tokens | Tokens generated using 32 bytes of cryptographic entropy ($2^{256}$ search space). |
| **Account Lockout Evading**| Repeated login attempts to guess password | Failed attempts tracked in `AccessFailedCount`; lockout enforced after 5 failures for 15 minutes. |
| **Admin Self-Deactivation** | Admin inadvertently disables own account | Explicit validation blocks self-status modification (`User.CannotDeactivateSelf`). |
| **Replay Attacks** | Re-using consumed invitation token | `UserInvitation.IsAccepted` validated atomically; tokens are strictly single-use. |

---

## 2. Cryptographic Standards

- **Password Hashing**: ASP.NET Core `PasswordHasher<User>` utilizing PBKDF2 with HMAC-SHA256, 100,000 iterations, and unique 128-bit per-user salt.
- **Invitation Tokens**: `RandomNumberGenerator.GetBytes(32)` converted to 64-character hexadecimal format.
- **Access Tokens**: JWT signed with HMAC-SHA256 using 256-bit secret key, verified on every request.

---

## 3. Defense-in-Depth Principle

Security checks occur at multiple layers:
1. **Network / Host**: Security headers (HSTS, CSP, X-Frame-Options, CORS).
2. **API Endpoint**: `[Authorize]` and `[HasPermission("...")]`.
3. **Application / Service**: Tenant ownership verification and business invariant enforcement.
4. **Data Access (EF Core)**: Global query filters on `TenantId` and `IsDeleted`.
