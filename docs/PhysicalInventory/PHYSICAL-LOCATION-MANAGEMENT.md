# Physical Location Management
## Enterprise Multi-Tenant Library Management System (Module M05)

---

## 1. Location Hierarchy

Physical shelving locations are modeled in the `library.Locations` table and associated with specific branches:

$$\text{Tenant} \longrightarrow \text{Institution} \longrightarrow \text{Library} \longrightarrow \text{Branch} \longrightarrow \text{Physical Location (Shelf / Aisle / Room)}$$

### Location Properties:
- `BranchId`: Mandatory parent branch.
- `Code`: Short identifier unique within the branch (e.g. `SHELF-A1`).
- `Name`: Descriptive label (e.g. `Computer Science Section Shelf A1`).
- `Floor`: Optional level designation (e.g. `2nd Floor`).
- `Aisle`: Optional aisle designation (e.g. `Aisle 4`).
- `Room`: Optional room designation (e.g. `Stack Room 204`).

---

## 2. Distinction from Classification Code

It is vital to distinguish between:
- **Classification / Call Number (`catalog.Books.ClassificationNumber`)**: Intellectual classification (e.g. DDC `005.133` for C#).
- **Physical Location (`library.Locations.Code`)**: The physical coordinates where the item sits (e.g. `2nd Floor, Aisle 3, Shelf B4`).

---

## 3. Location Protection Rules

1. **Deletion Guard**: A location cannot be deleted while physical book copies are actively assigned to it (`Error.Validation("Location.HasCopies")`).
2. **Cross-Branch Guard**: A copy cannot be assigned to a location that belongs to a different branch.
