# Payment Allocation Design
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. FIFO Allocation Strategy

When a patron submits a payment without specifying an individual fine, the allocation engine distributes funds using a deterministic **First-In-First-Out (FIFO)** strategy based on `ChargeDateUtc`.

### Algorithm:
1. Retrieve all `Unpaid` and `PartiallyPaid` charges for the member, ordered by `ChargeDateUtc ASC`.
2. Initialize $\text{UnallocatedAmount} = \text{PaymentAmount}$.
3. For each fine charge:
   - Calculate $\text{Needed} = \text{Amount} - \text{PaidAmount} - \text{WaivedAmount}$.
   - If $\text{Needed} \le 0$, skip.
   - Calculate $\text{Allocation} = \min(\text{UnallocatedAmount}, \text{Needed})$.
   - Create `PaymentAllocation` entity linking `PaymentId` and `FineChargeId`.
   - Increment `FineCharge.PaidAmount += Allocation`.
   - Update `FineCharge.Status`:
     - If $\text{PaidAmount} + \text{WaivedAmount} \ge \text{Amount} \implies \text{"Paid"}$.
     - Else $\implies \text{"PartiallyPaid"}$.
   - Decrement $\text{UnallocatedAmount} -= \text{Allocation}$.
   - If $\text{UnallocatedAmount} \le 0$, terminate loop.

---

## 2. Targeted Charge Priority

If a staff member specifies `SpecificFineChargeId` (e.g. patron specifically wants to clear a damage charge before an overdue fee):
- The targeted charge is moved to position 1 of the allocation queue.
- Any surplus payment remaining after settling the targeted charge cascades to the remaining unpaid charges in FIFO order.

---

## 3. Allocation Example Matrix

A patron has 3 outstanding charges:
- **C1**: $10.00 (Overdue, assessed Nov 1)
- **C2**: $15.00 (Damage, assessed Nov 5)
- **C3**: $20.00 (Overdue, assessed Nov 10)
- **Total Outstanding**: $45.00

### Patron pays $20.00 (FIFO):
| Charge | Prior Balance | Allocated | New Balance | New Status |
|---|:---:|:---:|:---:|:---:|
| **C1** | $10.00 | $10.00 | $0.00 | **Paid** |
| **C2** | $15.00 | $10.00 | $5.00 | **PartiallyPaid** |
| **C3** | $20.00 | $0.00 | $20.00 | **Unpaid** |
| **Total** | $45.00 | **$20.00** | **$25.00** | — |
