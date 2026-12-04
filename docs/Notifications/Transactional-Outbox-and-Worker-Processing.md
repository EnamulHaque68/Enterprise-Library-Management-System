# Transactional Outbox and Worker Processing
## Module M13: Notification, SignalR & Background Worker

### 1. Transactional Outbox Architecture
To guarantee data consistency between business state modifications (such as loan returns, fine payments, or hold allocations) and notification dispatch, the system adopts the Transactional Outbox pattern.

```mermaid
flowchart LR
    subgraph BusinessTransaction [Atomic DB Transaction]
        BizLogic[Circulation / Reservation Service] --> WriteBiz[(Business Entity Changes)]
        BizLogic --> WriteOutbox[(OutboxMessage)]
    end
    WriteOutbox --> OutboxStore[IOutboxStore]
    Worker[OutboxProcessorWorker<br/>BackgroundService] -->|Polls every 5s| OutboxStore
    Worker --> Process[Deserialize & Dispatch]
    Process -->|Success| MarkDone[MarkAsProcessedAsync]
    Process -->|Failure| MarkFail[MarkAsFailedAsync with Backoff]
```

### 2. OutboxProcessorWorker Execution Lifecycle
1. Operates as an ASP.NET Core `BackgroundService` polling `IOutboxStore.GetPendingAsync(batchSize: 50)`.
2. Inspects message type:
   - `DispatchNotificationRequest`: Resolves template, checks preferences, dispatches in-app, email, and SignalR.
   - `CreateNotificationRequest`: Creates direct notification record and sends real-time event.
3. On successful execution: Invokes `MarkAsProcessedAsync(id)`, setting `ProcessedOnUtc = DateTime.UtcNow`.
4. On failure: Catches exception, logs error, increments `RetryCount`, updates `Error` column via `MarkAsFailedAsync(id, ex.Message)`.

### 3. Poison Message Handling
- If a message exceeds `MaxRetries = 5`, it is isolated as a poison message.
- The worker bypasses execution for that message to prevent infinite retry loops and worker blockage.
- Operations staff can inspect and re-trigger processing via `POST /api/v1/notifications/{id}/retry`.

### 4. ScheduledTasksWorker Lifecycle
The `ScheduledTasksWorker` runs periodic scheduled sweeps on a configurable interval (default: 60 seconds):
- **Reservation Hold Expiry Sweep**: Calls `IReservationService.ProcessExpiredHoldsAsync()`, expiring ready-for-pickup holds that have passed their expiration timestamp and advancing the reservation queue.
- **Overdue Loan Detection Sweep**: Calls `ICirculationService.ProcessOverdueLoansAsync()`, detecting overdue loans and updating status.
- **Due Date Reminder Sweep**: Queries active loans due within the next 48 hours and dispatches `LOAN_DUE_REMINDER` notifications to patrons who have not yet received a reminder today.
