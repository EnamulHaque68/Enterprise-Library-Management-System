# User & Identity Domain Model

## 1. Domain Entities & Schema

The identity subsystem is mapped under the dedicated `identity` relational schema in SQL Server, configured through EF Core 9 in `BuildingBlocks.Infrastructure/Data/Configurations/IdentityConfigurations.cs`.

```
           +--------------------+
           |      Tenant        |
           +--------------------+
                     |
         +-----------+-----------+
         | 1                     | 1
         v *                     v *
+-----------------+     +-----------------+
|      User       |     |      Role       |
+-----------------+     +-----------------+
         | 1                     | 1
         v *                     v *
+-----------------+     +-----------------+
|    UserRole     |     | RolePermission  |
+-----------------+     +-----------------+
                                 | *
                                 v 1
                        +-----------------+
                        |   Permission    |
                        +-----------------+
```

---

## 2. Entity Definitions

### 2.1 User (`User.cs`)
Inherits from `BaseEntity`.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid?` | Yes | Tenant isolation identifier (null for Platform SuperAdmin). |
| `BranchId` | `Guid?` | Yes | Optional physical branch assignment. |
| `Username` | `string(100)` | No | Unique login username within the tenant. |
| `NormalizedUsername`| `string(100)` | No | Upper-case invariant normalized username for indexing. |
| `Email` | `string(256)` | No | User email address. |
| `NormalizedEmail` | `string(256)` | No | Upper-case invariant normalized email for indexing. |
| `PasswordHash` | `string(500)` | No | PBKDF2/Identity hashed password. |
| `FirstName` | `string(100)` | No | Given name. |
| `LastName` | `string(100)` | No | Family name. |
| `PhoneNumber` | `string(50)` | Yes | Contact phone number. |
| `IsActive` | `bool` | No | Operational status (default `true`). |
| `EmailConfirmed` | `bool` | No | Email verification flag. |
| `AccessFailedCount`| `int` | No | Failed login counter for lockout enforcement. |
| `LockoutEnabled` | `bool` | No | Whether account is subject to lockout policy. |
| `LockoutEndUtc` | `DateTime?` | Yes | UTC timestamp until which account is locked. |
| `LastLoginAtUtc` | `DateTime?` | Yes | Timestamp of most recent successful login. |
| `PasswordResetToken`| `string(256)`| Yes | Single-use password reset token. |
| `CreatedAtUtc` | `DateTime` | No | UTC creation timestamp. |
| `IsDeleted` | `bool` | No | Soft deletion flag. |

### 2.2 Role (`Role.cs`)
Inherits from `BaseEntity`.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid?` | Yes | Null for platform/system roles; Guid for custom tenant roles. |
| `Name` | `string(100)` | No | Display name of the role. |
| `NormalizedName` | `string(100)` | No | Upper-case invariant normalized name. |
| `Description` | `string(500)` | Yes | Explanatory description. |
| `Scope` | `string(50)` | No | Target scope: `Platform`, `Tenant`, `Branch`. |
| `IsSystemRole` | `bool` | No | If true, protected against deletion/renaming. |
| `IsActive` | `bool` | No | Whether role is active for assignment. |

### 2.3 Permission (`Permission.cs`)
Inherits from `BaseEntity`.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `Code` | `string(100)` | No | Unique code formatted as `Module.Action` (e.g. `Users.View`). |
| `Name` | `string(150)` | No | Human-readable permission name. |
| `Module` | `string(100)` | No | Functional grouping (e.g. `Identity`, `Catalog`, `Finance`). |
| `Description` | `string(500)` | Yes | Purpose and privilege scope description. |

### 2.4 UserRole (`UserRole.cs`)
Composite join entity (`UserId`, `RoleId`).

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `UserId` | `Guid` | No | Foreign key to `User.Id`. |
| `RoleId` | `Guid` | No | Foreign key to `Role.Id`. |
| `TenantId` | `Guid?` | Yes | Denormalized tenant ID for tenant indexing. |

### 2.5 RolePermission (`RolePermission.cs`)
Composite join entity (`RoleId`, `PermissionId`).

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `RoleId` | `Guid` | No | Foreign key to `Role.Id`. |
| `PermissionId` | `Guid` | No | Foreign key to `Permission.Id`. |

### 2.6 UserInvitation (`UserInvitation.cs`)
Inherits from `BaseEntity`.

| Property | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `Guid` | No | Primary key. |
| `TenantId` | `Guid?` | Yes | Target tenant for the invited user. |
| `BranchId` | `Guid?` | Yes | Optional physical branch assignment. |
| `Email` | `string(256)` | No | Invitee email address. |
| `NormalizedEmail` | `string(256)` | No | Normalized upper-case email. |
| `RoleId` | `Guid` | No | Default role to be granted upon acceptance. |
| `Token` | `string(256)` | No | Cryptographically secure single-use token. |
| `ExpiresAtUtc` | `DateTime` | No | UTC timestamp when token expires (7 days). |
| `IsAccepted` | `bool` | No | Whether invitation was redeemed. |
| `AcceptedAtUtc` | `DateTime?` | Yes | UTC timestamp of redemption. |
| `IsRevoked` | `bool` | No | Whether invitation was revoked by administrator. |
| `RevokedAtUtc` | `DateTime?` | Yes | UTC timestamp of revocation. |
| `InvitedByUserId`| `Guid?` | Yes | User ID of the inviting administrator. |
