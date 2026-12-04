export interface ApiResponse<T = any> {
  data: T;
  isSuccess: boolean;
  message?: string;
  correlationId?: string;
  timestampUtc: string;
}
