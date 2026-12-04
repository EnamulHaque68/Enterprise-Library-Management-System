# Payment Workflow
## Module M10 — Fines, Charges & Payments
### Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Payment Methods

The payment workflow provides staff cashiers and automated systems with secure collection of library fees and fine balances.

### Supported Payment Methods:
- **Cash**: Direct physical currency collected at the circulation desk.
- **Card**: Debit/credit card processed via institutional point-of-sale terminal with external auth reference.
- **BankTransfer**: Direct electronic fund transfer with bank reference code.
- **Online / Digital**: Digital payments (recorded with transaction gateway identifiers).

---

## 2. Payment Lifecycle & Flow

```mermaid
sequenceDiagram
    autonumber
    actor Patron as Patron / Member
    actor Cashier as Circulation Staff / Cashier
    participant API as FinanceController
    participant Service as FinanceService
    participant DB as LmsDbContext

    Patron->>Cashier: Requests payment of outstanding fees
    Cashier->>API: RecordPaymentRequest(memberId, amount, method, reference)
    API->>Service: RecordPaymentAsync(request)
    Service->>DB: Validate Member Standing & Unpaid Charges
    alt Amount > Outstanding Balance
        Service-->>Cashier: Error: Payment.ExceedsBalance
    else Valid Amount
        Service->>DB: Insert Payment (REC-yyyyMMdd-XXXXX)
        Service->>DB: Allocate payment across charges (FIFO)
        Service->>DB: Update FineCharges (PaidAmount & Status)
        Service->>DB: Decrement Member.OutstandingFineBalance
        Service-->>Cashier: 201 Created (PaymentDto + Receipt)
        Cashier->>Patron: Issues printed official receipt
    end
```

---

## 3. Receipt Generation & Audit Trail

Every successful payment immediately receives a globally unique, sequential receipt number formatted as:

$$\text{REC}-\text{yyyyMMdd}-\text{XXXXXX}$$

Example: `REC-20261127-A84F2B`

### Receipt Contents:
1. Institutional header and tenant identification.
2. Unique receipt number and ISO UTC payment timestamp.
3. Member name and membership number.
4. Total amount paid and payment method.
5. Transaction/POS reference code.
6. Cashier/staff user attribution (`ReceivedBy`).
7. Line-item breakdown of fine charges settled by this payment.
8. Updated remaining patron balance.
