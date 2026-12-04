# Authentication & Identity Architecture Blueprint

## 1. Architectural Strategy & Identity Boundary

Phase 07 establishes the comprehensive authentication foundation for the Enterprise Multi-Tenant Library Management System (LMS) SaaS platform. The system operates on an ASP.NET Core Identity foundation issuing short-lived JSON Web Tokens (JWT) for stateless API access and cryptographically secure rotating refresh tokens for persistent session continuity.

### Core Architectural Invariants

- **Stateless Compute**: ASP.NET Core 9 Web API host verifies cryptographically signed JWT access tokens statelessly without querying database tables on every incoming HTTP request.
- **Tenant-Bound Claims**: Every issued institutional token contains a cryptographically signed `tenant_id` claim derived strictly from server-side verified user memberships. Client-supplied headers are never trusted.
- **Cryptographic Password Security**: Passwords are never stored in plaintext or reversible formats; all credentials are hashed using PBKDF2 with HMAC-SHA256, 100,000 iterations, and unique cryptographic salts via ASP.NET Core Identity `PasswordHasher<T>`.
- **Sliding Refresh Token Rotation**: Refresh tokens are single-use; each successful rotation revokes the previous token and issues a brand-new token pair.
- **Replay Attack Invalidation**: Presenting a previously rotated or revoked refresh token triggers automatic family revocation, terminating all active sessions for that user.
- **Dual-Scope Authentication**: Platform Super Admins authenticate globally (`TenantId == null`) with separate platform privileges, while institutional users authenticate strictly within their tenant partition.

---

## 2. Authentication Topology

```
                  ┌───────────────────────────────────────────────┐
                  │                 Clients / UI                  │
                  │ (Platform Admin, Institution Admin, OPAC...) │
                  └───────────────────────┬───────────────────────┘
                                          │ POST /api/v1/auth/login
                                          ▼
                  ┌───────────────────────────────────────────────┐
                  │          SecurityHeadersMiddleware            │
                  │   (HSTS, CSP, X-Frame-Options, No-Sniff)      │
                  └───────────────────────┬───────────────────────┘
                                          │
                                          ▼
                  ┌───────────────────────────────────────────────┐
                  │          TenantResolutionMiddleware           │
                  │   (Identifies Target Tenant from Subdomain)   │
                  └───────────────────────┬───────────────────────┘
                                          │
                                          ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│                           ASP.NET Core Web API Host                             │
│                                                                                 │
│   ┌─────────────────────────────────────────────────────────────────────────┐   │
│   │                        AuthController.Login                             │   │
│   │  - Normalizes Username/Email to uppercase                               │   │
│   │  - Enforces Account Lockout threshold (5 failed attempts -> 15 min)     │   │
│   │  - Verifies Password Hash via IPasswordHasherService                    │   │
│   │  - Checks Tenant Status via ITenantStore (Rejects Suspended / Inactive) │   │
│   └────────────────────────────────────┬────────────────────────────────────┘   │
│                                        │                                        │
│                                        ▼                                        │
│   ┌─────────────────────────────────────────────────────────────────────────┐   │
│   │                        Token Issuance Engine                            │   │
│   │  - Generates JWT Access Token (15-30 min expiry, HMAC-SHA256)           │   │
│   │  - Generates Cryptographic Refresh Token (64 random bytes, 7 days)      │   │
│   │  - Persists Refresh Token in identity.RefreshTokens                     │   │
│   └────────────────────────────────────┬────────────────────────────────────┘   │
└────────────────────────────────────────┼────────────────────────────────────────┘
                                         │ Connection Pool
                                         ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│                     Microsoft SQL Server (Shared Database)                      │
│                                                                                 │
│   ┌───────────────────────────────────┐ ┌───────────────────────────────────┐   │
│   │          identity.Users           │ │       identity.RefreshTokens      │   │
│   │ (TenantId, PassHash, LockoutEnd)  │ │ (UserId, Token, Expires, Revoked) │   │
│   └───────────────────────────────────┘ └───────────────────────────────────┘   │
│   ┌───────────────────────────────────┐ ┌───────────────────────────────────┐   │
│   │          identity.Roles           │ │     identity.RolePermissions      │   │
│   │   (TenantId, Name, Normalized)    │ │        (RoleId, PermissionId)     │   │
│   └───────────────────────────────────┘ └───────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────────┘
```
