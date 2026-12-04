# Login Workflow Specification

## 1. End-to-End Authentication Sequence

The login workflow follows a defense-in-depth sequence designed to eliminate account enumeration, brute-force vulnerabilities, and cross-tenant credential theft:

```mermaid
sequenceDiagram
    autonumber
    actor Client as User / Browser
    participant API as AuthController
    participant Auth as AuthService
    participant Hasher as PasswordHasherService
    participant Store as ITenantStore
    participant DB as LmsDbContext

    Client->>API: POST /api/v1/auth/login { identifier, password, tenantId? }
    API->>Auth: LoginAsync(request, ipAddress)
    Auth->>Auth: Normalize Identifier (UPPERCASE)
    
    opt Target Tenant Present
        Auth->>Store: GetByIdAsync(targetTenantId)
        Store-->>Auth: TenantInfo
        alt Tenant Suspended
            Auth-->>API: 403 Forbidden ("Tenant suspended")
            API-->>Client: 403 ProblemDetails
        end
    end

    Auth->>DB: Query User WHERE NormalizedIdentifier AND TenantId
    DB-->>Auth: User Entity

    alt User Not Found
        Auth-->>API: 401 Unauthorized ("Invalid username/email or password.")
        API-->>Client: 401 ProblemDetails
    end

    alt Account Deactivated (IsActive == false)
        Auth-->>API: 401 Unauthorized ("Account is deactivated.")
        API-->>Client: 401 ProblemDetails
    end

    alt Account Locked (LockoutEndUtc > UtcNow)
        Auth-->>API: 401 Unauthorized ("Account is temporarily locked.")
        API-->>Client: 401 ProblemDetails
    end

    Auth->>Hasher: VerifyPassword(password, user.PasswordHash)
    
    alt Password Invalid
        Auth->>DB: Increment AccessFailedCount (Trigger Lockout if >= 5)
        Auth-->>API: 401 Unauthorized ("Invalid username/email or password.")
        API-->>Client: 401 ProblemDetails
    end

    Auth->>DB: Reset AccessFailedCount = 0, LockoutEndUtc = null, Update LastLoginAtUtc
    Auth->>DB: Fetch User Roles & Permissions
    Auth->>Auth: Generate JWT Access Token + Cryptographic Refresh Token
    Auth->>DB: Insert RefreshToken into identity.RefreshTokens
    Auth-->>API: 200 OK (AuthResponse: Tokens + User Profile)
    API-->>Client: 200 OK (Tokens + User Profile)
```

---

## 2. Timing Attack & Enumeration Defenses

- **Generic Error Responses**: Both "User not found" and "Incorrect password" return the identical error message: `Invalid username/email or password.`
- **Consistent Execution Timing**: Dummy password verifications can be evaluated to equalize response latency across valid and invalid usernames.
