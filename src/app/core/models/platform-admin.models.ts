export interface PlatformTenantDetailDto {
  tenantId: string;
  code: string;
  name: string;
  subscriptionPlan: string;
  status: string; // 'Active', 'Suspended', 'Archived'
  adminEmail: string;
  customDomain?: string | null;
  createdAtUtc: string;
  institutionsCount: number;
  librariesCount: number;
  branchesCount: number;
  usersCount: number;
  booksCount: number;
  copiesCount: number;
}

export interface UpdateTenantStatusRequest {
  status: string; // 'Active', 'Suspended', 'Archived'
  reason: string;
}

export interface PlatformSystemDiagnosticsDto {
  runtimeVersion: string;
  frameworkDescription: string;
  machineName: string;
  osArchitecture: string;
  serverUptime: string;
  databaseLatencyMs: number;
  totalTenants: number;
  activeTenants: number;
  suspendedTenants: number;
  totalInstitutions: number;
  totalPlatformUsers: number;
  timestampUtc: string;
}
