# Transactional Outbox Pattern Architecture

## 1. Outbox Pattern Rationale

In high-concurrency circulation (e.g. returning a book), several side-effects must occur:
1. Close the active loan and update copy status in the database.
2. Check the reservation queue and allocate a hold copy.
3. Assess overdue fines if returned late.
4. Push a real-time SignalR toast to desk staff.
5. Dispatch an SMS/email to the patron whose reservation hold is ready.

Directly calling email providers or external services inside the HTTP request is an anti-pattern: if the email provider times out, the database transaction might roll back or hang.

The **Transactional Outbox Pattern** solves this by saving the business changes and the domain event into the **same database transaction**:

```
[ User Action: Return Book ]
             │
             ▼
[ EF Core SaveChangesAsync Transaction ]
  ├── 1. UPDATE circulation.Loans SET Status = 'Returned'
  ├── 2. UPDATE inventory.BookCopies SET Status = 'Available'
  └── 3. INSERT INTO platform.OutboxMessages (Event: BookReturnedDomainEvent)
             │
             ▼
[ Commit Database Transaction (Atomic) ]
             │
             ▼
[ Background Worker (LMS.Worker) ]
  ├── Polls platform.OutboxMessages WHERE ProcessedOnUtc IS NULL
  ├── Dispatches event to in-memory notification & reservation handlers
  └── Updates OutboxMessage SET ProcessedOnUtc = UtcNow
```

---

## 2. Outbox Schema Specification (`platform.OutboxMessages`)

```sql
CREATE TABLE platform.OutboxMessages (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    OccurredOnUtc DATETIMEOFFSET NOT NULL,
    Type NVARCHAR(256) NOT NULL,
    PayloadJson NVARCHAR(MAX) NOT NULL,
    ProcessedOnUtc DATETIMEOFFSET NULL,
    Error NVARCHAR(MAX) NULL,
    RetryCount INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Outbox_Tenants FOREIGN KEY (TenantId) REFERENCES platform.Tenants (Id)
);

CREATE INDEX IX_Outbox_Unprocessed ON platform.OutboxMessages (ProcessedOnUtc, OccurredOnUtc) 
WHERE ProcessedOnUtc IS NULL;
```

---

## 3. Duplicate Prevention & At-Least-Once Delivery

- The worker uses `SELECT TOP (50) ... WITH (UPDLOCK, READPAST)` to ensure that multiple worker instances do not lock the same outbox rows.
- Consumers implement idempotent handlers using `EventId` tracking in `platform.ProcessedEvents`.
