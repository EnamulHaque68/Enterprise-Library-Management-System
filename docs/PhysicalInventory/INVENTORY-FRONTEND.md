# Physical Inventory Angular Frontend Integration
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Architecture & Services

The frontend foundation integrates with the inventory backend via typed Angular services:
- **`InventoryService`** (`src/app/core/services/inventory.service.ts`):
  - Injected via modern `inject(HttpClient)`.
  - Type-safe observables returning `PagedList<BookCopy>`, `BookCopy`, `BarcodeDetails`, `PhysicalLocation`, `InventorySummary`, and `StocktakeSession`.
- **`inventory.models.ts`** (`src/app/core/models/inventory.models.ts`):
  - Mirroring all backend DTOs and requests.

---

## 2. Frontend Test Validation

- Unit and service tests authored in `inventory.service.spec.ts` using Vitest and `provideHttpClientTesting()`.
- 8 tests covering:
  - Copy listing with query parameter serialization
  - Copy lookup by barcode
  - Physical copy creation
  - Copy status update
  - Barcode details retrieval
  - Inventory summary retrieval
  - Stocktake session creation
- 100% test pass rate across all 23 Angular test suites (72 passing tests).
