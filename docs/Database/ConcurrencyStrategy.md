# Concurrency Strategy & Race Condition Protection

## 1. Concurrency Risks in Library Operations

High-frequency operations in busy libraries present severe concurrency hazards:
1. **Double Issue Collision**: Two circulation librarians scan and click "Issue" on the exact same physical copy at the same second for different patrons.
2. **Conflicting Hold Allocation**: A returned book copy is simultaneously allocated to two different waiting patrons.
3. **Simultaneous Fine Payment**: Two desk staff record payments on the same member fine balance concurrently.

---

## 2. Optimistic Concurrency Control via SQL Server `ROWVERSION`

To eliminate race conditions without holding locking table bottlenecks:
1. `inventory.BookCopies` and `circulation.Loans` include a `RowVersion` column:
   ```csharp
   public byte[] RowVersion { get; set; } = [];
   ```
2. EF Core maps this column as a concurrency token:
   ```csharp
   builder.Property(c => c.RowVersion).IsRowVersion();
   ```
3. During `UPDATE`, EF Core appends `WHERE Id = @id AND RowVersion = @originalRowVersion`.
4. If another transaction modified the row, EF Core throws `DbUpdateConcurrencyException`.
5. The `ExceptionHandlingMiddleware` intercepts `DbUpdateConcurrencyException` and maps it to **HTTP 409 Conflict**:
   ```json
   {
     "status": 409,
     "errorCode": "CONCURRENCY_CONFLICT",
     "title": "Resource Modified Concurrently",
     "detail": "The copy or loan was modified by another operation. Please refresh and retry."
   }
   ```

---

## 3. Defense-in-Depth Filtered Unique Index Protection

Even in the theoretical event that optimistic locking is bypassed, the database filtered unique index:
`CREATE UNIQUE INDEX UX_ActiveLoans_Copy ON circulation.Loans (TenantId, BookCopyId) WHERE Status IN ('Active', 'Overdue');`
acts as an absolute, unyielding safety net: the second transaction will fail at the database engine level with a unique constraint violation.
