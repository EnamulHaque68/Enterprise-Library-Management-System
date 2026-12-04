# Requisition & Approval Workflow

## 1. Overview
This guide details the governance, role-based approval gates, and separation-of-duties enforcement for book procurement requisitions.

---

## 2. Multi-Level Approval Governance

```mermaid
flowchart TD
    Start([Initiate Requisition]) --> Draft[Create / Edit Request]
    Draft --> Submit[Submit for Approval: Status 'Pending']
    Submit --> ReviewCheck{Reviewer Check}
    
    ReviewCheck -- "Reviewer == Requester" --> Block[Reject: Separation of Duties Violation]
    ReviewCheck -- "Reviewer != Requester" --> Decision{Director Decision}
    
    Decision -- "Approve" --> Approved[Status: 'Approved']
    Decision -- "Reject" --> Rejected[Status: 'Rejected']
    
    Approved --> Order[Convert into Purchase Order Item]
    Order --> Ordered[Status: 'Ordered']
```

---

## 3. Separation of Duties Enforcement
The Master SRS explicitly demands separation of duties for financial commitments:
- **Requester Attribution**: When an acquisition request is created, `RequestedBy` captures the authenticated user's ID or unique username.
- **Reviewer Evaluation**: When reviewing (`/requests/{id}/review`), the backend compares `pr.RequestedBy` against `ICurrentUser.UserId` and `ICurrentUser.Username`.
- **Enforcement Code**:
  ```csharp
  if (!string.IsNullOrWhiteSpace(pr.RequestedBy) &&
      (string.Equals(pr.RequestedBy, _currentUser.UserId?.ToString(), StringComparison.OrdinalIgnoreCase) ||
       string.Equals(pr.RequestedBy, _currentUser.Username, StringComparison.OrdinalIgnoreCase)))
  {
      return Result.Failure<PurchaseRequestDto>(
          Error.Validation("Procurement.CannotApproveOwnRequest", 
          "Users cannot review or approve their own purchase requests. Separation of duties is required."));
  }
  ```
- **Audit Ledger**: The reviewer's identity (`ReviewedBy`), timestamp (`ReviewDateUtc`), and justification comments (`ReviewNotes`) are permanently attached to the request record.
