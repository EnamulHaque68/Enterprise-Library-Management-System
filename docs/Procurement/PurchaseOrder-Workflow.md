# Purchase Order Workflow

## 1. Overview
Purchase Orders (PO) represent formal contractual commitments issued by the library to active book suppliers. Each order consists of header metadata, delivery parameters, and detailed line items.

---

## 2. Purchase Order State Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Draft: Create PO with Items
    Draft --> Draft: Edit Header / Line Items
    Draft --> Submitted: Submit for Authorization
    Draft --> Approved: Direct Approval (Admins)
    Submitted --> Approved: Approve Order
    Approved --> Issued: Transmit to Supplier
    Issued --> PartiallyReceived: Partial Shipment Received
    PartiallyReceived --> PartiallyReceived: Subsequent Delivery
    PartiallyReceived --> Completed: Final Balance Received
    Issued --> Completed: Complete Delivery Received
    Draft --> Cancelled: Cancel
    Submitted --> Cancelled: Cancel
    Approved --> Cancelled: Cancel
    Issued --> Cancelled: Cancel (Subject to vendor policy)
```

---

## 3. Order Data Structures & Constraints

### Header (`procurement.PurchaseOrders`)
- `OrderNumber`: Unique tenant-scoped identifier (`PO-yyyyMMdd-XXXXXX`).
- `TotalAmount`: Precision monetary total ($\sum \text{Quantity} \times \text{UnitPrice}$) with `decimal(18,2)`.
- `VendorId`: Foreign key to `procurement.Vendors`.
- `BranchId`: Destination receiving library branch.

### Line Items (`procurement.PurchaseOrderItems`)
- `Quantity`: Total number of copies ordered ($> 0$).
- `UnitPrice`: Agreed purchase price per copy ($\ge 0.00$).
- `ReceivedQuantity`: Cumulative number of physical copies accepted into inventory.
- `PurchaseRequestId`: Optional foreign key linking back to original patron/faculty requisition.
