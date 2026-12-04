# Database Entity Inventory

## 1. Inventory Summary

This catalog outlines all domain entities implemented in the LMS database foundation across all 16 relational schemas.

---

## 2. Comprehensive Schema & Entity Matrix

### Schema: `platform`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Tenant`** | `BaseEntity` | `Id` (GUID) | N/A (Platform Master) | Tenant institution record with domain and plan parameters |
| **`Subscription`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Subscription tier, billing cycle, pricing, and active period |
| **`JobExecutionLog`** | `BaseEntity` | `Id` (GUID) | N/A (Platform Log) | Background worker and outbox execution telemetry |

### Schema: `identity`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`User`** | `BaseEntity` | `Id` (GUID) | `TenantId` (Nullable GUID) | User credentials, contact info, and tenant assignment |
| **`Role`** | `BaseEntity` | `Id` (GUID) | `TenantId` (Nullable GUID) | System and tenant-custom role definitions |
| **`Permission`** | `BaseEntity` | `Id` (GUID) | N/A (Global Master) | Granular permission catalog codes |
| **`UserRole`** | `IEntity` | Composite `(UserId, RoleId)` | `TenantId` (Nullable GUID) | User to Role association |
| **`RolePermission`** | `IEntity` | Composite `(RoleId, PermissionId)` | N/A | Role to Permission privilege matrix |
| **`RefreshToken`** | `BaseEntity` | `Id` (GUID) | N/A (User Link) | Cryptographic refresh tokens for JWT session rotation |

### Schema: `library`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Institution`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Root institutional identity |
| **`Library`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Library facilities within an institution |
| **`Branch`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Physical branches and operating points |
| **`Location`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Floor, room, aisle, and section shelf locations |
| **`OperatingHour`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Weekly operating schedules and opening hours |

### Schema: `catalog`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Book`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Master bibliographic title and ISBN records |
| **`Author`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Author bio and attribution metadata |
| **`BookAuthor`** | `IEntity` | Composite `(BookId, AuthorId)` | N/A | Book-author mapping and contribution role |
| **`Publisher`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Publishing house metadata |
| **`Category`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Hierarchical category classifications |
| **`Classification`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | DDC / LCC / UDC catalog classification schemes |
| **`Subject`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Subject authority control headings |

### Schema: `inventory`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`BookCopy`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Physical book holding, barcode, accession number |
| **`CopyStatusHistory`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Lifecycle transition log (Available, Issued, Maintenance) |
| **`StocktakeSession`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Physical inventory audit sessions |
| **`StocktakeItem`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Barcode scans and audit discrepancies |

### Schema: `members`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Member`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Patron demographics, membership number, balance |
| **`LibraryCard`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Physical / virtual patron library card credentials |
| **`MemberStatusHistory`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Audit trail of member status changes |

### Schema: `membership`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`MembershipType`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Patron categories (Student, Faculty, Standard) |
| **`BorrowingPolicy`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Loan periods, max renewals, and fine rates |

### Schema: `circulation`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Loan`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Circulation checkout loan records |
| **`LoanRenewal`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Loan extension and renewal history |
| **`ReturnInspection`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Return condition and damage assessment records |

### Schema: `reservations`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Reservation`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Title waitlist queue requests |
| **`ReservationHold`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Physical copy holds awaiting patron pickup |

### Schema: `finance`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`FineCharge`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Overdue, damage, or replacement fee assessments |
| **`Payment`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Patron payment receipts and transaction records |
| **`PaymentAllocation`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Settlement breakdown linking payment to charges |
| **`FineAdjustment`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Administrative waiver or discount audit records |

### Schema: `procurement`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`Vendor`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Book jobbers and publisher vendor profiles |
| **`PurchaseRequest`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Acquisition purchase requisitions |
| **`PurchaseOrder`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Commercial purchase orders |
| **`PurchaseOrderItem`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Line items on purchase orders |
| **`GoodsReceipt`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Receiving notes and shipment manifests |

### Schema: `communication`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`NotificationRecord`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Outbound notices (due date, hold ready, overdue) |
| **`NotificationTemplate`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Parametric message templates |

### Schema: `digital`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`DigitalResource`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | E-books, audiobooks, PDF digital holdings |
| **`DigitalAccessLog`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Patron digital view and download audit events |

### Schema: `events`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`LibraryEvent`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Public workshops, author talks, reading sessions |
| **`EventRegistration`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Patron event signups and attendance records |

### Schema: `audit`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`AuditLog`** | `BaseEntity` | `Id` (GUID) | `TenantId` (Nullable GUID) | Immutable audit log of entity modifications |

### Schema: `settings`
| Entity | Base Class | Primary Key | Partition Key | Description |
| :--- | :--- | :--- | :--- | :--- |
| **`SystemSetting`** | `BaseTenantEntity` | `Id` (GUID) | `TenantId` (GUID) | Key-value tenant policy and system preferences |
