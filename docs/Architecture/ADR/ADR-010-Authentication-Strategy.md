# ADR-010: Authentication and Token Strategy

- **Status**: Accepted
- **Requirements Affected**: NFR-007, FR-001, FR-003.
- **Context**: SaaS platform users require secure, stateless authentication across web and mobile browsers.
- **Problem**: Session cookies have cross-domain limitations with subdomains and mobile clients; static long-lived tokens create severe security vulnerabilities.
- **Decision**: Implement **ASP.NET Core Identity** issuing short-lived **JWT access tokens (30 mins)** and rotating **refresh tokens (7 days)** with automatic family revocation upon replay.
- **Alternatives Considered**: Stateful server-side session cookies; OAuth2 third-party IDP only.
- **Consequences**:
  - *Positive*: Stateless API scaling; secure refresh token rotation; immediate revocation capability.
  - *Risks*: Requires secure storage on frontend (`HttpOnly` cookies or memory storage).
