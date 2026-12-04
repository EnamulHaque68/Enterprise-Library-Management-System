# Inventory Transactions & Stock Tracking
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Transaction Types

All physical stock movements, condition re-evaluations, and administrative adjustments are recorded immutably in `inventory.InventoryTransactions`:

| Transaction Type | Description | Trigger |
| :--- | :--- | :--- |
| `InitialRegistration` | Item accessioned into collection | Copy registration form or PO receiving |
| `LocationTransfer` | Copy moved between branches or shelves | Transfer command dispatched by librarian |
| `StatusChange` | State transition (e.g. Available -> UnderRepair) | Manual update or circulation workflow |
| `ConditionChange` | Physical wear grade update | Return inspection or shelf maintenance |
| `BarcodeReassigned` | New barcode assigned to copy | Damaged sticker replacement |
| `StockAdjustment` | Manual administrative reconciliation | Inventory audit adjustment |
| `Lost` | Item declared missing | Stocktake or patron loss report |
| `Found` | Previously lost item recovered | Shelf scan or circulation scan |
| `Withdrawal` | Item permanently weeded or written off | Weeding policy execution |

---

## 2. Summary & Aggregations

The endpoint `GET /api/v1/inventory/summary` computes live aggregated counts across the entire tenant:
- Total copies held
- Count by status (`Available`, `Issued`, `Reserved`, `UnderRepair`, `Lost`, `Damaged`, `Withdrawn`, `InTransit`)
- Breakdown per branch (Total, Available, Issued, Lost/Damaged)
