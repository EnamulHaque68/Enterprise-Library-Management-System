# ADR-016: SignalR Real-Time Strategy

- **Status**: Accepted
- **Requirements Affected**: FR-077, NFR-006.
- **Context**: Circulation desks and patrons require real-time updates for barcode scans, hold arrivals, and overdue alerts without aggressive browser polling.
- **Problem**: Short-polling APIs degrades database performance; WebSockets must not leak messages across institutions.
- **Decision**: Implement **ASP.NET Core SignalR** with strict tenant and branch group isolation (`tenant_{id}`, `branch_{id}`, `user_{id}`).
- **Alternatives Considered**: Long-polling HTTP; Server-Sent Events (SSE).
- **Consequences**:
  - *Positive*: Instantaneous UI push notifications; audio/visual cues for desk staff; strict multi-tenant isolation.
  - *Risks*: Requires persistent WebSocket connections and Redis backplane for multi-instance scaling.
