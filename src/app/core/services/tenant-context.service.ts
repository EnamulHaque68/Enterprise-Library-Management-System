import { Injectable, signal, computed } from '@angular/core';
import { TenantContext } from '../models/tenant-context.model';

@Injectable({
  providedIn: 'root'
})
export class TenantContextService {
  private readonly _tenantContext = signal<TenantContext>({
    tenantId: null,
    tenantCode: null,
    tenantName: null,
    isResolved: false
  });

  public readonly context = this._tenantContext.asReadonly();
  public readonly isResolved = computed(() => this._tenantContext().isResolved);
  public readonly currentTenantId = computed(() => this._tenantContext().tenantId);
  public readonly tenantName = computed(() => this._tenantContext().tenantName ?? 'Default Institution');

  public setTenant(tenantId: string, tenantCode?: string, tenantName?: string): void {
    this._tenantContext.set({
      tenantId,
      tenantCode: tenantCode ?? null,
      tenantName: tenantName ?? null,
      isResolved: true
    });
  }

  public clearTenant(): void {
    this._tenantContext.set({
      tenantId: null,
      tenantCode: null,
      tenantName: null,
      isResolved: false
    });
  }
}
