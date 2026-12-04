# Public API Reference Guide
## Endpoints, Request Schemas & Response Contracts

---

## 1. Overview & Security Baseline

All Public OPAC endpoints are exposed under `/api/v1/public/catalog` and permit unauthenticated public access (`[AllowAnonymous]`).

- **Base URL**: `https://api.library.domain.org/api/v1/public/catalog`
- **Authentication**: None required
- **Tenant Context**: Passed via `X-Tenant-Id` header, `X-Tenant-Code`, or subdomain
- **Content Type**: `application/json`

---

## 2. Endpoint Catalog

### 2.1 Get OPAC Home
`GET /api/v1/public/catalog/home`

Returns discovery aggregated metrics, featured titles, recent arrivals, popular categories, and library branch locations with operating hours.

**Response (200 OK):**
```json
{
  "tenantName": "Metro Library System",
  "totalPublishedBooks": 1250,
  "totalAvailableCopies": 3480,
  "featuredBooks": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Refactoring",
      "subtitle": "Improving the Design of Existing Code",
      "isbn13": "978-0134757599",
      "edition": "2nd Edition",
      "publicationYear": 2018,
      "language": "English",
      "coverImageUrl": "https://example.com/cover.jpg",
      "publisherName": "Addison-Wesley",
      "categoryName": "Computer Science",
      "authors": [
        {
          "authorId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
          "authorName": "Martin Fowler",
          "role": "Primary"
        }
      ],
      "totalCopies": 4,
      "availableCopies": 3,
      "isAvailableForLoan": true
    }
  ],
  "recentArrivals": [],
  "popularCategories": [
    {
      "id": "cat-guid",
      "name": "Computer Science",
      "code": "CS",
      "bookCount": 42
    }
  ],
  "libraries": [
    {
      "id": "lib-guid",
      "name": "Central Campus Library",
      "type": "Central",
      "address": "100 Academic Way",
      "branches": [
        {
          "id": "branch-guid",
          "name": "Main Reading Branch",
          "address": "Floor 1, West Wing",
          "phoneNumber": "+1-555-0199",
          "email": "branch@library.edu",
          "operatingHours": [
            {
              "dayOfWeek": "Monday",
              "openTime": "09:00",
              "closeTime": "21:00",
              "isClosed": false
            }
          ]
        }
      ]
    }
  ]
}
```

---

### 2.2 Search Catalog
`GET /api/v1/public/catalog/search`

Executes multi-field keyword matching and faceted filtering.

**Query Parameters:**
- `searchTerm` (string): Multi-field keyword
- `title` (string): Substring title match
- `author` (string): Author name match
- `publisher` (string): Publisher name match
- `isbn` (string): ISBN-10 or ISBN-13 match
- `categoryId` (guid): Category filter
- `classificationId` (guid): Classification filter
- `branchId` (guid): Branch availability filter
- `language` (string): Language filter
- `yearFrom` (int): Publication year floor
- `yearTo` (int): Publication year ceiling
- `availableOnly` (bool): Restrict to available copies
- `sortBy` (string): `Relevance`, `TitleAsc`, `TitleDesc`, `YearDesc`, `YearAsc`, `AuthorAsc`
- `pageNumber` (int, default: 1): 1-based page index
- `pageSize` (int, default: 20, max: 100): Result page size

**Response (200 OK):**
```json
{
  "items": [],
  "totalCount": 142,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 8,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

---

### 2.3 Get Book Details
`GET /api/v1/public/catalog/books/{id}`

Returns complete bibliographic information and branch-level copy availability matrix.

**Path Parameter:** `id` (guid) — Book unique identifier.

**Response (200 OK):** Returns `PublicBookDetailDto`.

**Error Response (404 Not Found):** If book is draft, archived, inactive, deleted, or belongs to another tenant.

---

### 2.4 Get Author Details
`GET /api/v1/public/catalog/authors/{id}`

Returns author biography, dates, and list of published works in the catalog.

---

### 2.5 Get Publisher Details
`GET /api/v1/public/catalog/publishers/{id}`

Returns publisher contact info and list of published books.

---

### 2.6 Get Categories
`GET /api/v1/public/catalog/categories`

Returns all active taxonomy categories with published book counts.

---

### 2.7 Get Libraries
`GET /api/v1/public/catalog/libraries`

Returns all active libraries, branches, and weekly operating schedules.
