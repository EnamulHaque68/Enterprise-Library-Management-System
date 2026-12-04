export interface ValidationErrorDetail {
  property: string;
  error: string;
}

export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  correlationId?: string;
  tenantId?: string;
  errors?: ValidationErrorDetail[];
  [key: string]: any;
}
