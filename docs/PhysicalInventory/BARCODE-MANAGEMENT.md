# Barcode Management & Label Printing
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Barcode Strategy

Physical library circulation relies on scannable barcodes affixed to book covers or flyleaves for sub-second desk circulation.

### 1.1 Supported Symbology
- **Code 128 (Subset B/C)**: Primary standard, high density, alphanumeric.
- **Code 39**: Secondary supported standard for legacy barcode scanners.

### 1.2 Validation Rules
- Barcodes must consist of 4 to 50 uppercase alphanumeric characters (`A-Z`, `0-9`), hyphens (`-`), or underscores (`_`).
- White-space, control characters, and special symbols are strictly rejected.
- Formatted with regex: `^[A-Z0-9\-_]{4,50}$`.

---

## 2. Thermal Print Label Data Preparation

The endpoint `GET /api/v1/barcodes/{barcode}/print-label` returns a print-ready payload for direct ingestion by zebra/thermal label printers:

```json
{
  "barcode": "BC100234",
  "accessionNumber": "ACC-2026-00001",
  "bookTitle": "Clean Architecture",
  "authorName": "Robert C. Martin",
  "classificationNumber": "005.1",
  "branchName": "Main Campus Library",
  "symbology": "Code128",
  "printedAtUtc": "2026-11-27T06:00:00Z"
}
```

---

## 3. Barcode Reassignment

If a physical barcode label becomes scratched or unreadable:
1. Staff dispatches `POST /api/v1/barcodes/assign` with the new barcode and recorded reason.
2. System checks uniqueness in tenant.
3. System updates copy barcode and records an `InventoryTransaction` of type `"BarcodeReassigned"`.
