# External Integrations & Data Exchange Architecture Guide (Module M24)

## 1. Overview & Objective
Module M24 establishes standard interfaces and security boundaries for external data exchange, peripheral hardware, notification providers, payment gateways, bibliographic enrichment APIs, and outbound webhooks.

## 2. Integrated Provider Ecosystem
The system delivers out-of-the-box abstractions and tenant configurations for 6 standard provider classes:
1. **Barcode / QR Scanner (`BarcodeScanner`)**:
   - Provider: `KeyboardWedge` (compatible with standard USB HID/Bluetooth optical scanners).
   - Instant input capture, zero-latency local loopback validation, accession number translation.
2. **Transactional Email Provider (`EmailProvider`)**:
   - Provider: `SMTP` / SendGrid.
   - Configurable host, port, credentials, and SSL encryption for patron receipts, overdue alerts, and account notifications.
3. **SMS Gateway (`SmsGateway`)**:
   - Provider: `Twilio`.
   - International E.164 phone formatting, SMS delivery of reservation ready notices, and 2FA codes.
4. **Payment Gateway (`PaymentGateway`)**:
   - Provider: `Stripe`.
   - Tokenized credit card processing for fine payment, membership renewals, and library donations.
5. **Bibliographic Metadata Provider (`MetadataProvider`)**:
   - Provider: `OpenLibrary`.
   - Automated ISBN catalog enrichment (title, authors, publisher, year, subjects, covers) with graceful fallback resilience.
6. **Outbound Event Webhooks (`Webhooks`)**:
   - Provider: `GenericWebhook`.
   - Real-time event notifications with cryptographic payload verification.

## 3. Webhook Security: HMAC-SHA256 Signature
To prevent spoofing and tampering, all outgoing webhook HTTP POST requests include an HMAC-SHA256 signature header:
```http
POST /api/webhook-receiver HTTP/1.1
Host: external-partner.org
Content-Type: application/json; charset=utf-8
X-LMS-Signature: 7f83b1657ff1fc53b92dc18148a1d65dfc2d4b1fa3d677284addd200126d9069

{
  "eventType": "BookCheckedOut",
  "tenantId": "c5f59048-c89b-432d-82d2-23f46f4eb273",
  "timestamp": "2026-11-28T10:30:00Z",
  "data": { "loanId": "...", "barcode": "..." }
}
```
Receivers verify authenticity using the shared tenant webhook secret.

## 4. Bulk Import Architecture & Conflict Policies
The Bulk Data Import workflow (`/api/v1/imports`) uses a 3-step staged pipeline:
1. **Upload & Validate**:
   - File format check (`.csv`), size validation (up to 50MB).
   - Mandatory header verification (`Title`, `ISBN` for books; `FirstName`, `LastName`, `Email` for members).
   - Row-level linting and duplicate detection.
2. **Preview**:
   - Returns metadata summary: `totalRows`, `validRows`, `invalidRows`, sample row dictionaries, and explicit error list (`rowNumber`, `fieldName`, `errorMessage`, `severity`).
3. **Execution with Conflict Policies**:
   - `RejectOnDuplicate`: Rejects the batch if any row violates uniqueness.
   - `SkipDuplicates`: Safely imports all valid non-conflicting rows, ignoring duplicates.
   - `UpdateExisting`: Matches on unique natural key (ISBN, MembershipNumber, Barcode) and updates record fields.

## 5. Bulk Export & CSV Formula Injection Protection
To counter Spreadsheet Formula Injection (OWASP Top 10 client threat vector), all generated CSV cells are sanitized:
- Cells whose string representation starts with `= `, `+`, `-`, `@`, `\t`, or `\r` have a single apostrophe (`'`) prepended.
- This forces spreadsheet software (Microsoft Excel, LibreOffice Calc, Google Sheets) to treat the cell as raw text rather than an executable DDE/macro command.
- Expiring Download Links: Export files are saved to secure tenant storage and expire automatically after 24 hours. A background worker sweeps and purges expired artifacts.
