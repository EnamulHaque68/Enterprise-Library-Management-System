# Enterprise UI Design System & Component Library
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Design Tokens Specification

The LMS design system establishes strict visual hierarchy and accessibility standards:

### 1.1 Color Tokens
- `--color-primary`: `#1e3a8a` (Deep Slate Navy - Core Brand)
- `--color-secondary`: `#0d9488` (Emerald Teal - Patron Surfaces)
- `--color-success`: `#15803d` (Active, Available, Paid)
- `--color-warning`: `#b45309` (Overdue, Due Soon, Reserved)
- `--color-danger`: `#b91c1c` (Lost, Damaged, Error, Suspended)
- `--color-bg-app`: `#f8fafc` (Neutral background)
- `--color-bg-surface`: `#ffffff` (Card and modal containers)
- `--color-border`: `#e2e8f0` (Subtle boundary borders)

### 1.2 Spacing & Radii Scale
- Spacing: `4px` (`--space-1`) to `48px` (`--space-12`).
- Border Radii: `4px` (`--radius-sm`), `6px` (`--radius-md`), `8px` (`--radius-lg`), `12px` (`--radius-xl`), `9999px` (`--radius-full`).

---

## 2. Reusable Component Inventory

| Component Selector | Purpose | Inputs / Properties |
| :--- | :--- | :--- |
| `<app-button>` | Primary, secondary, outline, danger, ghost buttons | `variant`, `size`, `loading`, `disabled`, `type` |
| `<app-input>` | Form input with ControlValueAccessor integration | `label`, `placeholder`, `type`, `errorMessage`, `required` |
| `<app-select>` | Dropdown selector with ControlValueAccessor | `label`, `options`, `placeholder`, `errorMessage` |
| `<app-textarea>` | Multiline text area with ControlValueAccessor | `label`, `rows`, `placeholder`, `errorMessage` |
| `<app-card>` | Contained card with header, body, actions, footer | `title`, `subtitle`, `bordered`, `hasHeader`, `hasFooter` |
| `<app-modal>` | Centered accessible dialog with backdrop blur | `isOpen`, `title`, `size`, `hasFooter`, `closeOnBackdrop` |
| `<app-confirm-dialog>` | Confirmation prompt modal | `isOpen`, `title`, `message`, `confirmText`, `isDanger` |
| `<app-alert>` | Banner alert (info, success, warning, danger) | `type`, `title`, `dismissible` |
| `<app-toast-container>` | Global notification floating stack | Subscribed to `ToastService` signals |
| `<app-loading-spinner>` | Circular animated spinner | `size` (sm, md, lg), `overlay`, `message` |
| `<app-skeleton-loader>` | Shimmer placeholder loader | `variant` (text, rect, circle), `width`, `height`, `count` |
| `<app-empty-state>` | Empty data placeholder with actionable button | `icon`, `title`, `description`, `actionText` |
| `<app-error-state>` | Error banner displaying correlation ID & retry | `title`, `message`, `correlationId`, `retryable` |
| `<app-pagination>` | Server-side pagination controls | `pageNumber`, `pageSize`, `totalCount`, `totalPages` |
| `<app-breadcrumb>` | Navigation breadcrumb trail | `items` (`BreadcrumbItem[]`) |
| `<app-data-table>` | Tabular data viewer with loading & empty states | `columns` (`TableColumn[]`), `data`, `loading` |
