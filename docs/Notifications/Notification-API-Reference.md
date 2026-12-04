# Notification API Reference
## Module M13: Notification, SignalR & Background Worker

### 1. Overview
Base URL: `/api/v1/notifications`  
Authentication: Bearer JWT Token (`Authorization: Bearer <token>`)

---

### 2. Endpoints Reference

#### 2.1 Get Notifications (Paged & Filtered)
- **Method**: `GET /api/v1/notifications`
- **Permissions**: `Notifications.View` (or authenticated patron for their own notices)
- **Query Parameters**:
  - `userId` (GUID, optional)
  - `memberId` (GUID, optional)
  - `type` (string, optional: `DueReminder`, `OverdueNotice`, `HoldAvailable`, `FineAlert`, `SystemAlert`)
  - `channel` (string, optional: `InApp`, `Email`, `SMS`)
  - `status` (string, optional: `Pending`, `Sent`, `Failed`)
  - `isRead` (bool, optional)
  - `searchTerm` (string, optional)
  - `pageNumber` (int, default: 1)
  - `pageSize` (int, default: 20)
- **Response**: `200 OK`
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "userId": "d290f1ee-6c54-4b01-90e6-d701748f0851",
      "memberId": "e391f1ee-6c54-4b01-90e6-d701748f0852",
      "type": "DueReminder",
      "channel": "InApp",
      "recipient": "member@library.org",
      "subject": "Book Due Tomorrow",
      "body": "Your borrowed book 'Clean Code' is due tomorrow.",
      "status": "Sent",
      "sentAtUtc": "2026-11-28T08:00:00Z",
      "isRead": false,
      "readAtUtc": null,
      "referenceId": "LOAN-1002",
      "navigationUrl": "/circulation/loans/1002",
      "createdAtUtc": "2026-11-28T08:00:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

#### 2.2 Get Notification By ID
- **Method**: `GET /api/v1/notifications/{id}`
- **Permissions**: `Notifications.View` (or item owner)
- **Response**: `200 OK` (NotificationDto) or `404 Not Found`

#### 2.3 Get Unread Count
- **Method**: `GET /api/v1/notifications/unread-count`
- **Permissions**: Authenticated User
- **Response**: `200 OK`
```json
{
  "unreadCount": 3
}
```

#### 2.4 Mark as Read
- **Method**: `POST /api/v1/notifications/{id}/read`
- **Permissions**: Authenticated User
- **Response**: `200 OK` `{"success": true}`

#### 2.5 Mark All as Read
- **Method**: `POST /api/v1/notifications/read-all`
- **Permissions**: Authenticated User
- **Response**: `200 OK` `{"count": 4}`

#### 2.6 Retry Failed Notification
- **Method**: `POST /api/v1/notifications/{id}/retry`
- **Permissions**: `Notifications.Retry`
- **Response**: `200 OK` `{"success": true}`

#### 2.7 Get User Preferences
- **Method**: `GET /api/v1/notifications/preferences`
- **Permissions**: Authenticated User
- **Response**: `200 OK` List of `NotificationPreferenceDto`

#### 2.8 Update User Preferences
- **Method**: `PUT /api/v1/notifications/preferences`
- **Permissions**: Authenticated User
- **Request Body**:
```json
{
  "preferences": [
    {
      "category": "Circulation",
      "inAppEnabled": true,
      "emailEnabled": false
    }
  ]
}
```
- **Response**: `200 OK` `{"success": true}`

#### 2.9 Template Management Endpoints
- `GET /api/v1/notifications/templates`: List active templates (`Notifications.Templates`)
- `GET /api/v1/notifications/templates/{code}`: Get template by code (`Notifications.Templates`)
- `POST /api/v1/notifications/templates`: Create template (`Notifications.Templates`)
- `PUT /api/v1/notifications/templates/{id}`: Update template (`Notifications.Templates`)
- `DELETE /api/v1/notifications/templates/{id}`: Delete template (`Notifications.Templates`)
