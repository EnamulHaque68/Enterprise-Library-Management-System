# SignalR Client Integration Guide
## Module M13: Notification, SignalR & Background Worker

### 1. Connection Architecture
The frontend client maintains a persistent connection to the ASP.NET Core SignalR hub at `/hubs/notifications`. The connection utilizes standard WebSockets with SignalR JSON Hub Protocol framing (`\x1e` delimiter).

### 2. Angular SignalrNotificationService Implementation
The Angular client service (`SignalrNotificationService`) is provided in root and coordinates:
1. Connection lifecycle (open, handshake, close, error).
2. Protocol handshake (`{"protocol":"json","version":1}\x1e`).
3. Automatic exponential reconnect attempts when network drops.
4. Parsing incoming invocation events (`ReceiveNotification`, `UpdateUnreadCount`).
5. Reactive Signal updates consumed by topbar and notification center components.

### 3. Protocol Message Structure
SignalR JSON messages are delimited by the ASCII Record Separator character (`\x1e` / `0x1E`).

- **Client Handshake**:
  ```json
  {"protocol":"json","version":1}\x1e
  ```
- **Server Handshake Ack**:
  ```json
  {}\x1e
  ```
- **Server Push Invocation (`ReceiveNotification`)**:
  ```json
  {
    "type": 1,
    "target": "ReceiveNotification",
    "arguments": [
      {
        "id": "c138bca8-fef3-4df5-a7ee-001004a43477",
        "type": "DueReminder",
        "subject": "Due Date Alert",
        "body": "Your book is due tomorrow.",
        "isRead": false
      }
    ]
  }\x1e
  ```
- **Server Push Invocation (`UpdateUnreadCount`)**:
  ```json
  {
    "type": 1,
    "target": "UpdateUnreadCount",
    "arguments": [5]
  }\x1e
  ```

### 4. Client Consumption Example
```typescript
@Component({...})
export class LayoutComponent implements OnInit {
  public signalr = inject(SignalrNotificationService);

  ngOnInit() {
    this.signalr.connect();
  }
}
```
In template:
```html
<span class="badge" *ngIf="signalr.liveUnreadCount() > 0">
  {{ signalr.liveUnreadCount() }}
</span>
```
