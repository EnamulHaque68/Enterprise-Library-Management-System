# Enterprise LMS Design System
## Visual Language, Tokens, Reusable Components & Accessibility Standards

**Version:** 1.0  
**Token Source:** `src/styles/_tokens.scss`, `src/styles/_typography.scss`, `src/styles/_reset.scss`, `src/styles/_layout.scss`  
**Shared Component Library:** `src/app/shared/components/`

---

## 1. Design Philosophy

The Enterprise LMS UI is engineered for daily institutional use across **four distinct personas** (Super Admin, Institution Admin, Librarian, Member/Public Patron):
- **Information clarity over decoration:** Clean tabular hierarchies, restrained slate/navy neutrals, clear badge semantics, and zero gratuitous gradients or animations.
- **Role-appropriate density:** Librarians get fast scan-friendly Circulation tools; Admins get branch/operational oversight; Patrons get straightforward loan, hold, and fine self-service.
- **Single source of truth:** Components consume CSS custom properties from `_tokens.scss` rather than hardcoding hex colors or arbitrary pixel spacing.

---

## 2. Color Tokens (`src/styles/_tokens.scss`)

| Token | Value | Purpose |
| :--- | :--- | :--- |
| `--color-primary` | `#1e3a8a` | Primary brand navy (sidebar, primary CTA buttons, active focus states) |
| `--color-primary-hover` | `#172554` | Hover state for primary actions |
| `--color-primary-light` | `#eff6ff` | Subtle highlighted row / pill tint |
| `--color-secondary` | `#0d9488` | Secondary accent teal |
| `--color-secondary-hover` | `#0f766e` | Secondary hover state |
| `--color-bg-app` | `#f8fafc` | Application canvas background |
| `--color-bg-surface` | `#ffffff` | Cards, tables, modals, top navigation surface |
| `--color-bg-muted` | `#f1f5f9` | Table headers, modal footers, neutral badges |
| `--color-border` | `#e2e8f0` | Hairline borders for cards, inputs, tables |
| `--color-border-focus` | `#3b82f6` | Keyboard focus ring (`:focus-visible`) |
| `--color-text-main` | `#0f172a` | Primary headings & body copy |
| `--color-text-muted` | `#64748b` | Secondary subtitles, table metadata |
| `--color-text-subtle` | `#94a3b8` | Placeholder & tertiary hints |
| `--color-success` / `--color-success-bg` | `#15803d` / `#f0fdf4` | Available copies, paid fines, active status |
| `--color-warning` / `--color-warning-bg` | `#b45309` / `#fffbeb` | Pending holds, expiring memberships, security events |
| `--color-danger` / `--color-danger-bg` | `#b91c1c` / `#fef2f2` | Overdue loans, destructive actions, validation errors |
| `--color-info` / `--color-info-bg` | `#0284c7` / `#f0f9ff` | Informational banners & status notices |

---

## 3. Typography Scale

- **Base Font:** `--font-family-base` (`-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif`)
- **Monospace Font:** `--font-family-mono` (`ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace`) — used for ISBNs, barcodes, accession numbers, membership IDs, IP addresses, and audit entity IDs.
- **Scale:**
  - `h1` (`--font-size-3xl` / `1.875rem`), `h2` (`--font-size-2xl` / `1.5rem`), `h3` (`--font-size-xl` / `1.25rem`), `h4` (`--font-size-lg` / `1.125rem`)
  - Body default: `--font-size-sm` (`0.875rem` / `14px`, line-height `1.5`)
  - Compact table headers & badges: `--font-size-xs` (`0.75rem` / `12px`)

---

## 4. Spacing, Radii & Elevation

- **Spacing Scale:** 4px step grid (`--space-1`: `4px`, `--space-2`: `8px`, `--space-3`: `12px`, `--space-4`: `16px`, `--space-5`: `20px`, `--space-6`: `24px`, `--space-8`: `32px`, `--space-10`: `40px`, `--space-12`: `48px`).
- **Radii:** `--radius-sm` (`4px`), `--radius-md` (`6px`), `--radius-lg` (`8px`), `--radius-xl` (`12px`), `--radius-full` (`9999px`).
- **Shadows:** `--shadow-sm` (subtle card lift), `--shadow-md` (dropdowns/popovers), `--shadow-lg` (modals).

---

## 5. Standard Shared Components (`src/app/shared/components/`)

| Selector | Responsibility | Standard Usage Notes |
| :--- | :--- | :--- |
| `<app-card>` | Content container with optional title/subtitle | Use for KPI cards, summary tables, and sectioned settings panels |
| `<app-button>` | Accessible button with `variant` (`primary`, `secondary`, `outline`, `danger`, `ghost`), `size` (`sm`, `md`, `lg`), and `[loading]` spinner | Includes `:focus-visible` outlines and disabled states |
| `<app-data-table>` | Standardized tabular display with loading, empty state, and alignment | Supports `TableColumn[]` formatters |
| `<app-pagination>` | Consistent page info and prev/next controls | Standard for all paged APIs |
| `<app-modal>` | Accessible modal shell (`role="dialog"`, `aria-modal="true"`) | `size`: `sm`, `md`, `lg`, `[closed]` event |
| `<app-confirm-dialog>` | Confirmation prompt for destructive/irreversible actions | Use instead of native `window.confirm()` |
| `<app-empty-state>` | Meaningful zero-data prompt with icon, title, and helpful guidance | Always guide user on next step (e.g., clear filters) |
| `<app-error-state>` | Inline failure state with retry CTA | Pair with actionable messages |
| `<app-alert>` | Inline contextual status banner (`success`, `warning`, `danger`, `info`) | Dismissible or persistent |
| `<app-breadcrumb>` | Location hierarchy indicator | Placed at top of workspace screens |
| `<app-input>`, `<app-select>`, `<app-textarea>` | Consistent labeled form fields with validation error display | Enforce `<label>` association and `aria-describedby` |
| `<app-loading-spinner>`, `<app-skeleton-loader>` | Busy feedback during async API calls | Never leave blank views during fetches |
| `<app-toast-container>` | Transient operation feedback | Bottom/top toast notifications driven by `ToastService` |

---

## 6. Localization, Currency & Microcopy Standards

1. **Currency Formatting:** Never hardcode `$` or `'USD'` in templates. Use the shared currency formatting pipe (`lmsCurrency`) which defaults to tenant/institutional configuration (`BDT` / `৳` or configured ISO currency) with consistent `1.2-2` decimal alignment.
2. **Human-Friendly Copy:**
   - Avoid robotic phrases like `"Operation executed successfully"` or `"Data not found"`.
   - Use domain-specific confirmation/empty-state phrasing: e.g. `"Book added to the catalog."`, `"No audit logs matched your selected filters. Try widening the date range or clearing filters."`
3. **Accessibility Baseline (WCAG 2.1 AA):**
   - Every `<button>` with only an icon MUST define `aria-label`.
   - Every dialog MUST declare `role="dialog"` and `aria-modal="true"`.
   - Sidebars (`position: sticky; top: 0; height: 100vh; overflow-y: auto`) never push main workspace content below the fold; route transitions reset viewport scroll to the top.
   - Breakpoints: Desktop (`>= 1024px`), Tablet (`768px–1023px`), Mobile (`<= 767px`, collapsible off-canvas sidebar).
