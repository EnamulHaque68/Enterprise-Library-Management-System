export interface SystemSettingDto {
  id: string;
  settingKey: string;
  settingValue: string;
  dataType: string; // 'String', 'Number', 'Boolean', 'Json'
  category: string; // 'General', 'Localization', 'Security', 'FileStorage', 'Notification'
  description?: string | null;
  scope: string; // 'Tenant', 'Institution', 'Branch'
  scopeId?: string | null;
  isEncrypted: boolean;
  updatedAtUtc?: string | null;
}

export interface BatchUpdateSettingsRequest {
  category: string;
  settings: Record<string, string>;
  scope?: string;
  scopeId?: string | null;
}

export interface EffectiveSettingsDto {
  scope: string;
  branchId?: string | null;
  effectiveValues: Record<string, string>;
  sources: Record<string, string>; // 'BranchOverride', 'InstitutionOverride', 'TenantSetting', 'SystemDefault'
}

export interface LibraryPolicyDto {
  // Borrowing Limits
  maxLoansAllowed: number;
  defaultLoanDurationDays: number;
  maxRenewalCount: number;
  renewalDurationDays: number;

  // Fines & Charges
  overdueFineRatePerDay: number;
  gracePeriodDays: number;
  maxFineAmountCap: number;
  blockBorrowingOnFinesThreshold: number;

  // Reservations & Holds
  maxActiveReservations: number;
  holdPickupWindowDays: number;
  blockRenewalOnHoldConflict: boolean;
  allowDuplicateReservations: boolean;

  // Metadata
  scope: string;
  branchId?: string | null;
  lastModifiedUtc?: string | null;
}

export interface UpdateLibraryPolicyRequest {
  maxLoansAllowed: number;
  defaultLoanDurationDays: number;
  maxRenewalCount: number;
  renewalDurationDays: number;
  overdueFineRatePerDay: number;
  gracePeriodDays: number;
  maxFineAmountCap: number;
  blockBorrowingOnFinesThreshold: number;
  maxActiveReservations: number;
  holdPickupWindowDays: number;
  blockRenewalOnHoldConflict: boolean;
  allowDuplicateReservations: boolean;
}
