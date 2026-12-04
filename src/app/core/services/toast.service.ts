import { Injectable, signal } from '@angular/core';

export interface ToastMessage {
  id: string;
  type: 'info' | 'success' | 'warning' | 'danger';
  title?: string;
  message: string;
  durationMs?: number;
}

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  private readonly _toasts = signal<ToastMessage[]>([]);
  public readonly toasts = this._toasts.asReadonly();

  public show(toast: Omit<ToastMessage, 'id'>): void {
    const id = Math.random().toString(36).substring(2, 9);
    const duration = toast.durationMs ?? 4000;
    const newToast: ToastMessage = { ...toast, id, durationMs: duration };

    this._toasts.update(current => [...current, newToast]);

    if (duration > 0) {
      setTimeout(() => this.dismiss(id), duration);
    }
  }

  public success(message: string, title?: string): void {
    this.show({ type: 'success', message, title });
  }

  public error(message: string, title?: string): void {
    this.show({ type: 'danger', message, title, durationMs: 6000 });
  }

  public warning(message: string, title?: string): void {
    this.show({ type: 'warning', message, title });
  }

  public info(message: string, title?: string): void {
    this.show({ type: 'info', message, title });
  }

  public dismiss(id: string): void {
    this._toasts.update(current => current.filter(t => t.id !== id));
  }
}
