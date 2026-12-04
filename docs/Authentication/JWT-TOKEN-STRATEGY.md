# JWT Access Token Strategy

## 1. Specification & Claims

JSON Web Tokens (JWT) provide stateless, tamper-proof authentication claims for all protected endpoints across the LMS API.

### Standard Configuration

| Property | Default Value | Configuration Source |
|---|---|---|
| **Signing Algorithm** | `HMAC-SHA256` (`HS256`) | Server internal cryptographic standard |
| **Issuer (`iss`)** | `LMS.EnterprisePlatform` | `Jwt:Issuer` |
| **Audience (`aud`)** | `LMS.EnterprisePlatform.Client` | `Jwt:Audience` |
| **Lifetime (`exp`)** | 30 minutes | `Jwt:AccessTokenExpirationMinutes` |
| **Clock Skew** | 1 minute | Server token validation parameters |

---

## 2. Token Claim Structure

A decoded JWT access token presents the following payload:

```json
{
  "sub": "b2f6b8c9-4a90-410a-b30a-245c11d2e132",
  "nameid": "b2f6b8c9-4a90-410a-b30a-245c11d2e132",
  "email": "sarah.connor@cambridge.edu",
  "unique_name": "sconnor",
  "name": "sconnor",
  "tenant_id": "90000000-0000-0000-0000-000000000001",
  "branch_id": "80000000-0000-0000-0000-000000000001",
  "role": ["Librarian", "Cataloger"],
  "permission": [
    "Catalog.View",
    "Catalog.Manage",
    "Inventory.View",
    "Inventory.Manage",
    "Circulation.Issue",
    "Circulation.Return"
  ],
  "jti": "68ef20f4-5262-4217-ba50-0bf09d846051",
  "nbf": 1772100000,
  "exp": 1772101800,
  "iss": "LMS.EnterprisePlatform",
  "aud": "LMS.EnterprisePlatform.Client"
}
```

---

## 3. Server-Side Claim Protection

1. **Client Header Disregard**: For authenticated endpoints, the server derives `tenant_id` exclusively from the cryptographically verified JWT claim. Client-supplied `X-Tenant-Id` headers are completely ignored.
2. **Signature Verification**: Any modification of payload data (e.g., tampering with `tenant_id` or appending admin `permission` claims) invalidates the HMAC-SHA256 signature, causing `JwtBearerHandler` to reject the request with HTTP 401 Unauthorized immediately.
