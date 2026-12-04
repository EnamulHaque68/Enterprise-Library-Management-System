# ADR-009: Angular Frontend Architecture

- **Status**: Accepted
- **Requirements Affected**: NFR-013, NFR-014.
- **Context**: The client UI must provide four distinct user experiences (Super Admin, Institution Admin, Librarian, Member/Public OPAC).
- **Problem**: Monolithic Angular modules (`NgModule`) create large bundle sizes and slow initial page loads.
- **Decision**: Use **Angular 21+** with **100% Standalone Components**, **Angular Signals** for reactive state, lazy-loaded feature routes, and 5 dedicated layout shells.
- **Alternatives Considered**: Traditional NgModules; React; Vue.js.
- **Consequences**:
  - *Positive*: Fast tree-shaking and bundle optimization; clean separation of public OPAC from authenticated staff views; modern reactivity.
  - *Risks*: Learning curve for Angular Signals.
