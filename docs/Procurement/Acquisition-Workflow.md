# Acquisition Request Workflow

## 1. Overview
The Acquisition Request workflow enables librarians, faculty liaisons, and branch supervisors to propose books, textbooks, and multimedia titles for institutional acquisition.

---

## 2. Workflow Architecture

```mermaid
sequenceDiagram
    autonumber
    actor Librarian as Requesting Librarian
    participant API as Procurement API
    participant Service as ProcurementService
    participant DB as SQL Server (procurement.PurchaseRequests)
    actor Approver as Acquisition Director

    Librarian->>API: POST /api/v1/procurement/requests
    API->>Service: CreatePurchaseRequestAsync(request)
    Service->>DB: Insert PurchaseRequest (Status: 'Pending', RequestedBy: User)
    DB-->>Service: Saved (pr.Id)
    Service-->>API: 201 Created (PurchaseRequestDto)
    API-->>Librarian: Request Awaiting Approval

    Approver->>API: POST /api/v1/procurement/requests/{id}/review
    API->>Service: ReviewPurchaseRequestAsync(id, reviewDto)
    Note over Service: Enforce Separation of Duties:<br/>Approver != Requester
    alt Same User (Self-Approval Attempt)
        Service-->>API: Failure: Procurement.CannotApproveOwnRequest
        API-->>Approver: 400 Bad Request
    else Authorized Peer Review
        Service->>DB: Update Status = 'Approved' or 'Rejected', ReviewNotes
        Service-->>API: Success (PurchaseRequestDto)
        API-->>Approver: 200 OK
    end
```

---

## 3. Business Policies & Rules

| Policy Code | Rule Description | Enforcement |
| :--- | :--- | :--- |
| **BR-ACQ-01** | Quantity must be positive ($> 0$). | Validated server-side on creation and edit. |
| **BR-ACQ-02** | Branch validation: Requested branch must exist in the active tenant. | Verified against `library.Branches`. |
| **BR-ACQ-03** | Separation of duties: A requester cannot review or approve their own purchase request. | Server-side validation comparing `RequestedBy` with `ICurrentUser.UserId` / `Username`. |
| **BR-ACQ-04** | State lock: Once a request transitions out of `Pending` status, title/qty modifications are blocked. | Checked in `UpdatePurchaseRequestAsync`. |
| **BR-ACQ-05** | Conversion to PO: When a request is included in a Purchase Order, its status transitions to `Ordered` and links to `PurchaseOrderId`. | Handled atomically during PO creation. |
