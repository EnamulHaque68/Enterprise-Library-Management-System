# ADR-014: Background Worker Architecture

- **Status**: Accepted
- **Requirements Affected**: NFR-004, FR-078.
- **Context**: Scheduled maintenance tasks (overdue fines, hold expiration, reminders) and outbox event processing must run asynchronously without degrading Web API responsiveness.
- **Problem**: Running heavy background timers inside the ASP.NET Core API process consumes web request worker threads and risks termination during API restarts.
- **Decision**: Host background processing in a dedicated, decoupled **`LMS.Worker` (.NET 9 BackgroundService)** process.
- **Alternatives Considered**: In-process hosted service inside Web API; Quartz.NET enterprise cluster.
- **Consequences**:
  - *Positive*: Independent CPU/memory scaling; zero impact on web API thread pool; clean outbox polling.
  - *Risks*: Requires managing an additional container process in production.
