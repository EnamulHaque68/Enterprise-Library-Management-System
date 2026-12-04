# Fine Calculation Rules
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. Deterministic Calculation Formula (FR-039 / BR-009)

Overdue fines are calculated deterministically using the patron's membership policy parameters:

$$\text{ChargeableDays} = \max(0, \text{DaysOverdue} - \text{GracePeriodDays})$$

$$\text{CalculatedFine} = \min(\text{ChargeableDays} \times \text{DailyFineAmount}, \text{MaxFineThreshold})$$

### Formula Inputs:
1. **$\text{DaysOverdue}$**: Number of whole calendar days past `DueDateUtc` up to the return date:
   $$\text{DaysOverdue} = \max(0, \lfloor(\text{ReturnDateUtc.Date} - \text{DueDateUtc.Date}).\text{TotalDays}\rfloor)$$
2. **$\text{GracePeriodDays}$**: Configurable tolerance window from `membership.MembershipTypes` (e.g., 0 days for standard patrons, 2–3 days for faculty).
3. **$\text{DailyFineAmount}$**: Configurable daily rate from `membership.MembershipTypes` (e.g., $0.50 or $1.00 per day).
4. **$\text{MaxFineThreshold}$**: Maximum fine cap per loan (e.g., $20.00), preventing astronomical compounding fees on long-overdue items.

---

## 2. Worked Examples

### Scenario A: Return Within Grace Period
- Due Date: November 10
- Return Date: November 12 (2 days overdue)
- Policy: Grace Period = 2 days, Daily Rate = $0.50
- Calculation: $\text{ChargeableDays} = \max(0, 2 - 2) = 0$
- Assessed Fine: **$0.00**

### Scenario B: Standard Overdue Return
- Due Date: November 10
- Return Date: November 17 (7 days overdue)
- Policy: Grace Period = 2 days, Daily Rate = $0.50, Cap = $20.00
- Calculation: $\text{ChargeableDays} = \max(0, 7 - 2) = 5$
- Assessed Fine: $5 \times \$0.50 = \mathbf{\$2.50}$

### Scenario C: Long-Term Overdue Exceeding Cap
- Due Date: August 1
- Return Date: November 20 (111 days overdue)
- Policy: Grace Period = 0 days, Daily Rate = $0.50, Cap = $20.00
- Raw Calculation: $111 \times \$0.50 = \$55.50$
- Capped Fine: $\min(\$55.50, \$20.00) = \mathbf{\$20.00}$

---

## 3. Assessment Triggers & Invariants

1. **Trigger on Check-In**: Overdue fine assessment is executed atomically during book check-in in `CirculationService.ReturnBookAsync`.
2. **Non-Retroactive Policy Changes**: Historical fines remain preserved at their original assessed values. Subsequent updates to membership fine rates only affect future loans.
3. **Preservation of Due Dates**: Fine calculation does not mutate original loan dates or due dates.
