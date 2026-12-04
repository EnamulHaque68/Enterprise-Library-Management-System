# Stocktake & Physical Inventory Verification
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Stocktake Process Overview

Stocktaking is the periodic physical audit of a library branch collection to detect missing, misplaced, or unexpected items:

```mermaid
sequenceDiagram
    autonumber
    actor Auditor as Librarian / Auditor
    participant API as Stocktakes API
    participant DB as SQL Server
    
    Auditor->>API: POST /api/v1/stocktakes (BranchId, Title)
    API->>DB: Create StocktakeSession
    API->>DB: Snapshot active copies in branch into StocktakeItems (Status = Missing)
    API-->>Auditor: Session Started (Total Expected: 500)
    
    loop For each item scanned on shelf
        Auditor->>API: POST /api/v1/stocktakes/{id}/items (Barcode, CurrentLocation)
        API->>DB: Evaluate scan against expected items
        Note over API,DB: If location matches: 'Matched'<br/>If location differs: 'Misplaced'<br/>If not in branch: 'Unexpected'
        API-->>Auditor: Scan result
    end
    
    Auditor->>API: GET /api/v1/stocktakes/{id}/discrepancies
    API-->>Auditor: Return Unscanned (Missing), Misplaced, and Unexpected items
    
    Auditor->>API: POST /api/v1/stocktakes/{id}/finalize (MarkMissingAsLost: true)
    API->>DB: Update Session Status = Completed
    API->>DB: Update missing copies Status = Lost & Log Transactions
    API-->>Auditor: Final Audit Report
```

---

## 2. Discrepancy Statuses

- **`Matched`**: Copy scanned at its registered branch and expected shelf location.
- **`Misplaced`**: Copy found and scanned in this branch, but registered at a different shelf location.
- **`Missing`**: Copy expected in this branch but not encountered during scanning.
- **`Unexpected`**: Copy scanned in this branch that was registered in another branch or not expected in this session.
