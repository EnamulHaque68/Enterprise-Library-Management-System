export interface IntegrationConfigurationDto {
  id: string;
  tenantId: string;
  integrationType: string; // BarcodeScanner, EmailProvider, SmsGateway, PaymentGateway, MetadataProvider, Webhooks
  name: string;
  providerName: string;
  isEnabled: boolean;
  baseUrl?: string;
  apiKeyMasked?: string;
  hasSecret: boolean;
  configurationJson?: string;
  healthStatus: string; // Healthy, Degraded, Error, Unknown
  lastHealthCheckUtc?: string;
  lastExecutionUtc?: string;
  lastExecutionStatus?: string;
}

export interface UpdateIntegrationConfigRequest {
  isEnabled: boolean;
  baseUrl?: string;
  apiKey?: string;
  secret?: string;
  configurationJson?: string;
}

export interface IntegrationExecutionLogDto {
  id: string;
  integrationConfigurationId: string;
  integrationType: string;
  action: string;
  payloadSummary?: string;
  isSuccess: boolean;
  responseStatusCode?: number;
  responseSummary?: string;
  durationMs: number;
  errorMessage?: string;
  executedAtUtc: string;
}

export interface TestIntegrationResultDto {
  isSuccess: boolean;
  healthStatus: string;
  responseStatusCode?: number;
  message: string;
  durationMs: number;
}

export interface ExternalBookMetadataDto {
  isbn: string;
  title: string;
  authors: string[];
  publisher?: string;
  publishYear?: number;
  description?: string;
  coverUrl?: string;
  pageCount?: number;
  language?: string;
  categories: string[];
}
