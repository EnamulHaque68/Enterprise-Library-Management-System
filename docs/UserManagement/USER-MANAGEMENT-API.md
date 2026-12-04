# User Management REST API Reference

## 1. API Endpoints Overview

All endpoints adhere to REST conventions, versioned under `/api/v1/`, and produce RFC 7807 `ProblemDetails` on error.

| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/users` | `Users.View` | Paginated and filtered user list |
| `GET` | `/api/v1/users/{id}` | `Users.View` | Detailed user profile with roles & permissions |
| `POST` | `/api/v1/users` | `Users.Create` | Create user directly |
| `PUT` | `/api/v1/users/{id}` | `Users.Edit` | Update user profile |
| `PATCH`| `/api/v1/users/{id}/status` | `Users.ManageStatus` | Activate / deactivate user account |
| `POST` | `/api/v1/users/{id}/roles` | `Users.AssignRole` | Assign role to user |
| `DELETE`| `/api/v1/users/{id}/roles/{roleId}`| `Users.AssignRole` | Revoke role from user |
| `GET` | `/api/v1/users/{id}/permissions` | `Users.View` | Get aggregated permissions for user |
| `GET` | `/api/v1/roles` | `Roles.View` | List system and custom roles |
| `GET` | `/api/v1/roles/{id}` | `Roles.View` | Role detail with mapped permissions |
| `POST` | `/api/v1/roles` | `Roles.Create` | Create custom tenant role |
| `PUT` | `/api/v1/roles/{id}` | `Roles.Edit` | Update custom role metadata |
| `DELETE`| `/api/v1/roles/{id}` | `Roles.Delete` | Delete unused custom role |
| `PUT` | `/api/v1/roles/{id}/permissions` | `Roles.AssignPermissions` | Update role permissions mapping |
| `GET` | `/api/v1/permissions` | `Roles.View` | Get all available system permissions |
| `GET` | `/api/v1/user-invitations` | `Invitations.View` | List pending and processed invitations |
| `POST` | `/api/v1/user-invitations` | `Invitations.Create` | Send registration invitation |
| `POST` | `/api/v1/user-invitations/accept` | Anonymous | Accept invitation and complete registration |
| `POST` | `/api/v1/user-invitations/{id}/revoke`| `Invitations.Revoke` | Revoke active invitation |

---

## 2. Request & Response Payloads

### 2.1 Create User Request (`POST /api/v1/users`)
```json
{
  "username": "patron.clark",
  "email": "clark@stanford.edu",
  "password": "SecurePassword123!",
  "firstName": "Clark",
  "lastName": "Kent",
  "phoneNumber": "+1-555-0199",
  "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "roleIds": [
    "20000000-0000-0000-0000-000000000004"
  ]
}
```

### 2.2 User Detail Response
```json
{
  "id": "e4f8d220-40e9-4e78-8318-74bc8447b859",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "username": "patron.clark",
  "email": "clark@stanford.edu",
  "firstName": "Clark",
  "lastName": "Kent",
  "phoneNumber": "+1-555-0199",
  "isActive": true,
  "emailConfirmed": true,
  "accessFailedCount": 0,
  "lockoutEnabled": true,
  "lockoutEndUtc": null,
  "lastLoginAtUtc": null,
  "createdAtUtc": "2026-11-26T15:00:00Z",
  "lastModifiedAtUtc": null,
  "roles": [
    "Member"
  ],
  "permissions": [
    "Catalog.View",
    "Reservations.Manage"
  ]
}
```
