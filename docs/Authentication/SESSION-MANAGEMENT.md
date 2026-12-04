# Session Management Specification

## 1. Stateless vs. Stateful Balancing

The LMS platform balances stateless high-throughput REST API performance with server-side session invalidation capabilities:

- **Access Tokens (Stateless)**: Cryptographically verified by the API gateway and controllers without database lookups.
- **Refresh Tokens (Stateful)**: Persisted in `identity.RefreshTokens` representing active user sessions.

---

## 2. Session Revocation Scenarios

| Action | API Endpoint | Behavior |
|---|---|---|
| **Single Session Logout** | `POST /api/v1/auth/logout` | Revokes the submitted refresh token (`IsRevoked = true, RevokedReason = 'Revoked by user logout'`). |
| **All Sessions Logout** | `POST /api/v1/auth/logout-all` | Revokes **all** active refresh tokens for the authenticated `UserId`. |
| **Password Reset** | `POST /api/v1/auth/reset-password` | Automatically revokes all existing refresh tokens upon successful password update. |
| **Password Change** | `POST /api/v1/auth/change-password` | Automatically revokes all other active sessions upon password change. |
| **Account Deactivation** | Admin deactivates user (`IsActive = false`) | All active refresh tokens revoked; future refresh requests blocked. |
| **Replay Attack Detection** | Attempt to use rotated token | Immediately revokes entire token family for that user. |

---

## 3. Access Token Invalidation Reality

Because JWT access tokens are stateless, an issued access token remains technically valid until its `exp` timestamp (maximum 30 minutes). 
- In high-security environments, critical write operations re-validate user active standing.
- Immediate revocation across all endpoints is achieved upon refresh token expiration or through Redis blacklist caching where required.
