# Attendance Tracking & Reporting Design

## 1. Attendance Workflow
Library staff record participant presence either live during an event or post-event:
- **Roster Lookup**: Fetch all registered members for the event via `GET /api/v1/events/{id}/registrations`.
- **Mark Present / Absent**: Toggle attendance via `POST /api/v1/events/{id}/attendance` with `IsPresent = true|false`.
- **Audit Tracking**: Records `AttendanceTimeUtc`, `MarkedByUserId`, and optional staff notes.
- **Attendance Rate**: `(AttendedCount / RegisteredCount) * 100%` computed on demand.

## 2. Reporting & KPI Metrics
The system aggregates:
- Total Events Hosted
- Upcoming Events Scheduled
- Completed Events
- Total Registrations
- Overall Attendance Percentage
- Active Reading Programs
- Total Books/Pages Logged
