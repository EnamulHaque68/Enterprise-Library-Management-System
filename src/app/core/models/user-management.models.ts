import { PagedResult } from '../../shared/models/paged-result.model';

export interface UserSummary {
  id: string;
  tenantId?: string | null;
  branchId?: string | null;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  isActive: boolean;
  emailConfirmed: boolean;
  createdAtUtc: string;
  lastLoginAtUtc?: string | null;
  roles: string[];
}

export interface UserDetail {
  id: string;
  tenantId?: string | null;
  branchId?: string | null;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  isActive: boolean;
  emailConfirmed: boolean;
  accessFailedCount: number;
  lockoutEnabled: boolean;
  lockoutEndUtc?: string | null;
  lastLoginAtUtc?: string | null;
  createdAtUtc: string;
  lastModifiedAtUtc?: string | null;
  roles: string[];
  permissions: string[];
}

export interface CreateUserPayload {
  username: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  branchId?: string | null;
  roleIds?: string[];
}

export interface UpdateUserPayload {
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  branchId?: string | null;
}

export interface UserFilterParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  roleId?: string;
  isActive?: boolean;
  branchId?: string;
}

export interface PermissionItem {
  id: string;
  code: string;
  name: string;
  module: string;
  description: string;
}

export interface RoleSummary {
  id: string;
  tenantId?: string | null;
  name: string;
  description: string;
  scope: string;
  isSystemRole: boolean;
  isActive: boolean;
  userCount: number;
  permissionCount: number;
}

export interface RoleDetail {
  id: string;
  tenantId?: string | null;
  name: string;
  description: string;
  scope: string;
  isSystemRole: boolean;
  isActive: boolean;
  userCount: number;
  permissions: PermissionItem[];
}

export interface CreateRolePayload {
  name: string;
  description: string;
  scope?: string;
  permissionIds?: string[];
}

export interface UpdateRolePayload {
  name: string;
  description: string;
  scope: string;
  isActive: boolean;
}

export interface UserInvitation {
  id: string;
  tenantId?: string | null;
  branchId?: string | null;
  email: string;
  roleId: string;
  roleName: string;
  token: string;
  expiresAtUtc: string;
  isAccepted: boolean;
  acceptedAtUtc?: string | null;
  isRevoked: boolean;
  revokedAtUtc?: string | null;
  invitedByUserId?: string | null;
  createdAtUtc: string;
  isValid: boolean;
}

export interface CreateInvitationPayload {
  email: string;
  roleId: string;
  branchId?: string | null;
}

export interface AcceptInvitationPayload {
  token: string;
  username: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
}
