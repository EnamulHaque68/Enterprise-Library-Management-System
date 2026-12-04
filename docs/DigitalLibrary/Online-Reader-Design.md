# Online Reader & Media Viewer Design
## Enterprise Multi-Tenant Library Management System

---

## 1. Overview & Streaming Architecture

The Online Reader allows patrons to read e-books, preview documents, and stream multimedia content directly in their browser without downloading raw binary files to local disk.

```mermaid
flowchart LR
    ClientBrowser["Browser / Mobile Client\n(Angular Viewer Modal)"]
    Controller["GET /api/v1/digital-resources/{id}/view"]
    Policy["Access Policy Verification & Counter++"]
    Storage["IFileStorageService.GetFileAsync()"]
    StreamChunk["HTTP Range Streaming\n(206 Partial Content / 200 OK)"]

    ClientBrowser -->|GET with optional Range header| Controller
    Controller --> Policy
    Policy --> Storage
    Storage --> StreamChunk
    StreamChunk -->|Inline Content-Disposition| ClientBrowser
```

---

## 2. Format-Specific Reader Rendering

The frontend reader inspects `fileFormat` and adapts the viewer layout accordingly:

| Format | Viewer Technology | Description |
| :--- | :--- | :--- |
| **PDF** | Embedded Sandboxed `<iframe>` / Object | Native browser PDF viewer with zoom, table of contents, and search. |
| **TXT** | Text Stream / Monospace Preformatted Box | Clean typography reader for electronic manuscripts and ASCII docs. |
| **MP3** | HTML5 `<audio controls>` | Audio player for audiobooks and educational lectures with seek bar. |
| **MP4** | HTML5 `<video controls>` | Video player with full-screen support and variable playback speed. |
| **JPG / PNG** | Image Viewer with Responsive Scaling | Visual asset preview for manuscripts, maps, and photographs. |
| **EPUB / DOCX** | External Reader Launch / Download | Patrons are prompted to download for local reader applications. |

---

## 3. HTTP Range Processing (RFC 7233)

Streaming multimedia and large PDF files utilizes ASP.NET Core range processing:
```csharp
Response.Headers.Append("Content-Disposition", $"inline; filename=\"{file.OriginalFileName}\"");
return File(file.Stream, file.ContentType, enableRangeProcessing: true);
```
- Supports `206 Partial Content` responses.
- Allows clients to jump to specific timestamps in audio/video without buffering the entire media stream.
- Supports PDF page-at-a-time lazy loading in modern browsers.
