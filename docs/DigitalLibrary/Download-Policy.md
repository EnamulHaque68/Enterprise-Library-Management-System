# Download Policy & Controlled Distribution
## Enterprise Multi-Tenant Library Management System

---

## 1. Controlled Digital Distribution

Unlike public web links, digital resource downloads are strictly managed through server-mediated authorization gates.

### 1. Enforcement of `IsDownloadAllowed`
- When `IsDownloadAllowed == false`:
  - Patrons can view or stream content online via the embedded reader.
  - Direct download endpoint `GET /api/v1/digital-resources/{id}/download` returns `403 Forbidden` with error code `DigitalResource.DownloadNotAllowed`.
  - The attempt is recorded in `DigitalAccessLogs` with `Outcome = "Denied"` and `DenialReason = "Download is disabled for this resource"`.
  - Staff members with administrative permissions (`Permissions.Digital.Manage`) can bypass this restriction for maintenance.

### 2. Download Quota Enforcement (`MaxDownloadCount`)
- Institutions with publisher licensing terms restricting simultaneous or total downloads can set `MaxDownloadCount`.
- When `resource.DownloadCount >= resource.MaxDownloadCount`:
  - Subsequent download requests return `400 Validation Error` with error code `DigitalResource.DownloadLimitReached`.
  - Patrons are directed to use the online reader or contact library staff.

---

## 2. Attachment Content-Disposition

Download requests instruct the client browser to save the asset locally with its canonical original filename:
```csharp
return File(file.Stream, file.ContentType, file.OriginalFileName, enableRangeProcessing: true);
```
- Content-Disposition: `attachment; filename="<original_name>"`
- The internal server storage path or GUID prefix is never exposed to the patron.
