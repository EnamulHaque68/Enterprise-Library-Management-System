# Account Lockout & Brute-Force Defense

## 1. Lockout Policy & Thresholds

To defend against automated credential stuffing, brute-force dictionary attacks, and distributed password guessing, the LMS platform implements an automatic account lockout policy:

```json
{
  "Security": {
    "Lockout": {
      "MaxFailedAccessAttempts": 5,
      "DefaultLockoutTimeSpanMinutes": 15
    }
  }
}
```

### Policy Enforcement Rules

1. **Failure Tracking**:
   - Every failed password attempt for an active user increments `identity.Users.AccessFailedCount` by 1.
2. **Lockout Trigger**:
   - When `AccessFailedCount >= MaxFailedAccessAttempts` (5 attempts):
     - `LockoutEndUtc` is set to `DateTime.UtcNow.AddMinutes(15)`.
     - An automated security alert is logged and dispatched via `IEmailService.SendAccountLockedAlertAsync()`.
3. **Rejection During Lockout**:
   - Any login attempt while `LockoutEndUtc > DateTime.UtcNow` is immediately rejected with:
     ```json
     {
       "succeeded": false,
       "message": "Account is temporarily locked. Please try again in 14 minute(s)."
     }
     ```
   - Password verification is **bypassed completely** during lockout to prevent timing-based side-channel analysis.
4. **Counter Reset**:
   - A successful login immediately resets `AccessFailedCount = 0` and `LockoutEndUtc = null`.
