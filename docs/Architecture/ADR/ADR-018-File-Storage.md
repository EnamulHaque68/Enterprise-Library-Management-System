# ADR-018: File Storage Abstraction

- **Status**: Accepted
- **Requirements Affected**: NFR-008, FR-059.
- **Context**: The platform stores public assets (book covers, logos) and sensitive private assets (PDF research documents, thesis uploads, export files).
- **Problem**: Hardcoding cloud vendor SDKs (AWS S3 or Azure Blob) prevents local development and limits customer hosting flexibility. Storing files directly in SQL Server (BLOBs) causes database bloat.
- **Decision**: Implement a provider-neutral **`IFileStorageService`** abstraction with Local Disk storage for development and Azure Blob / AWS S3 for production. Private assets are served exclusively via short-lived signed URLs.
- **Alternatives Considered**: SQL Server `VARBINARY(MAX)`; Direct unauthenticated static file hosting.
- **Consequences**:
  - *Positive*: Zero database bloat; vendor-neutral cloud portability; secure, expiring private document downloads.
  - *Risks*: Requires managing storage container credentials.
