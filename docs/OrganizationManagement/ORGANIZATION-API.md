# Organization REST API Catalogue
## Enterprise Multi-Tenant Library Management System (Module M03)

---

## 1. Authentication & Security Headers

All organizational endpoints require Bearer JWT authentication and tenant identification:
- `Authorization: Bearer <Token>`
- `X-Tenant-Id: <Tenant-Guid>` (Optional for tenant-scoped users, required for cross-tenant super-admin contexts)
- `X-Correlation-Id: <UUID>` (Optional, auto-generated if absent)

---

## 2. Institutions Endpoints

### 2.1 List Institutions
- **Endpoint**: `GET /api/v1/institutions`
- **Permission**: `Institutions.View`
- **Query Parameters**:
  - `pageNumber` (int, default 1)
  - `pageSize` (int, default 20)
  - `search` (string, optional: searches name, code, email, city)
  - `status` (string, optional: `Active`, `Inactive`, `Suspended`)
- **Response**: `200 OK` (`PagedList<InstitutionDto>`)

### 2.2 Get Institution By Id
- **Endpoint**: `GET /api/v1/institutions/{id}`
- **Permission**: `Institutions.View`
- **Response**: `200 OK` (`InstitutionDetailsDto`) | `404 Not Found`

### 2.3 Create Institution
- **Endpoint**: `POST /api/v1/institutions`
- **Permission**: `Institutions.Create`
- **Body**: `CreateInstitutionRequest`
- **Response**: `201 Created` (`InstitutionDetailsDto`) | `409 Conflict` (Duplicate Code)

### 2.4 Update Institution
- **Endpoint**: `PUT /api/v1/institutions/{id}`
- **Permission**: `Institutions.Update`
- **Body**: `UpdateInstitutionRequest`
- **Response**: `200 OK` (`InstitutionDetailsDto`) | `400 BadRequest` | `404 Not Found`

### 2.5 Delete Institution
- **Endpoint**: `DELETE /api/v1/institutions/{id}`
- **Permission**: `Institutions.Delete`
- **Response**: `204 NoContent` | `409 Conflict` (Institution has child libraries)

### 2.6 Change Status
- **Endpoint**: `PATCH /api/v1/institutions/{id}/status`
- **Permission**: `Institutions.Update`
- **Body**: `{ "status": "Suspended" }`
- **Response**: `204 NoContent`

---

## 3. Libraries Endpoints

### 3.1 List Libraries
- **Endpoint**: `GET /api/v1/libraries`
- **Permission**: `Libraries.View`
- **Query Parameters**: `pageNumber`, `pageSize`, `search`, `institutionId`, `type`, `status`
- **Response**: `200 OK` (`PagedList<LibraryDto>`)

### 3.2 Get Library By Id
- **Endpoint**: `GET /api/v1/libraries/{id}`
- **Permission**: `Libraries.View`
- **Response**: `200 OK` (`LibraryDetailsDto`) | `404 Not Found`

### 3.3 Create Library
- **Endpoint**: `POST /api/v1/libraries`
- **Permission**: `Libraries.Create`
- **Body**: `CreateLibraryRequest`
- **Response**: `201 Created` (`LibraryDetailsDto`) | `404 Not Found` (Institution not found) | `409 Conflict`

### 3.4 Update Library
- **Endpoint**: `PUT /api/v1/libraries/{id}`
- **Permission**: `Libraries.Update`
- **Response**: `200 OK` (`LibraryDetailsDto`)

### 3.5 Delete Library
- **Endpoint**: `DELETE /api/v1/libraries/{id}`
- **Permission**: `Libraries.Delete`
- **Response**: `204 NoContent` | `409 Conflict` (Library has child branches)

---

## 4. Branches Endpoints

### 4.1 List Branches
- **Endpoint**: `GET /api/v1/branches`
- **Permission**: `Branches.View`
- **Query Parameters**: `pageNumber`, `pageSize`, `search`, `libraryId`, `institutionId`, `isMainBranch`, `status`
- **Response**: `200 OK` (`PagedList<BranchDto>`)

### 4.2 Get Branch By Id
- **Endpoint**: `GET /api/v1/branches/{id}`
- **Permission**: `Branches.View`
- **Response**: `200 OK` (`BranchDetailsDto`) with OperatingHours & Locations

### 4.3 Create Branch
- **Endpoint**: `POST /api/v1/branches`
- **Permission**: `Branches.Create`
- **Response**: `201 Created` (`BranchDetailsDto`)

### 4.4 Update Operating Hours
- **Endpoint**: `PUT /api/v1/branches/{id}/operating-hours`
- **Permission**: `Branches.ManageHours`
- **Response**: `200 OK` (`BranchDetailsDto`)

---

## 5. Organization Hierarchy Endpoint

### 5.1 Get Hierarchy Tree
- **Endpoint**: `GET /api/v1/organization/hierarchy`
- **Permission**: `Organization.ViewHierarchy`
- **Query Parameters**: `institutionId` (optional filter for single institution subtree)
- **Response**: `200 OK` (`OrganizationHierarchyDto`)
