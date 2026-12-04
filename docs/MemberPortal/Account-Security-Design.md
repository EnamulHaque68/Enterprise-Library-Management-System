# Account Security Design

## 1. Overview
The Account Security module (`/member/security`) provides patrons with self-service credential management, password update workflows, session awareness, and cybersecurity guidance tailored for institutional library environments.

---

## 2. Password Policy & Complexity Rules

The portal enforces rigorous password policies to prevent credential stuffing and brute-force compromise:

- **Minimum Length**: At least 8 characters.
- **Character Diversity**: Must contain at least:
  - 1 uppercase letter (`A-Z`)
  - 1 lowercase letter (`a-z`)
  - 1 numerical digit (`0-9`)
  - 1 non-alphanumeric special character (`!@#$%^&*`, etc.)
- **Password Confirmation**: New password and confirmation must match identically prior to form dispatch.
- **Current Password Verification**: The patron's existing password must be verified by `IAuthService` before updating the hash in the database.

---

## 3. Threat Mitigation & Patron Guidance

The portal UI displays proactive guidance on safeguarding patron accounts:
1. **Shared Workstations**: Explicit sign-out reminders when using campus public access terminals (OPAC kiosks).
2. **Barcode & PIN Security**: Guidance cautioning that the digital barcode represents legal borrowing authority at physical self-checkout kiosks.
3. **Multi-Tenant Safeguards**: Explanation that patron data is cryptographically and logically isolated from other institutions on the multi-tenant SaaS platform.
