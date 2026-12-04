# Loan Policy Documentation
## Lending Parameters & Membership Tier Configurations
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview

Borrowing privileges and circulation limits are governed at the tenant tier by `membership.MembershipTypes` and fine thresholds. Policies dynamically determine:
1. The maximum number of physical books a patron may have simultaneously checked out.
2. The standard duration of an item loan.
3. The number of permitted renewals.
4. The maximum allowable unpaid fine balance before borrowing privileges are automatically suspended.

---

## 2. Policy Attributes

| Policy Parameter | Field Name | Default | Description |
| :--- | :--- | :---: | :--- |
| **Max Simultaneous Loans** | `MaxSimultaneousLoans` | 5 items | The upper cap on total concurrent active borrowings per patron. |
| **Loan Period (Days)** | `LoanPeriodDays` | 14 days | Number of calendar days before an issued copy must be returned. |
| **Max Renewal Count** | `MaxRenewalCount` | 2 | Number of times a loan may be extended before physical return is required. |
| **Max Fine Threshold** | `MaxFineThreshold` | \$20.00 | Maximum unpaid fee balance before checkout is blocked. |
| **Grace Period (Days)** | `GracePeriodDays` | 0 days | Days following due date before penalties are incurred. |
| **Daily Fine Rate** | `DailyFineAmount` | \$0.50 | Daily overdue rate per unreturned item (calculated in Phase 15). |

---

## 3. Tier Baseline Configurations

### 3.1 Student Membership Tier (`STUDENT`)
- `MaxSimultaneousLoans`: 5 books
- `LoanPeriodDays`: 14 days
- `MaxRenewalCount`: 2 times
- `MaxFineThreshold`: \$20.00
- `DailyFineAmount`: \$0.50

### 3.2 Faculty & Academic Tier (`FACULTY`)
- `MaxSimultaneousLoans`: 20 books
- `LoanPeriodDays`: 60 days
- `MaxRenewalCount`: 4 times
- `MaxFineThreshold`: \$100.00
- `DailyFineAmount`: \$0.25

### 3.3 Public Patron Tier (`PUBLIC`)
- `MaxSimultaneousLoans`: 3 books
- `LoanPeriodDays`: 14 days
- `MaxRenewalCount`: 1 time
- `MaxFineThreshold`: \$15.00
- `DailyFineAmount`: \$0.50

### 3.4 Corporate Tier (`CORPORATE`)
- `MaxSimultaneousLoans`: 10 books
- `LoanPeriodDays`: 30 days
- `MaxRenewalCount`: 3 times
- `MaxFineThreshold`: \$150.00
- `DailyFineAmount`: \$1.00

---

## 4. Due Date Calculation & Time Zone Normalization

- **All timestamps are computed and stored in Coordinated Universal Time (`DateTime.UtcNow`)**.
- The due date is calculated:
  $$\text{DueDateUtc} = \text{IssueDateUtc} + \text{LoanPeriodDays}$$
- Override Capability: Authorized library staff (`Circulation.Manage` or `Circulation.Issue`) may supply a custom `DueDateOverride` for short-term reserve collections, holiday adjustments, or inter-library loans.
