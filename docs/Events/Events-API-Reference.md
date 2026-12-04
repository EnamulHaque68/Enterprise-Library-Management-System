# Events & Reading Programs API Reference

## 1. Events Controller (`/api/v1/events`)

| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/events` | `Permissions.Events.View` | List events with filtering, search, and pagination |
| `GET` | `/api/v1/events/{id}` | `Permissions.Events.View` | Get full event details by ID |
| `POST`| `/api/v1/events` | `Permissions.Events.Create` | Create a new library event (Draft) |
| `PUT` | `/api/v1/events/{id}` | `Permissions.Events.Edit` | Update event information and schedules |
| `DELETE` | `/api/v1/events/{id}` | `Permissions.Events.Delete` | Delete a draft/unregistered event |
| `POST`| `/api/v1/events/{id}/publish` | `Permissions.Events.Publish` | Publish an event for registration |
| `POST`| `/api/v1/events/{id}/cancel` | `Permissions.Events.Edit` | Cancel an active event with reason |
| `POST`| `/api/v1/events/{id}/complete` | `Permissions.Events.Edit` | Mark an event as completed |
| `POST`| `/api/v1/events/{id}/register` | `[Authorize]` | Register patron for event (or waitlist if full) |
| `POST`| `/api/v1/events/registrations/{id}/cancel` | `[Authorize]` | Cancel registration and auto-promote waitlist |
| `GET` | `/api/v1/events/{id}/registrations` | `Permissions.Events.View` | List registrations for an event |
| `POST`| `/api/v1/events/{id}/attendance` | `Permissions.Events.ManageAttendance` | Mark participant present/absent |
| `GET` | `/api/v1/events/{id}/attendance` | `Permissions.Events.View` | Get attendance roster for an event |
| `GET` | `/api/v1/events/{id}/attendance/summary` | `Permissions.Events.View` | Get attendance rate and counts |
| `GET` | `/api/v1/events/stats` | `Permissions.Events.View` | Get aggregate dashboard metrics |
| `GET` | `/api/v1/events/public` | Anonymous | Get upcoming public events |
| `GET` | `/api/v1/events/my-registrations` | `[Authorize]` | Get current member's event registrations |

## 2. Reading Programs Controller (`/api/v1/reading-programs`)

| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/reading-programs` | `Permissions.Events.View` | List reading programs with filters |
| `GET` | `/api/v1/reading-programs/{id}` | `Permissions.Events.View` | Get program details and recent enrollments |
| `POST`| `/api/v1/reading-programs` | `Permissions.Events.ManagePrograms` | Create reading program challenge |
| `PUT` | `/api/v1/reading-programs/{id}` | `Permissions.Events.ManagePrograms` | Update reading program details |
| `DELETE` | `/api/v1/reading-programs/{id}` | `Permissions.Events.ManagePrograms` | Delete draft reading program |
| `POST`| `/api/v1/reading-programs/{id}/activate` | `Permissions.Events.ManagePrograms` | Activate program for member enrollment |
| `POST`| `/api/v1/reading-programs/{id}/close` | `Permissions.Events.ManagePrograms` | Conclude reading program |
| `POST`| `/api/v1/reading-programs/{programId}/enroll` | `[Authorize]` | Enroll member into reading program |
| `POST`| `/api/v1/reading-programs/progress` | `[Authorize]` | Log reading progress (books/pages) |
| `GET` | `/api/v1/reading-programs/my-enrollments` | `[Authorize]` | Get current member's reading enrollments |
| `GET` | `/api/v1/reading-programs/{programId}/enrollments` | `Permissions.Events.View` | List enrollments for a reading program |
