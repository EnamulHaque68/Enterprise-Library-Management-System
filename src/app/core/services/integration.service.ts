import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  IntegrationConfigurationDto,
  UpdateIntegrationConfigRequest,
  IntegrationExecutionLogDto,
  TestIntegrationResultDto,
  ExternalBookMetadataDto
} from '../models/integration.models';
import { PagedList } from '../models/import-export.models';

@Injectable({
  providedIn: 'root'
})
export class IntegrationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/integrations';

  getConfigurations(): Observable<IntegrationConfigurationDto[]> {
    return this.http.get<IntegrationConfigurationDto[]>(this.baseUrl);
  }

  getConfigurationById(id: string): Observable<IntegrationConfigurationDto> {
    return this.http.get<IntegrationConfigurationDto>(`${this.baseUrl}/${id}`);
  }

  updateConfiguration(id: string, request: UpdateIntegrationConfigRequest): Observable<IntegrationConfigurationDto> {
    return this.http.put<IntegrationConfigurationDto>(`${this.baseUrl}/${id}`, request);
  }

  testIntegration(id: string): Observable<TestIntegrationResultDto> {
    return this.http.post<TestIntegrationResultDto>(`${this.baseUrl}/${id}/test`, {});
  }

  getExecutionLogs(configurationId?: string, pageNumber: number = 1, pageSize: number = 50): Observable<PagedList<IntegrationExecutionLogDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    if (configurationId) {
      params = params.set('configurationId', configurationId);
    }

    return this.http.get<PagedList<IntegrationExecutionLogDto>>(`${this.baseUrl}/logs`, { params });
  }

  lookupBookMetadata(isbn: string): Observable<ExternalBookMetadataDto> {
    const params = new HttpParams().set('isbn', isbn);
    return this.http.get<ExternalBookMetadataDto>(`${this.baseUrl}/metadata/lookup`, { params });
  }
}
