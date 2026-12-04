# Membership Lifecycle & Eligibility Verification

## 1. Member Lifecycle State Machine

Members transition through strictly controlled states. Every transition requires mandatory actor attribution, timestamping, and an audit explanation stored in `members.MemberStatusHistories`.

```mermaid
stateDiagram-v2
    [*] --> Active: Registration
    Active --> Suspended: Policy Violation / Manual Staff Action
    Suspended --> Active: Reinstated / Fines Settled
    Active --> Inactive: Prolonged Inactivity / Requested
    Inactive --> Active: Reactivated by Staff
    Active --> Expired: Term End / Auto-Worker Job
    Expired --> Active: Membership Renewal
    Active --> Blacklisted: Severe Infraction / Fraud
    Suspended --> Blacklisted: Escalation
    Blacklisted --> [*]: Formal Removal (Zero Active Loans Only)
```

### State Definitions

| Status | Description | Loan Eligibility | Reservation Eligibility | Portal Access |
| :--- | :--- | :---: | :---: | :---: |
| **`Active`** | Good standing patron in valid date range | **Allowed** | **Allowed** | Full Access |
| **`Inactive`** | Dormant account or temporary hiatus | Disallowed | Disallowed | Read-only |
| **`Suspended`** | Account penalized (unpaid damage, staff action) | Disallowed | Disallowed | Profile only |
| **`Expired`** | Past membership expiry date | Disallowed | Disallowed | Renew prompt |
| **`Blacklisted`** | Permanent ban (theft, persistent delinquency) | Disallowed | Disallowed | Denied |

---

## 2. Membership Renewal Engine

Renewal extends membership duration while strictly preserving historical audit records in `members.MembershipRenewals`.

### Algorithm

1. **Active Patron Renewal**:
   - `BaseDate = CurrentExpiryDate`
   - `NewExpiryDate = BaseDate.AddMonths(ExtensionMonths)`
   - Status remains `Active`.
2. **Expired Patron Renewal**:
   - `BaseDate = DateTime.UtcNow`
   - `NewExpiryDate = BaseDate.AddMonths(ExtensionMonths)`
   - Status automatically reactivated from `Expired` to `Active`.
   - Records transition in `MemberStatusHistories`.
3. **Blacklisted Patron**:
   - Renewal is blocked with `Error.Validation("Member.Blacklisted")`.

---

## 3. Circulation Eligibility Validation

Before checking out books, circulation services invoke `IMemberService.ValidateEligibilityAsync(memberId)`. The engine evaluates:

$$\text{Eligible} \iff \begin{cases} 
\text{Status} = \text{"Active"} \\
\text{ExpiryDate} > \text{UtcNow} \\
\text{OutstandingFineBalance} \le \text{MaxFineThreshold} \\
\text{TotalActiveLoans} < \text{MaxSimultaneousLoans} \\
\text{OverdueLoansCount} = 0
\end{cases}$$

If any condition fails, `IsEligible` evaluates to `false` and detailed explanatory strings are returned in `IneligibilityReasons`.
