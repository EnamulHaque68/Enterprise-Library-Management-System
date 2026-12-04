# Public Reservation Integration Guide
## Connecting Public OPAC Discovery with Phase 14 Reservation & Hold Queues

---

## 1. Integration Architecture & Workflow

While public visitors can freely discover books and inspect copy availability across branches, placing a hold or reservation requires an authenticated library membership card. The Public OPAC acts as an entry point, integrating with the Phase 14 Reservation module:

```mermaid
sequenceDiagram
    autonumber
    actor Patron as Public Visitor / Patron
    participant UI as OpacBookDetailComponent
    participant Auth as AuthService
    participant Login as AuthLoginComponent
    participant ResService as IReservationService (Phase 14)

    Patron->>UI: Clicks "📑 Place Hold / Reserve"
    UI->>Auth: isAuthenticated()?
    alt Unauthenticated Visitor
        Auth-->>UI: false
        UI->>Login: Navigate to /auth/login<br/>?returnUrl=/opac/books/{id}&action=reserve
        Patron->>Login: Authenticates with Card / Password
        Login->>UI: Redirect back to returnUrl
        UI->>ResService: Submit Reservation Request for Book
    else Authenticated Member
        Auth-->>UI: true
        UI->>ResService: Submit Reservation Request directly
    end
    ResService-->>UI: Reservation Hold Placed (Queue Position Assigned)
    UI-->>Patron: Displays Confirmation Toast & Pickup Branch Notice
```

---

## 2. Unauthenticated Patron Redirect Contract

When an unauthenticated visitor clicks "Place Hold / Reserve" in `OpacBookDetailComponent`:

```typescript
if (!this.isAuthenticated()) {
  this.toastService.info('Please log in with your library membership to place a hold.', 'Sign In Required');
  this.router.navigate(['/auth/login'], {
    queryParams: {
      returnUrl: `/opac/books/${currentBook.id}`,
      action: 'reserve'
    }
  });
}
```

### Query Parameter Schema:
- `returnUrl`: Relative URI of the book detail page (e.g. `/opac/books/3fa85f64-...`).
- `action`: Intent flag (`reserve`), allowing the target view or post-login guard to automatically reopen the reservation modal.

---

## 3. Preservation of Module Boundaries

In strict compliance with architectural guidelines:
1. **No Member Portal Premature Implementation**: Phase 18 does not implement the Member Self-Service Dashboard (loans management, fine payments, profile settings, belonging to Phase 19 / M15).
2. **Phase 14 Reservation Engine Reused**: The underlying reservation queue, FIFO allocation, borrowing policy validation, and hold notification rely directly on the Phase 14 `IReservationService`.
3. **Multi-Tenant Context Preservation**: The reservation request inherits the tenant identifier resolved from the OPAC portal, preventing cross-tenant hold placement.
