export interface LoginRequest {
  usernameOrEmail: string;
  password: string;
  tenantId?: string | null;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  username?: string;
  phoneNumber?: string | null;
  address?: string | null;
  tenantId?: string | null;
}

export interface UserDto {
  id: string;
  tenantId?: string | null;
  branchId?: string | null;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  permissions: string[];
}

export interface AuthResponse {
  succeeded: boolean;
  accessToken?: string | null;
  refreshToken?: string | null;
  expiresAtUtc?: string | null;
  user?: UserDto | null;
  message?: string | null;
}
