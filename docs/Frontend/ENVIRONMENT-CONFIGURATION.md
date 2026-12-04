# Environment Configuration Guide
**Library Management System (LMS) — Enterprise Edition**
*Document Version: 1.0.0 | Phase: 04 (Angular Frontend Foundation)*

---

## 1. Environments Topology

```text
src/environments/
├── environment.ts                 # Default development configuration
├── environment.development.ts     # Local dev server overrides
└── environment.production.ts      # Production container build
```

---

## 2. Configuration Settings

| Setting | Development (`environment.ts`) | Production (`environment.production.ts`) | Description |
| :--- | :--- | :--- | :--- |
| `production` | `false` | `true` | Enables Angular production compiler optimizations |
| `apiUrl` | `http://localhost:5000/api/v1` | `/api/v1` | Backend REST API base address |
| `appName` | `Enterprise LMS (Dev)` | `Enterprise LMS` | Application title display |
| `version` | `1.0.0-dev` | `1.0.0` | Semantic version string |
| `defaultTenantId` | `null` | `null` | Reserved for tenant bootstrapping |
