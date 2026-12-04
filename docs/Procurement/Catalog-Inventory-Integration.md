# Catalog & Physical Inventory Integration

## 1. Overview
Receiving procurement shipments automatically integrates with **Phase 10 (Book Catalog & Classification)** and **Phase 11 (Physical Copy, Accession & Inventory)** without creating orphaned or duplicate records.

---

## 2. Catalog Matching Algorithm
When copies of a title are received:
1. **Explicit Link**: Checks if line item already references an existing catalog `BookId`.
2. **ISBN Match**: If an ISBN is provided, searches `catalog.Books` for a matching `ISBN13` within the current tenant.
3. **Title Match**: Searches `catalog.Books` for a matching `Title` (case-insensitive).
4. **Automated Catalog Record Creation**: If no match is found, a new bibliographic `Book` entity is created automatically with `Title`, `ISBN13`, default language `"English"`, and `Status = "Active"`.

---

## 3. Physical Copy & Accession Creation
For every accepted copy unit ($1 \dots \text{QuantityReceived}$):
1. **Accession Number**: Generated via `IAccessionService.GenerateAccessionNumberAsync("ACC", null, ct)` enforcing sequential tenant-scoped numbering (e.g., `ACC-2026-000142`).
2. **Barcode Generation**: Assigned via `IBarcodeService` format (`BCyyyyMMddXXXXXX`).
3. **Physical Item Record**: Created in `inventory.BookCopies` with:
   - `BookId`: Matched catalog work
   - `BranchId`: Destination receiving branch
   - `LocationId`: Specified shelf/stacks location
   - `Status`: `"Available"` (immediately discoverable in catalog and eligible for circulation issue)
   - `Condition`: `"New"`
   - `Price`: Agreed purchase unit cost
   - `AcquisitionSource`: Supplier vendor name
   - `AcquisitionDate`: Receipt timestamp
4. **Inventory Audit Trail**: An `InventoryTransaction` is recorded with `TransactionType = "InitialRegistration"` and note referencing the purchase order and receipt numbers.
