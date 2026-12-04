# ADR-013: Book and BookCopy Separation

- **Status**: Accepted
- **Requirements Affected**: BR-001, BR-004, FR-018.
- **Context**: A library may hold 10 physical copies of "Clean Code", each with distinct accession numbers, barcodes, physical branch locations, wear conditions, and active borrowing states.
- **Problem**: Conflating bibliographic metadata with physical inventory units makes multi-copy tracking, individual condition logging, and branch transfers impossible.
- **Decision**: Strictly maintain **`catalog.Books` (Bibliographic Record)** separate from **`inventory.BookCopies` (Physical Unit)**.
- **Alternatives Considered**: Merged Book entity with an integer `AvailableCopies` column.
- **Consequences**:
  - *Positive*: Full copy lifecycle tracking (`Available`, `Issued`, `Lost`, `Damaged`); independent barcodes; accurate inventory counts.
  - *Risks*: Requires two tables and join/projection queries for catalog search.
