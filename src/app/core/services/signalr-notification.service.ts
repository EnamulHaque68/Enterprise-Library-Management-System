import { Injectable, signal, inject } from '@angular/core';
import { AuthService } from './auth.service';
import { NotificationDto } from '../models/notification.models';

@Injectable({
  providedIn: 'root'
})
export class SignalrNotificationService {
  private authService = inject(AuthService);
  private socket: WebSocket | null = null;
  private reconnectTimer: any = null;

  public connected = signal<boolean>(false);
  public latestNotification = signal<NotificationDto | null>(null);
  public liveUnreadCount = signal<number>(0);

  public connect(): void {
    if (this.socket && (this.socket.readyState === WebSocket.OPEN || this.socket.readyState === WebSocket.CONNECTING)) {
      return;
    }

    const token = this.authService.getAccessToken();
    if (!token) {
      return;
    }

    const protocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
    const host = window.location.host;
    const url = `${protocol}//${host}/hubs/notifications?access_token=${encodeURIComponent(token)}`;

    try {
      this.socket = new WebSocket(url);

      this.socket.onopen = () => {
        // SignalR Handshake
        const handshake = JSON.stringify({ protocol: 'json', version: 1 }) + '\x1e';
        this.socket?.send(handshake);
        this.connected.set(true);
      };

      this.socket.onmessage = (event) => {
        this.handleMessage(event.data);
      };

      this.socket.onclose = () => {
        this.connected.set(false);
        this.scheduleReconnect();
      };

      this.socket.onerror = () => {
        this.connected.set(false);
      };
    } catch {
      this.scheduleReconnect();
    }
  }

  public disconnect(): void {
    if (this.reconnectTimer) {
      clearTimeout(this.reconnectTimer);
      this.reconnectTimer = null;
    }
    if (this.socket) {
      this.socket.close();
      this.socket = null;
    }
    this.connected.set(false);
  }

  private scheduleReconnect(): void {
    if (this.reconnectTimer) return;
    this.reconnectTimer = setTimeout(() => {
      this.reconnectTimer = null;
      if (this.authService.isAuthenticated()) {
        this.connect();
      }
    }, 5000);
  }

  private handleMessage(data: string): void {
    if (!data) return;

    // SignalR messages are delimited by 0x1e
    const records = data.split('\x1e');
    for (const record of records) {
      if (!record.trim()) continue;
      try {
        const msg = JSON.parse(record);
        // Type 1 is Invocation message in SignalR protocol
        if (msg.type === 1 && msg.target) {
          if (msg.target === 'ReceiveNotification' && msg.arguments && msg.arguments.length > 0) {
            const notif = msg.arguments[0] as NotificationDto;
            this.latestNotification.set(notif);
          } else if (msg.target === 'UpdateUnreadCount' && msg.arguments && msg.arguments.length > 0) {
            const count = Number(msg.arguments[0]);
            this.liveUnreadCount.set(count);
          }
        }
      } catch {
        // Skip malformed records
      }
    }
  }
}
