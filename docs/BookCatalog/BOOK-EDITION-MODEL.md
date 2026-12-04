# Book Edition Model & Bibliographic Identity
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Conceptual Distinction: Work vs. Edition

In enterprise library cataloguing (aligned with IFLA LRM / FRBR conceptual standards):
- **Work**: The distinct intellectual or artistic creation (e.g. *Refactoring* by Martin Fowler).
- **Expression/Manifestation (Edition)**: The specific physical or digital embodiment containing layout, revisions, publication year, and ISBN (e.g. *Refactoring, 2nd Edition (2018), Addison-Wesley, ISBN 978-0-13-475759-9*).

---

## 2. Practical Data Model Design

In the approved modular monolith architecture, `catalog.Books` acts as the concrete manifestation entity holding:
- `Edition` (e.g. "2nd Edition", "Revised International Edition")
- `PublicationYear`
- `ISBN13` and `ISBN10`
- `PublisherId`
- Shared title and author attribution

This guarantees that:
1. Each distinct publication with a separate ISBN is stored with its exact bibliographic properties.
2. Unrelated duplicates are prevented via composite duplicate detection (`Title + PublicationYear + PublisherId` or `ISBN13`).
3. Future expansions can introduce an abstract `BibliographicWork` grouping table if multi-edition clustering is required across consortium libraries.
