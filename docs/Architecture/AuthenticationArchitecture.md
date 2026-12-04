# Authentication & Identity Architecture

## 1. Identity Architecture & Token Strategy

The LMS security boundary enforces multi-tenant authentication powered by ASP.NET Core Identity with JWT bearer tokens and rotating refresh tokens.

```
[ User Login Request ]
         │
         ▼
[ Tenant Resolution ] ──► Derives active TenantId from subdomain/host
         │
         ▼
[ Identity Verification ]
   ├── Query identity.Users WHERE NormalizedEmail = @email AND TenantId = @tenantId
   ├── Verify PasswordHash using adaptive PBKDF2 / Argon2 algorithm
   └── Check LockoutEndUtc (if locked -> HTTP 429)
         │
         ▼
[ Token Issuance ]
   ├── Generate Access Token (JWT, 30-min lifetime, signed with HMAC-SHA256)
   │     Claims: sub (UserId), tenant_id, email, branch_id, permissions (string array)
   └── Generate Refresh Token (Cryptographically secure random string, 7-day lifetime)
         │
         ▼
[ Persist Refresh Token Family in identity.RefreshTokens ]
```

---

## 2. Refresh Token Rotation & Family Revocation

To prevent replay attacks:
1. When `/api/v1/auth/refresh-token` is invoked with a valid refresh token, the server **revokes the old token** and issues a brand-new token pair.
2. **Replay Detection**: If a previously revoked refresh token is submitted again, the server detects a potential token compromise and immediately **revokes the entire token family** for that user, terminating all active sessions.

---

## 3. Account Defense & Lockout Policy

- **Threshold**: 5 consecutive failed login attempts within a 10-minute sliding window.
- **Lockout Duration**: 15 minutes temporary lockout.
- **Notification**: Automated security alert email sent to the user notifying them of repeated failed attempts.
- **Reset**: Successful authentication resets the `AccessFailedCount` to 0.
