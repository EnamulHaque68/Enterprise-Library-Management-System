# Password Reset Workflow

## 1. Secure Recovery Sequence

Self-service password recovery provides a cryptographically secure, enumeration-resistant reset mechanism:

```mermaid
sequenceDiagram
    autonumber
    actor User as Patron / Staff
    participant API as AuthController
    participant Auth as AuthService
    participant Hasher as PasswordHasherService
    participant Email as EmailService
    participant DB as LmsDbContext

    User->>API: POST /api/v1/auth/forgot-password { email }
    API->>Auth: ForgotPasswordAsync(request)
    Auth->>DB: Query User WHERE NormalizedEmail == @email
    
    opt User Exists & IsActive
        Auth->>Auth: Generate 32-byte Cryptographic Hex Token
        Auth->>DB: Set PasswordResetToken & ExpiresAtUtc (1 hour)
        Auth->>Email: SendPasswordResetEmailAsync(email, token)
    end
    
    Auth-->>API: true (Always returns success!)
    API-->>User: 200 OK ("If the account exists, a link has been dispatched.")

    User->>API: POST /api/v1/auth/reset-password { email, token, newPassword }
    API->>Auth: ResetPasswordAsync(request)
    Auth->>DB: Query User WHERE Email, Token, and ExpiresAtUtc > UtcNow
    
    alt Token Invalid or Expired
        Auth-->>API: false
        API-->>User: 400 Bad Request ("Token invalid or expired.")
    end

    Auth->>Hasher: ValidatePasswordPolicy(newPassword)
    Auth->>Hasher: HashPassword(newPassword)
    Auth->>DB: Update PasswordHash, Clear ResetToken, Set PasswordChangedAtUtc
    Auth->>DB: Revoke All Active RefreshTokens for User
    Auth-->>API: true
    API-->>User: 200 OK ("Password successfully updated. Please log in.")
```

---

## 2. Security Controls

1. **Anti-Enumeration Protection**: The `forgot-password` endpoint returns HTTP 200 OK with the exact same message regardless of whether the email address exists in the database.
2. **Single-Use Enactment**: The reset token is immediately cleared upon successful password modification.
3. **Short Expiration Window**: Tokens expire automatically after 60 minutes.
4. **Session Termination**: Every active refresh token for the user is revoked upon password reset, terminating sessions on all devices.
