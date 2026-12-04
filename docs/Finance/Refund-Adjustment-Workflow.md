# Refund & Adjustment Workflow
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. Authorized Financial Adjustments (FR-042 / BR-010)

Library administrators and authorized supervisors can waive or adjust assessed fines and service fees under explicit institutional policy criteria.

### Invariant Rules:
1. **Mandatory Audit Justification**: Every waiver or adjustment must record a non-empty `Reason` describing the administrative justification.
2. **Actor Attribution**: The user ID and username of the authorizing staff member (`AdjustedBy`) is permanently recorded.
3. **Immutable Adjustment Ledger**: Fine adjustments insert a new record into `finance.FineAdjustments` and update `FineCharge.WaivedAmount`. Historical records are never overwritten or deleted.
4. **Boundary Checks**: A waiver cannot exceed the remaining unpaid balance of the targeted fine charge. Settled or cancelled fines cannot receive waivers (`Fine.AlreadySettled`).

---

## 2. Adjustment Types

- **`Waiver`**: Full or partial forgiveness of a fee due to documented extenuating circumstances (e.g. medical emergency, system discrepancy, student assistance).
- **`Discount`**: Institutional promotional or hardship percentage reduction.
- **`Correction`**: Reversal or reduction of an erroneous assessment (e.g., incorrect damage assessment or wrong copy scanned).
- **`Cancellation`**: Administrative voiding of an invalid charge.

---

## 3. Workflow Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Staff as Supervisor / Admin
    participant API as FinanceController
    participant Service as FinanceService
    participant DB as LmsDbContext

    Staff->>API: WaiveFineRequest(fineId, amount, reason, type)
    API->>Service: WaiveFineAsync(fineId, request)
    Service->>DB: Query FineCharge (Validate Status != Paid/Waived)
    alt Invalid Fine or Excessive Amount
        Service-->>Staff: Validation Error (Fine.ExcessiveWaiver)
    else Valid Waiver
        Service->>DB: Insert FineAdjustment (Audit Record)
        Service->>DB: Increment FineCharge.WaivedAmount
        Service->>DB: Recalculate FineCharge.Status (Waived or PartiallyPaid)
        Service->>DB: Decrement Member.OutstandingFineBalance
        Service-->>Staff: 200 OK (FineChargeDto)
    end
```
