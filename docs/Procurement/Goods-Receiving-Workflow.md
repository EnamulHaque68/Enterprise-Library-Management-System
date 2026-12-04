# Goods Receiving Workflow

## 1. Overview
Goods Receiving is the pivotal operational bridge connecting procurement with physical collection management. When shipments arrive, items are inspected, verified against open purchase orders, and accepted copies are registered directly into inventory.

---

## 2. Receiving Process Flow

```mermaid
flowchart TD
    Arrival([Physical Shipment Arrives]) --> Match[Locate Purchase Order by Order #]
    Match --> StatusCheck{PO Status Eligible?<br/>'Issued' or 'PartiallyReceived'}
    StatusCheck -- No --> Abort[Reject Receiving: Invalid PO Status]
    StatusCheck -- Yes --> Inspection[Inspect Quantities & Physical Condition]
    
    Inspection --> OverReceiveCheck{Quantity <= Remaining?}
    OverReceiveCheck -- No --> OverReceiveErr[Reject: Procurement.OverReceivingDisallowed]
    OverReceiveCheck -- Yes --> Transaction[Execute Database Transaction]
    
    subgraph Transaction Execution
        T1[Create GoodsReceipt & GoodsReceiptItem records]
        T2[Increment poi.ReceivedQuantity]
        T3[Match or Create Catalog Book]
        T4[Create BookCopy records with Accession # & Barcode]
        T5[Create InventoryTransaction records]
        T6[Update PO Status: Completed or PartiallyReceived]
    end
    
    Transaction --> T1 --> T2 --> T3 --> T4 --> T5 --> T6
    T6 --> Commit([Transaction Committed & Inventory Live])
```

---

## 3. Over-Receiving Protection
Per SRS Rule 18 & Section 11:
> "A purchase receipt cannot exceed ordered quantity without an approved exception."

The system strictly calculates remaining capacity per item:
$$\text{RemainingQuantity} = \text{poi.Quantity} - \text{poi.ReceivedQuantity}$$
If a cashier or receiving clerk specifies $\text{QuantityReceived} > \text{RemainingQuantity}$, the operation is rejected immediately with error code `Procurement.OverReceivingDisallowed`.

---

## 4. Invoice & Financial Traceability
The goods receipt captures supplier financial details:
- `InvoiceNumber`: Vendor invoice reference number.
- `InvoiceDateUtc`: Date of invoice issuance.
- `InvoiceAmount`: Invoice total billed by supplier.
- `UnitCost`: Actual unit cost invoiced for cost-basis accounting.
