# ADR-020: API Versioning and Error Standards

- **Status**: Accepted
- **Requirements Affected**: NFR-001, NFR-011.
- **Context**: API clients (Angular frontend, mobile web, future integrations) require stable versioning and predictable, machine-readable error responses.
- **Problem**: Unstandardized error responses and breaking API changes lead to frontend crashes and opaque failure messages.
- **Decision**: Adopt **URL Path Versioning (`/api/v1/`)** and standard **RFC 7807 ProblemDetails** format with custom error codes, correlation IDs, and validation dictionaries.
- **Alternatives Considered**: Header versioning; Query string versioning; Plain string error messages.
- **Consequences**:
  - *Positive*: Clear API lifecycle management; unambiguous error parsing in Angular interceptors; easy troubleshooting via correlation IDs.
  - *Risks*: Maintaining backwards compatibility if v2 APIs are introduced.
