# State Management Strategy (Angular Signals)
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Architecture Decision

In accordance with **ADR-009**, state management in the LMS frontend is designed using **Angular Signals** (`signal()`, `computed()`) without external third-party state stores (e.g. NgRx, Akita).

### Why Signals?
- **Zero Boilerplate**: Eliminates excessive actions, reducers, and selectors.
- **Fine-Grained Reactivity**: Components re-render only when specific signals change.
- **Synchronous Predictability**: Easy to read and test without asynchronous scheduling hazards.

---

## 2. State Tiers

1. **Application-Level State (Core Singletons)**:
   - `TenantContextService`: Ambient tenant identity (`currentTenantId`, `isResolved`).
   - `LoadingService`: Global request loading state (`isLoading`).
   - `ToastService`: Floating notification queue (`toasts`).
2. **Feature-Level State (Feature Services)**:
   - Search parameters, filter criteria, active tabs, and pagination pointers.
3. **Component Local State**:
   - Form state, modal open/close flags, accordion toggles.
