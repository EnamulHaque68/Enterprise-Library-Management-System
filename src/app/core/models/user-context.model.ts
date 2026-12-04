export interface UserContext {
  userId: string | null;
  username: string | null;
  email: string | null;
  role: string | null;
  branchId: string | null;
  isAuthenticated: boolean;
  permissions: string[];
}
