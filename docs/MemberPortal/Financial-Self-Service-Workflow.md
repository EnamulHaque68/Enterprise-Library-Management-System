# Financial Self-Service Workflow

## 1. Overview
The Financial Self-Service module (`/member/finance`) provides patrons with complete transparency regarding their library financial obligations, assessed fines, itemized payments, and official payment receipts.

---

## 2. Outstanding Balance & Fine Tracking

The financial view aggregates:
- **Total Outstanding Balance**: Current net unpaid amount across all charges.
- **Good Standing Status**: Visual indicator certifying whether the account balance is within allowable borrowing limits.
- **Fine Charge Breakdown**: Itemized list of charges showing:
  - Date Assessed
  - Fee Reason (`Overdue`, `Damage`, `LostBook`, `CardReplacement`, `Other`)
  - Associated Book Title and Barcode (where applicable)
  - Assessed Amount, Paid Amount, and Remaining Due
  - Charge Status (`Unpaid`, `PartiallyPaid`, `Paid`, `Waived`, `Cancelled`)

---

## 3. Payment History & Official Receipts

Patrons can view their complete historical payment activity:
- Paginated table of payment transactions with date, receipt number, payment method (`Cash`, `Card`, `Online`, `BankTransfer`), amount, and status.
- **View Receipt Modal**: Generates a standardized, printable official payment acknowledgment displaying:
  - Library Institution / Tenant Header
  - Patron Name & Membership Number
  - Official Receipt Number & Timestamp
  - Payment Method & Transaction Reference
  - Line-Item Allocation: Shows exactly which fine charges were satisfied by this payment
  - Total Amount Paid & Remaining Account Balance
  - One-click browser print integration (`window.print()`).
