export interface TenantContext {
  tenantId: string | null;
  tenantCode: string | null;
  tenantName: string | null;
  isResolved: boolean;
  features?: string[];
}
