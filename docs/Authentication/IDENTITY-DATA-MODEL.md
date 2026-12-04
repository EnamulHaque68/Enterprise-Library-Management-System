# Identity Data Model Specification

## 1. Relational Identity Schema

All identity data entities reside under the dedicated `identity` relational schema in the shared database.

```
┌────────────────────────────────────────────────────────────────────────────────┐
│                                 identity.Users                                 │
├────────────────────────────────┬───────────────────────┬───────────────────────┤
│ Column                         │ Type                  │ Constraints           │
├────────────────────────────────┼───────────────────────┼───────────────────────┤
│ Id                             │ UNIQUEIDENTIFIER      │ PK, NOT NULL          │
│ TenantId                       │ UNIQUEIDENTIFIER      │ NULL (SuperAdmin)     │
│ BranchId                       │ UNIQUEIDENTIFIER      │ NULL                  │
│ Username                       │ NVARCHAR(100)         │ NOT NULL              │
│ NormalizedUsername             │ NVARCHAR(100)         │ NOT NULL, INDEXED     │
│ Email                          │ NVARCHAR(256)         │ NOT NULL              │
│ NormalizedEmail                │ NVARCHAR(256)         │ NOT NULL, INDEXED     │
│ PasswordHash                   │ NVARCHAR(500)         │ NOT NULL              │
│ FirstName                      │ NVARCHAR(100)         │ NOT NULL              │
│ LastName                       │ NVARCHAR(100)         │ NOT NULL              │
│ PhoneNumber                    │ NVARCHAR(50)          │ NULL                  │
│ IsActive                       │ BIT                   │ NOT NULL (Default 1)  │
│ EmailConfirmed                 │ BIT                   │ NOT NULL (Default 0)  │
│ AccessFailedCount              │ INT                   │ NOT NULL (Default 0)  │
│ LockoutEnabled                 │ BIT                   │ NOT NULL (Default 1)  │
│ LockoutEndUtc                  │ DATETIME2             │ NULL                  │
│ LastLoginAtUtc                 │ DATETIME2             │ NULL                  │
│ PasswordChangedAtUtc           │ DATETIME2             │ NULL                  │
│ PasswordResetToken             │ NVARCHAR(256)         │ NULL, INDEXED         │
│ PasswordResetTokenExpiresAtUtc │ DATETIME2             │ NULL                  │
│ EmailVerificationToken         │ NVARCHAR(256)         │ NULL, INDEXED         │
│ EmailVerificationTokenExpires  │ DATETIME2             │ NULL                  │
│ CreatedAtUtc / LastModified    │ DATETIME2             │ Audit tracking        │
│ IsDeleted                      │ BIT                   │ Soft delete           │
└────────────────────────────────┴───────────────────────┴───────────────────────┘
                                         │ 1
                                         │
                                         ▼ *
┌────────────────────────────────────────────────────────────────────────────────┐
│                             identity.RefreshTokens                             │
├────────────────────────────────┬───────────────────────┬───────────────────────┤
│ Column                         │ Type                  │ Constraints           │
├────────────────────────────────┼───────────────────────┼───────────────────────┤
│ Id                             │ UNIQUEIDENTIFIER      │ PK, NOT NULL          │
│ TenantId                       │ UNIQUEIDENTIFIER      │ NULL                  │
│ UserId                         │ UNIQUEIDENTIFIER      │ FK -> Users(Id)       │
│ Token                          │ NVARCHAR(500)         │ NOT NULL, UNIQUE      │
│ ExpiresAtUtc                   │ DATETIME2             │ NOT NULL              │
│ IsRevoked                      │ BIT                   │ NOT NULL (Default 0)  │
│ RevokedAtUtc                   │ DATETIME2             │ NULL                  │
│ RevokedReason                  │ NVARCHAR(256)         │ NULL                  │
│ ReplacedByToken                │ NVARCHAR(500)         │ NULL                  │
│ CreatedByIp                    │ NVARCHAR(50)          │ NULL                  │
└────────────────────────────────┴───────────────────────┴───────────────────────┘
```

---

## 2. Uniqueness & Scope Rules

1. **Email & Username Uniqueness**:
   - Institutional users have unique emails/usernames within their specific institutional tenant:
     ```sql
     CREATE UNIQUE INDEX [UX_Users_Tenant_NormalizedEmail] 
     ON [identity].[Users] ([TenantId], [NormalizedEmail]) 
     WHERE [IsDeleted] = 0;
     ```
   - SuperAdmin accounts have `TenantId IS NULL`.
2. **Refresh Token Isolation**:
   - Refresh tokens are indexed by `Token` and `UserId`. Tokens cannot be reused across users or tenants.
