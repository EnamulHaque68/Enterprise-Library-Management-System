# Copy Status Lifecycle & Condition Grading
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Copy Status State Machine

Physical copies transition through controlled states to ensure circulation integrity:

```mermaid
stateDiagram-v2
    [*] --> Available: Initial Accession
    Available --> Issued: Checkout (Desk)
    Issued --> Available: Return (Normal)
    Issued --> UnderRepair: Return (Damaged)
    Issued --> Lost: Reported Missing / Lost
    Available --> Reserved: Hold Allocated
    Reserved --> Issued: Patron Checkout
    Reserved --> Available: Hold Expired / Cancelled
    Available --> UnderRepair: Maintenance Needed
    UnderRepair --> Available: Repaired & Restored
    UnderRepair --> Withdrawn: Non-repairable
    Available --> InTransit: Branch Transfer
    InTransit --> Available: Arrived at Dest
    Available --> Withdrawn: Discarded / Weeded
    Lost --> Available: Item Found
    Lost --> Withdrawn: Written Off
    Withdrawn --> [*]: Terminal State
```

---

## 2. Copy Conditions

Physical items are graded according to international library standards:
- **`New`**: Brand-new acquisition, pristine cover and binding.
- **`Good`**: Standard circulation condition, minor shelf wear.
- **`Fair`**: Visible wear, intact binding, readable text.
- **`Poor`**: Heavily worn, dog-eared, near maintenance threshold.
- **`Damaged`**: Torn pages, water damage, or broken binding requiring repair.

---

## 3. Audit Traceability

Every status change writes an entry into `inventory.CopyStatusHistories` and records an `InventoryTransaction`.
A copy in `Withdrawn` status cannot be checked out or transitioned without administrative reactivation.
A copy currently `Issued` cannot be deleted or withdrawn directly without completing return processing.
