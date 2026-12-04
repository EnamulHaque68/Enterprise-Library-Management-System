import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ReportDefinitionDto,
  ReportFilterRequest,
  ReportResultDto
} from '../models/report.models';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/reports';

  getReportCatalogue(): Observable<ReportDefinitionDto[]> {
    return this.http.get<ReportDefinitionDto[]>(`${this.baseUrl}/catalogue`);
  }

  generateReport(request: ReportFilterRequest): Observable<ReportResultDto> {
    return this.http.post<ReportResultDto>(`${this.baseUrl}/generate`, request);
  }

  exportReportToCsv(request: ReportFilterRequest): Observable<Blob> {
    return this.http.post(`${this.baseUrl}/export`, request, {
      responseType: 'blob'
    });
  }
}
