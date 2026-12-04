# Physical Inventory REST API Reference
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Book Copies Endpoints (`/api/v1/book-copies`)

| Method | Route | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/book-copies` | `Copies.View` | Paginated list of physical copies with search/filters |
| `GET` | `/api/v1/book-copies/{id}` | `Copies.View` | Retrieve single copy details |
| `GET` | `/api/v1/book-copies/by-barcode/{barcode}` | `Copies.View` | Lookup copy by barcode |
| `GET` | `/api/v1/book-copies/by-accession/{accessionNumber}` | `Copies.View` | Lookup copy by accession number |
| `GET` | `/api/v1/book-copies/book/{bookId}` | `Copies.View` | Get all physical copies for a book title |
| `POST` | `/api/v1/book-copies` | `Copies.Create` | Create/register new physical copy |
| `PUT` | `/api/v1/book-copies/{id}` | `Copies.Edit` | Update copy metadata |
| `PATCH`| `/api/v1/book-copies/{id}/status` | `Copies.UpdateStatus` | Update status (with state validation) |
| `PATCH`| `/api/v1/book-copies/{id}/condition` | `Copies.UpdateCondition` | Update physical condition |
| `POST` | `/api/v1/book-copies/{id}/move` | `Copies.Move` | Transfer copy to another branch/shelf |
| `PATCH`| `/api/v1/book-copies/{id}/withdraw` | `Copies.Withdraw` | Withdraw copy from active circulation |
| `GET` | `/api/v1/book-copies/{id}/history` | `Copies.View` | Retrieve copy status transition history |
| `GET` | `/api/v1/book-copies/{id}/transactions` | `Inventory.View` | Retrieve copy stock transactions |
| `DELETE`| `/api/v1/book-copies/{id}` | `Copies.Delete` | Soft-delete copy (forbidden if Issued) |

---

## 2. Accessions Endpoints (`/api/v1/accessions`)

| Method | Route | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/accessions` | `Accessions.View` | Paginated accession register |
| `GET` | `/api/v1/accessions/by-number/{number}` | `Accessions.View` | Retrieve single accession record |
| `POST` | `/api/v1/accessions/generate-number` | `Accessions.Create` | Generate atomic accession number |
| `POST` | `/api/v1/accessions` | `Accessions.Create` | Register copy into accession register |

---

## 3. Barcode Endpoints (`/api/v1/barcodes`)

| Method | Route | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/barcodes/{barcode}` | `Barcodes.View` | Retrieve barcode assignment & copy info |
| `POST` | `/api/v1/barcodes/assign` | `Barcodes.Manage` | Reassign barcode to copy |
| `GET` | `/api/v1/barcodes/{barcode}/print-label` | `Barcodes.View` | Thermal print label payload (Code128) |

---

## 4. Physical Location Endpoints (`/api/v1/physical-locations`)

| Method | Route | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/physical-locations` | `Locations.View` | List shelf locations |
| `GET` | `/api/v1/physical-locations/{id}` | `Locations.View` | Retrieve location details |
| `GET` | `/api/v1/physical-locations/{id}/copies` | `Locations.View` | Copies assigned to location |
| `POST` | `/api/v1/physical-locations` | `Locations.Manage` | Create new shelf location |
| `PUT` | `/api/v1/physical-locations/{id}` | `Locations.Manage` | Update shelf location |
| `DELETE`| `/api/v1/physical-locations/{id}` | `Locations.Manage` | Delete shelf location |

---

## 5. Inventory & Stocktake Endpoints (`/api/v1/inventory`, `/api/v1/stocktakes`)

| Method | Route | Permission | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/inventory/transactions` | `Inventory.View` | Stock movement transaction log |
| `POST` | `/api/v1/inventory/adjustments` | `Inventory.Manage` | Manual inventory reconciliation |
| `GET` | `/api/v1/inventory/summary` | `Inventory.View` | Global holding counts & branch summaries |
| `GET` | `/api/v1/stocktakes` | `Stocktakes.View` | List stocktake sessions |
| `GET` | `/api/v1/stocktakes/{id}` | `Stocktakes.View` | Stocktake session details |
| `POST` | `/api/v1/stocktakes` | `Stocktakes.Manage` | Start new stocktake session |
| `POST` | `/api/v1/stocktakes/{id}/items` | `Stocktakes.Manage` | Record scanned item |
| `GET` | `/api/v1/stocktakes/{id}/discrepancies` | `Stocktakes.View` | Unscanned, misplaced, unexpected items |
| `POST` | `/api/v1/stocktakes/{id}/finalize` | `Stocktakes.Finalize` | Reconcile and close stocktake |
