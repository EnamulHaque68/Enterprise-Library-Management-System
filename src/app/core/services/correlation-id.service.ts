import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class CorrelationIdService {
  public generateCorrelationId(): string {
    return 'req-' + Math.random().toString(36).substring(2, 10) + '-' + Date.now().toString(36);
  }
}
