import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ImportPreviewDto,
  ImportJobDto,
  ImportRowErrorDto,
  CreateExportRequest,
  ExportJobDto,
  PagedList
} from '../models/import-export.models';

@Injectable({
  providedIn: 'root'
})
export class ImportExportService {
  private readonly http = inject(HttpClient);
  private readonly importsUrl = '/api/v1/imports';
  private readonly exportsUrl = '/api/v1/exports';

  // --- Imports ---

  uploadImportFile(entityType: string, conflictPolicy: string, file: File): Observable<ImportPreviewDto> {
    const formData = new FormData();
    formData.append('entityType', entityType);
    formData.append('conflictPolicy', conflictPolicy);
    formData.append('file', file, file.name);

    return this.http.post<ImportPreviewDto>(`${this.importsUrl}/upload`, formData);
  }

  getImportJobs(pageNumber: number = 1, pageSize: number = 20): Observable<PagedList<ImportJobDto>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PagedList<ImportJobDto>>(this.importsUrl, { params });
  }

  getImportJobById(id: string): Observable<ImportJobDto> {
    return this.http.get<ImportJobDto>(`${this.importsUrl}/${id}`);
  }

  getImportErrors(id: string): Observable<ImportRowErrorDto[]> {
    return this.http.get<ImportRowErrorDto[]>(`${this.importsUrl}/${id}/errors`);
  }

  confirmImport(id: string): Observable<ImportJobDto> {
    return this.http.post<ImportJobDto>(`${this.importsUrl}/${id}/confirm`, {});
  }

  cancelImport(id: string): Observable<boolean> {
    return this.http.post<boolean>(`${this.importsUrl}/${id}/cancel`, {});
  }

  // --- Exports ---

  createExport(request: CreateExportRequest): Observable<ExportJobDto> {
    return this.http.post<ExportJobDto>(this.exportsUrl, request);
  }

  getExportJobs(pageNumber: number = 1, pageSize: number = 20): Observable<PagedList<ExportJobDto>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PagedList<ExportJobDto>>(this.exportsUrl, { params });
  }

  getExportJobById(id: string): Observable<ExportJobDto> {
    return this.http.get<ExportJobDto>(`${this.exportsUrl}/${id}`);
  }

  getDownloadUrl(id: string): string {
    return `${this.exportsUrl}/${id}/download`;
  }
}
