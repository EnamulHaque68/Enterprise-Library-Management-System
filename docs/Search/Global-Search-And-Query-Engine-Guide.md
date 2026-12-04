# Global Search & Query Engine Architecture Guide (Module M21)

## 1. Overview & Objective
The Global Search & Query Engine delivers high-performance, cross-entity search across the entire library catalog and administrative domains. It supports unified omnibox search across:
- **Physical Books & Editions** (`Catalog.Books`)
- **Authors & Contributors** (`Catalog.Authors`)
- **Physical Inventory Items / Barcodes** (`Inventory.BookCopies`)
- **Patrons & Registered Members** (`Members.Members` - gated by permission)
- **Library Events & Programs** (`Events.LibraryEvents`)
- **Digital Library Resources** (`Digital.DigitalResources`)

## 2. Multi-Tenancy & Search Security
Search queries strictly enforce data boundary isolation:
1. **Tenant Isolation**: Every database query includes `WHERE TenantId = @CurrentTenantId`. Cross-tenant queries are prevented both at the EF Core query filter level and with explicit LINQ filtering.
2. **Anti-IDOR & Patron Privacy Protection**:
   - Members/Patron results are **strictly hidden** from unauthorized users, patrons, and public search.
   - Only authenticated users with `Permissions.Members.View` or roles `SystemAdmin`/`LibraryAdmin`/`Librarian` can view Member search results.
   - For all other users, member results are omitted and the `Members` facet count is zeroed out.
3. **Database-Level Pagination & Performance**:
   - Queries avoid in-memory filtering. Limit/offset pagination is applied across entities with facet counts calculated efficiently.
   - Search inputs are sanitized and tokenized.

## 3. Advanced Search Capabilities
The Advanced Search endpoint (`/api/v1/search/advanced`) allows granular multi-field queries:
- `Title` (case-insensitive substring)
- `Author` (matching via `BookAuthors` and `Author` entity)
- `ISBN` (matches clean 10-digit or 13-digit ISBNs without hyphens)
- `Category` (matches categorized collections)
- `Publisher` (matches publication entity)
- `Language` (e.g. English, Spanish, French, etc.)
- `YearFrom` and `YearTo` (publication year range)
- `BranchId` (physical branch location filter)
- `Status` (Active, Draft, Archived)
- `AvailabilityOnly` (restricts to titles with currently available copies)

## 4. Facet Counting & Real-Time Aggregation
Each search result returns real-time facet counts:
```json
{
  "query": "clean code",
  "totalMatches": 5,
  "facetCounts": {
    "Books": 2,
    "Authors": 1,
    "Copies": 2,
    "Members": 0,
    "Events": 0,
    "Digital": 0
  },
  "results": [...]
}
```
In the frontend UI, facet counts are rendered as interactive filter pills enabling one-click category drilling.
