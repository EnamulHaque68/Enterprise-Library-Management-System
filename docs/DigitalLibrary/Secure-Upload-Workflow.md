# Secure Upload Workflow
## Enterprise Multi-Tenant Library Management System

---

## 1. Upload Workflow Sequence

The system enforces a strict upload pipeline ensuring that corrupt, malicious, or disguised files are intercepted before persistence.

```mermaid
sequenceDiagram
    autonumber
    actor Staff as Library Staff
    participant Api as DigitalResourcesController
    participant Service as DigitalLibraryService
    participant Storage as LocalFileStorageService
    participant Disk as Private Disk Storage
    participant Db as LmsDbContext (SQL Server)

    Staff->>Api: POST /api/v1/digital-resources/{id}/upload (multipart/form-data)
    Api->>Service: UploadFileAsync(id, fileName, contentType, stream)
    
    Service->>Db: Verify Resource exists in TenantContext
    Db-->>Service: DigitalResource entity
    
    Service->>Storage: IsAllowedExtension(ext)
    Note over Service,Storage: Check whitelist (PDF, EPUB, DOCX, TXT, MP3, MP4, JPG, PNG)
    
    Service->>Storage: ValidateFileSignature(ext, stream)
    Note over Storage: Read magic bytes & reset stream position
    
    alt Signature Mismatch
        Service-->>Api: Error.Validation("InvalidSignature")
        Api-->>Staff: 400 Bad Request
    else Signature Valid
        Service->>Storage: SaveFileAsync(tenantId, "digital", fileName, contentType, stream)
        Storage->>Disk: Stream to disk & compute SHA256 (Enforce 50MB limit)
        Disk-->>Storage: StoredFileResult(Key, Size, SHA256)
        
        Service->>Db: Update resource (StorageKey, Size, SHA256, Format, LastModified)
        Db-->>Service: Saved
        Service-->>Api: DigitalResourceDetailDto
        Api-->>Staff: 200 OK (Uploaded)
    end
```

---

## 2. Cryptographic File Signatures (Magic Bytes)

The system validates the initial byte sequences of uploaded streams:

| Format | Extension | Magic Bytes / Header Signature | Hex Representation |
| :--- | :--- | :--- | :--- |
| **PDF** | `.pdf` | `%PDF` | `25 50 44 46` |
| **EPUB** | `.epub` | `PK\x03\x04` (Zip archive) | `50 4B 03 04` |
| **DOCX** | `.docx` | `PK\x03\x04` (Zip container) | `50 4B 03 04` |
| **PNG** | `.png` | `\x89PNG\r\n\x1a\n` | `89 50 4E 47` |
| **JPEG** | `.jpg`, `.jpeg` | `\xFF\xD8\xFF` | `FF D8 FF` |
| **MP3** | `.mp3` | `ID3` tag or MPEG frame sync | `49 44 33` or `FF FB` |
| **MP4** | `.mp4` | `ftyp` box at offset 4 | `66 74 79 70` |
| **TXT** | `.txt` | Plain text (zero null bytes) | No binary `0x00` |

---

## 3. Streaming SHA256 Computation & Size Limit

Files are streamed in 80 KB chunks. As chunks are read and written to disk, the `System.Security.Cryptography.SHA256` hash is accumulated without buffering the entire 50 MB file in RAM. If the byte counter exceeds 52,428,800 bytes (50 MB), the stream is terminated, the partial file deleted, and an exception thrown.
