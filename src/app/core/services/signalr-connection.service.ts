import { Injectable, signal } from '@angular/core';

export type SignalRConnectionStatus = 'Disconnected' | 'Connecting' | 'Connected' | 'Reconnecting';

@Injectable({
  providedIn: 'root'
})
export class SignalRConnectionService {
  private readonly _status = signal<SignalRConnectionStatus>('Disconnected');
  public readonly status = this._status.asReadonly();

  // Foundation architectural placeholder for Phase 13 SignalR integration.
  // Connection lifecycle, backoff retries, and hub topic subscriptions are defined here.
  public connect(hubPath: string): Promise<void> {
    this._status.set('Connecting');
    // Actual hub connection initialized when backend SignalR hub is deployed in Phase 13
    return Promise.resolve();
  }

  public disconnect(): Promise<void> {
    this._status.set('Disconnected');
    return Promise.resolve();
  }
}
