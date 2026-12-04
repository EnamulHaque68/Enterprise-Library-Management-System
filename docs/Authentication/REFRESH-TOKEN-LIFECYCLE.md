# Refresh Token Lifecycle & Rotation Strategy

## 1. Generation & Storage

Refresh tokens grant long-lived authentication persistence without sacrificing access token security.

- **Generation**: Created via `RandomNumberGenerator.GetBytes(64)` and Base64 encoded, yielding a high-entropy 88-character cryptographic token.
- **Lifetime**: 7 days (`Jwt:RefreshTokenExpirationDays`).
- **Storage**: Persisted in `identity.RefreshTokens` with associations to `UserId`, `TenantId`, `ExpiresAtUtc`, `CreatedByIp`, and revocation metadata.

---

## 2. Sliding Rotation Mechanism

Whenever a client calls `POST /api/v1/auth/refresh`:
1. The server checks the submitted token in `identity.RefreshTokens`.
2. If the token is valid, active, and unexpired:
   - The token is marked **Revoked**:
     ```csharp
     existingToken.IsRevoked = true;
     existingToken.RevokedAtUtc = DateTime.UtcNow;
     existingToken.RevokedReason = "Replaced by token rotation";
     ```
   - A brand new refresh token is generated and persisted.
   - `existingToken.ReplacedByToken` is linked to the new token string, forming an auditable rotation lineage.
   - A fresh 30-minute JWT access token is issued alongside the new refresh token.

---

## 3. Replay Attack & Token Reuse Detection

If an attacker intercepts a refresh token and attempts to redeem it *after* the legitimate client has already rotated it, the server detects that `existingToken.IsRevoked == true`.

### Automatic Family Revocation:
To protect the compromised account:
1. The server raises a high-severity security alert in the audit log.
2. The server queries all active refresh tokens associated with that `UserId`.
3. Every active token is immediately revoked with reason `"Revoked due to token family reuse detection"`.
4. The endpoint returns HTTP 401 Unauthorized (`"Compromised or already rotated refresh token. All sessions revoked."`).
5. All devices associated with that user are immediately logged out, forcing re-authentication.
