# Public Search Design Guide
## Multi-Field Keyword Querying, Faceted Filtering & Sorting

---

## 1. Search Query Pipeline

The Public OPAC search engine offers multi-criteria matching across bibliographic and taxonomy records. Users can perform global keyword searches or fine-grained advanced queries with faceted filtering.

```mermaid
flowchart TD
    Req["PublicCatalogSearchRequest"] --> Validate["Parameter Validation & Normalization"]
    Validate --> BaseQuery["Base Query: Active & Published Books"]
    
    subgraph MultiFieldSearch ["Multi-Field Keyword Search (SearchTerm)"]
        BaseQuery --> MatchTitle["Title & Subtitle (ILIKE / Contains)"]
        BaseQuery --> MatchAuthor["BookAuthors -> Author.FullName"]
        BaseQuery --> MatchPublisher["Publisher.Name"]
        BaseQuery --> MatchCategory["Category.Name"]
        BaseQuery --> MatchClassification["Classification.Name & Code"]
        BaseQuery --> MatchIsbn["ISBN-10 & ISBN-13 Exact / Prefix"]
    end

    subgraph FacetedFilters ["Faceted Filters"]
        MultiFieldSearch --> FilterCategory["CategoryId"]
        MultiFieldSearch --> FilterClassification["ClassificationId"]
        MultiFieldSearch --> FilterBranch["BranchId"]
        MultiFieldSearch --> FilterLanguage["Language"]
        MultiFieldSearch --> FilterYear["YearFrom — YearTo Range"]
        MultiFieldSearch --> FilterAvail["AvailableOnly == true"]
    end

    subgraph SortAndPaginate ["Ordering & Pagination"]
        FacetedFilters --> SortEngine["Sort Engine: Relevance / Title / Year / Author"]
        SortEngine --> Paginate["Skip((Page-1)*Size).Take(Size)"]
        Paginate --> ResultDto["PagedList<PublicBookSummaryDto>"]
    end
```

---

## 2. Advanced Faceted Filters

| Filter Parameter | Type | Behavior | Example |
| :--- | :--- | :--- | :--- |
| `SearchTerm` | `string` | Matches title, subtitle, authors, publisher, category, classification, or ISBN | `"Distributed Algorithms"` |
| `Title` | `string` | Specific title/subtitle substring filter | `"Microservices"` |
| `Author` | `string` | Matches books associated with an author's name | `"Martin Fowler"` |
| `Publisher` | `string` | Matches books published by specified press | `"O'Reilly"` |
| `Isbn` | `string` | Matches 10-digit or 13-digit ISBN | `"978-0134757599"` |
| `CategoryId` | `Guid?` | Filters books belonging to a specific taxonomy category | `cat-guid` |
| `ClassificationId` | `Guid?` | Filters by DDC / LCC classification schedule | `class-guid` |
| `BranchId` | `Guid?` | Filters books that have active physical copies in the branch | `branch-guid` |
| `Language` | `string` | Filters by catalog language | `"English"`, `"French"` |
| `YearFrom` / `YearTo` | `int?` | Inclusive publication year range filter | `2018` to `2024` |
| `AvailableOnly` | `bool?` | When `true`, restricts results to books with `Copies.Any(Status == "Available")` | `true` |

---

## 3. Sorting Algorithms

The catalog supports 6 standard sorting modes configured via the `SortBy` parameter:

| Sort Mode | Expression | Default Rank |
| :--- | :--- | :--- |
| `Relevance` | `OrderByDescending(b => b.CreatedAtUtc)` | Newest catalog additions first |
| `TitleAsc` | `OrderBy(b => b.Title)` | Alphabetical ascending (A → Z) |
| `TitleDesc` | `OrderByDescending(b => b.Title)` | Alphabetical descending (Z → A) |
| `YearDesc` | `OrderByDescending(b => b.PublicationYear).ThenByDescending(b => b.CreatedAtUtc)` | Most recent publications first |
| `YearAsc` | `OrderBy(b => b.PublicationYear).ThenBy(b => b.Title)` | Historical/oldest publications first |
| `AuthorAsc` | `OrderBy(b => b.BookAuthors.OrderBy(ba => ba.OrderIndex).Select(ba => ba.Author.FullName).FirstOrDefault())` | Author surname/name ascending |

---

## 4. UI Facet Interaction (Angular)

The Angular OPAC search component ([opac-search.component.ts](file:///e:/IsBD/Job_work/LibraryManagementSystems/src/app/features/public-opac/opac-search.component.ts)) provides:
- Reactive query synchronization using URL query parameters (`queryParamsHandling: 'merge'`).
- Immediate facet clearing and reset controls.
- Keyboard-accessible search submission on `Enter`.
- Real-time result counter and pagination bar (`Previous`, `Page X of Y`, `Next`).
