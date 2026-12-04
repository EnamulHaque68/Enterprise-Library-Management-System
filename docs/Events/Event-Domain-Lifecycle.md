# Event Domain & Lifecycle State Machine

## 1. Event States
Library events transition through a well-defined lifecycle:

```
[Draft] ---> [Published] ---> [Completed]
   |              |
   v              v
[Archived]    [Cancelled]
```

- **Draft**: Event is being planned by staff; visible only to authorized library personnel. Registrations are not permitted.
- **Published**: Event is active and visible on the public catalog and member portal. Members can register if registration is open and capacity is available.
- **Cancelled**: Event has been cancelled due to unforeseen circumstances (e.g. speaker illness, severe weather). Registered members receive automatic notifications.
- **Completed**: Event has concluded. Attendance records are locked and aggregate attendance rates are calculated.
- **Archived**: Historical records stored for institutional auditing and annual library reporting.

## 2. Capacity & Waitlist Logic
1. **Under Capacity (`CurrentRegisteredCount < MaxCapacity`)**:
   - Member registration status is set to `Registered`.
   - `CurrentRegisteredCount` is incremented by 1.
2. **At Capacity with Waitlist (`CurrentRegisteredCount >= MaxCapacity && AllowWaitlist == true`)**:
   - Member registration status is set to `Waitlisted`.
   - `CurrentWaitlistCount` is incremented.
3. **At Capacity without Waitlist (`CurrentRegisteredCount >= MaxCapacity && AllowWaitlist == false`)**:
   - Registration request fails with domain error `Event.EventIsFull`.
4. **Auto-Promotion on Cancellation**:
   - When a `Registered` patron cancels, the earliest `Waitlisted` member is automatically promoted to `Registered`.
   - The event's `CurrentRegisteredCount` remains balanced and notifications are dispatched to the promoted patron.
