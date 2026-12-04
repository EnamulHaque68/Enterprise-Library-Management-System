# User Invitation Workflow

## 1. Overview & Flow Diagram

The User Invitation Workflow provides a secure, self-service onboarding mechanism for new library staff and patrons, eliminating the need to transmit cleartext temporary passwords.

```
Institution Admin                               Invitee                                System
       |                                           |                                     |
       |--- POST /api/v1/user-invitations -------->|                                     |
       |    { email, roleId, branchId }            |                                     |
       |                                           |<--- Generate 32-byte secure token --|
       |                                           |     Set ExpiresAt = Now + 7 days    |
       |                                           |     Send Email with Token Link      |
       |                                           |                                     |
       |                                           |--- Click Invite Link -------------->|
       |                                           |    Displays Registration Form       |
       |                                           |                                     |
       |                                           |--- POST /user-invitations/accept -->|
       |                                           |    { token, username, password }    |
       |                                           |                                     |
       |                                           |<--- Validate Token (Valid, Unused) -|
       |                                           |<--- Create User & Assign Role ------|
       |                                           |<--- Mark Invitation IsAccepted=true |
       |                                           |<--- Return UserDetailDto -----------|
```

---

## 2. Token Generation & Security Specification

- **Entropy**: 32 bytes generated via `System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)`.
- **Encoding**: Lowercase hexadecimal string (64 characters).
- **Storage**: Indexed in `identity.UserInvitations` (`Token`, unique constraint).
- **Expiration Policy**: Automatically expires exactly 7 days after creation (`ExpiresAtUtc = DateTime.UtcNow.AddDays(7)`).

---

## 3. Invitation Invariants & Guards

1. **Email Uniqueness**: An invitation cannot be issued if an active user with that email already exists in the same tenant.
2. **Duplicate Prevention**: Only one active, unexpired, unrevoked invitation can exist per email per tenant at any time.
3. **Single-Use Guarantee**: Once accepted, `IsAccepted = true` and `AcceptedAtUtc` is stamped. Subsequent redemption attempts return `400 BadRequest` (`Invitation.Invalid`).
4. **Revocation Authority**: Administrators can revoke pending invitations at any time. Revoked invitations cannot be accepted.
