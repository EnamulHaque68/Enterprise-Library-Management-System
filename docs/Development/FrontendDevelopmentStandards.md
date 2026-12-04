# Frontend Development Standards (Angular 21+)

## 1. Angular & TypeScript Conventions

- **Framework**: Angular 21+ Standalone Components (`standalone: true`). No NgModules.
- **State & Reactivity**:
  - Use **Angular Signals** (`signal()`, `computed()`) for local component state and view models.
  - Use **RxJS** for asynchronous streaming operations (debounced search input, SignalR event streams, HTTP pipelines).
- **Forms**: Always use strongly typed **Reactive Forms** (`FormGroup`, `FormControl`). Template-driven forms (`[(ngModel)]`) are prohibited for business workflows.
- **Template Hygiene**:
  - Zero heavy logic in component templates (`.html`). Complex calculations belong in computed signals or pure pipes.
  - Use modern control flow syntax: `@if`, `@for`, `@switch` (deprecate `*ngIf`, `*ngFor`).
- **HTTP Interception**:
  - All outgoing requests pass through `TenantHeaderInterceptor` (injects tenant host/header) and `AuthBearerInterceptor` (attaches Bearer token).
  - Unhandled HTTP errors pass through `ErrorInterceptor` to render standard toast alerts with correlation IDs.
