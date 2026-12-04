# File Storage Architecture
## Enterprise Multi-Tenant Library Management System

---

## 1. Storage Design & Directory Partitioning

The digital library implements private local filesystem storage abstracted behind `IFileStorageService`. To guarantee absolute data isolation and prevent unauthorized static execution, all digital files are kept outside the web root (`wwwroot`) in the server's private data storage directory:

```
<ContentRoot>/App_Data/Storage/
  ├── {TenantId-Alpha}/
  │     └── digital/
  │           ├── 1a2b3c4d..._calculus_early_transcendentals.pdf
  │           └── 8f7e6d5c..._quantum_mechanics_lecture.mp3
  └── {TenantId-Beta}/
        └── digital/
              └── 9a8b7c6d..._institutional_annual_report_2025.pdf
```

---

## 2. Directory Traversal Defense

Path traversal attacks (e.g. `../../etc/passwd` or `..\..\..\Windows\System32\cmd.exe`) are mitigated through multi-layered checks:

1. **Category Sanitization**:
   - `category` parameters are stripped of illegal filesystem characters, path separators (`/`, `\`), and null bytes.
2. **GUID Prefixing & Filename Stripping**:
   - The user-supplied filename is passed through `Path.GetFileName()` to strip all directory markers.
   - Files are stored on disk with a high-entropy 32-character GUID prefix:
     `$"{Guid.NewGuid():N}_{sanitizedOriginalName}"`.
3. **Canonical Boundary Validation**:
   - The resolved absolute target path is validated with `Path.GetFullPath()`.
   - The system asserts that `fullPath.StartsWith(_baseStoragePath, StringComparison.OrdinalIgnoreCase)`.
   - Any path escaping the base storage root raises an immediate `InvalidOperationException` and logs a high-severity security audit event.

---

## 3. Storage Key Contract

Files are referenced exclusively by their relative `StorageKey`:
`"{tenantId:D}/{category}/{safeFileName}"`

When retrieving or deleting a file:
- Any `StorageKey` containing `..`, `:`, or directory separators other than `/` is rejected before filesystem access.
- The path is combined with `_baseStoragePath` and verified against directory traversal boundaries.
