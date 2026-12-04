# Public Availability Design Guide
## Real-Time Inventory Aggregation & Shelf Location Mapping

---

## 1. Availability Computation Model

In the Public OPAC, copy availability is computed dynamically at the branch level. This prevents race conditions and ensures patrons see real-time shelf status across the institutional network.

```mermaid
flowchart TD
    BookQuery["Book Record (BookId)"] --> CopiesQuery["Query Active Copies (BookCopies)"]
    CopiesQuery --> FilterStatus["Filter: IsActive == true && !IsDeleted"]
    
    subgraph BranchAggregation ["Branch-Level Aggregation"]
        FilterStatus --> GroupBranch["GroupBy(c => c.BranchId)"]
        GroupBranch --> TotalCount["TotalCopies = count"]
        GroupBranch --> AvailCount["AvailableCopies = count(Status == 'Available')"]
        GroupBranch --> LoanCount["OnLoanCopies = count(Status in ['Issued', 'OnLoan'])"]
        GroupBranch --> ResCount["ReservedCopies = count(Status == 'Reserved')"]
        GroupBranch --> RefCount["ReferenceOnlyCopies = count(Condition == 'Reference' or Status == 'ReferenceOnly')"]
    end

    subgraph PublicCopyItemMapping ["Public Copy Item Mapping"]
        GroupBranch --> ShelfLoc["LocationShelf = Location.Name + ' (' + Location.Aisle + ')'"]
        ShelfLoc --> PublicCopyDto["PublicCopyItemDto: Barcode, Shelf, Status, Condition"]
    end

    BranchAggregation --> BranchDto["PublicBranchAvailabilityDto"]
    PublicCopyItemMapping --> BranchDto
    BranchDto --> BookDetailDto["PublicBookDetailDto.Branches"]
```

---

## 2. Availability Metrics Definition

For each branch holding copies of a book, the following aggregate metrics are calculated:

1. **Total Copies (`TotalCopies`)**:
   Total number of non-deleted, active physical inventory copies stationed at this branch.
2. **Available Copies (`AvailableCopies`)**:
   Copies with `Status == "Available"`. These can be borrowed immediately or held by patrons.
3. **On Loan Copies (`OnLoanCopies`)**:
   Copies currently checked out by members (`Status in ["Issued", "OnLoan"]`). Due dates and borrower identities are withheld.
4. **Reserved Copies (`ReservedCopies`)**:
   Copies held on reservation shelves awaiting patron pickup (`Status == "Reserved"`).
5. **Reference Only Copies (`ReferenceOnlyCopies`)**:
   Non-circulating copies restricted to in-library reading room usage (`Condition == "Reference"` or `Status == "ReferenceOnly"`).

---

## 3. Physical Shelf Location Guidance

To help patrons locate books on physical shelves, `LocationShelf` combines the room/floor and aisle identifiers from the `Location` entity:
```csharp
LocationShelf = c.Location != null
    ? (!string.IsNullOrEmpty(c.Location.Aisle) ? $"{c.Location.Name} ({c.Location.Aisle})" : c.Location.Name)
    : null;
```
Example outputs:
- `"2nd Floor Main Stacks (Aisle 4B)"`
- `"Science Reading Room (Shelf S-12)"`
- `"Reference Section"`

---

## 4. Availability Visual Badging Matrix

The Angular frontend applies clear visual cues to guide visitors:
- **Green Badge (`#dcfce7` / `#166534`)**: `AvailableCopies > 0` ("X of Y Copies Available")
- **Amber/Red Badge (`#fee2e2` / `#991b1b`)**: `AvailableCopies == 0 && TotalCopies > 0` ("All Y Copies On Loan")
- **Gray Badge**: `TotalCopies == 0` ("No Physical Copies Allocated")
