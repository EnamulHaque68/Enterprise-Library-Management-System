# User Lifecycle Management

## 1. Lifecycle States & Transitions

Users in the LMS navigate a structured lifecycle from provisioning through operational use and deactivation:

```
[ Invitation Sent ] 
        |
        v
[ Invitation Accepted ] ---> [ Active User ] <=========> [ Suspended / Inactive ]
                                    |                           |
                                    +---------------------------+
                                                |
                                                v
                                       [ Soft-Deleted ]
```

### State 1: Invited
A pending user with a valid `UserInvitation` record. The user account does not yet exist in `Users`.

### State 2: Active
User has accepted invitation or was provisioned directly. Can authenticate, receive tokens, and execute operations permitted by their assigned roles.

### State 3: Locked / Suspended
User account has exceeded `MaxFailedAccessAttempts` (account lockout) or was manually deactivated by an administrator (`IsActive = false`). Authentication attempts are rejected with `401 Unauthorized` or `403 Forbidden`.

### State 4: Soft-Deleted
User account is archived (`IsDeleted = true`). Excluded from queries by EF Core global query filters. Referential integrity with circulation loans and fine history is preserved.

---

## 2. Self-Deactivation Protection

To protect institution administration from accidental lockouts, the system enforces a strict business rule:
**An administrator cannot deactivate their own active account.**

```csharp
if (_currentUser.UserId.HasValue && _currentUser.UserId.Value == id && !isActive)
{
    return Result.Failure<bool>(Error.Conflict(
        "User.CannotDeactivateSelf",
        "Administrators cannot deactivate their own account."));
}
```

---

## 3. Password Reset & Verification Tokens

User entities maintain secure single-use token fields:
- `PasswordResetToken` with `PasswordResetTokenExpiresAtUtc` (24-hour validity).
- `EmailVerificationToken` with `EmailVerificationTokenExpiresAtUtc` (48-hour validity).
- Tokens are invalidated immediately upon successful completion of the operation.
