import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PagedResult } from '../../shared/models/paged-result.model';
import {
  UserSummary,
  UserDetail,
  CreateUserPayload,
  UpdateUserPayload,
  UserFilterParams,
  RoleSummary,
  RoleDetail,
  CreateRolePayload,
  UpdateRolePayload,
  PermissionItem,
  UserInvitation,
  CreateInvitationPayload,
  AcceptInvitationPayload
} from '../models/user-management.models';

@Injectable({
  providedIn: 'root'
})
export class UserManagementService {
  private http = inject(HttpClient);
  private readonly usersUrl = '/api/v1/users';
  private readonly rolesUrl = '/api/v1/roles';
  private readonly permissionsUrl = '/api/v1/permissions';
  private readonly invitationsUrl = '/api/v1/user-invitations';

  // --- Users ---
  getUsers(filters: UserFilterParams = {}): Observable<PagedResult<UserSummary>> {
    let params = new HttpParams();
    if (filters.pageNumber) params = params.set('pageNumber', filters.pageNumber.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.searchTerm) params = params.set('searchTerm', filters.searchTerm);
    if (filters.roleId) params = params.set('roleId', filters.roleId);
    if (filters.isActive !== undefined) params = params.set('isActive', filters.isActive.toString());
    if (filters.branchId) params = params.set('branchId', filters.branchId);

    return this.http.get<PagedResult<UserSummary>>(this.usersUrl, { params });
  }

  getUserById(id: string): Observable<UserDetail> {
    return this.http.get<UserDetail>(`${this.usersUrl}/${id}`);
  }

  createUser(payload: CreateUserPayload): Observable<UserDetail> {
    return this.http.post<UserDetail>(this.usersUrl, payload);
  }

  updateUser(id: string, payload: UpdateUserPayload): Observable<UserDetail> {
    return this.http.put<UserDetail>(`${this.usersUrl}/${id}`, payload);
  }

  updateUserStatus(id: string, isActive: boolean): Observable<void> {
    return this.http.patch<void>(`${this.usersUrl}/${id}/status`, { isActive });
  }

  assignRole(userId: string, roleId: string): Observable<void> {
    return this.http.post<void>(`${this.usersUrl}/${userId}/roles`, { roleId });
  }

  removeRole(userId: string, roleId: string): Observable<void> {
    return this.http.delete<void>(`${this.usersUrl}/${userId}/roles/${roleId}`);
  }

  getUserPermissions(userId: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.usersUrl}/${userId}/permissions`);
  }

  // --- Roles ---
  getRoles(): Observable<RoleSummary[]> {
    return this.http.get<RoleSummary[]>(this.rolesUrl);
  }

  getRoleById(id: string): Observable<RoleDetail> {
    return this.http.get<RoleDetail>(`${this.rolesUrl}/${id}`);
  }

  createRole(payload: CreateRolePayload): Observable<RoleDetail> {
    return this.http.post<RoleDetail>(this.rolesUrl, payload);
  }

  updateRole(id: string, payload: UpdateRolePayload): Observable<RoleDetail> {
    return this.http.put<RoleDetail>(`${this.rolesUrl}/${id}`, payload);
  }

  deleteRole(id: string): Observable<void> {
    return this.http.delete<void>(`${this.rolesUrl}/${id}`);
  }

  updateRolePermissions(roleId: string, permissionIds: string[]): Observable<void> {
    return this.http.put<void>(`${this.rolesUrl}/${roleId}/permissions`, { permissionIds });
  }

  // --- Permissions ---
  getPermissions(): Observable<PermissionItem[]> {
    return this.http.get<PermissionItem[]>(this.permissionsUrl);
  }

  // --- Invitations ---
  getInvitations(): Observable<UserInvitation[]> {
    return this.http.get<UserInvitation[]>(this.invitationsUrl);
  }

  createInvitation(payload: CreateInvitationPayload): Observable<UserInvitation> {
    return this.http.post<UserInvitation>(this.invitationsUrl, payload);
  }

  acceptInvitation(payload: AcceptInvitationPayload): Observable<UserDetail> {
    return this.http.post<UserDetail>(`${this.invitationsUrl}/accept`, payload);
  }

  revokeInvitation(id: string): Observable<void> {
    return this.http.post<void>(`${this.invitationsUrl}/${id}/revoke`, {});
  }
}
