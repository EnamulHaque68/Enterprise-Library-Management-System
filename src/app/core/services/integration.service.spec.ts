import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { IntegrationService } from './integration.service';
import {
  IntegrationConfigurationDto,
  TestIntegrationResultDto,
  ExternalBookMetadataDto
} from '../models/integration.models';

describe('IntegrationService', () => {
  let service: IntegrationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        IntegrationService
      ]
    });

    service = TestBed.inject(IntegrationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch integration configurations', () => {
    const mockConfigs: IntegrationConfigurationDto[] = [
      {
        id: 'cfg-1',
        tenantId: 't1',
        integrationType: 'BarcodeScanner',
        name: 'Hardware Barcode Reader',
        providerName: 'KeyboardWedge',
        isEnabled: true,
        hasSecret: false,
        healthStatus: 'Healthy'
      },
      {
        id: 'cfg-2',
        tenantId: 't1',
        integrationType: 'MetadataProvider',
        name: 'OpenLibrary API',
        providerName: 'OpenLibrary',
        isEnabled: true,
        hasSecret: false,
        healthStatus: 'Healthy'
      }
    ];

    service.getConfigurations().subscribe((configs: IntegrationConfigurationDto[]) => {
      expect(configs.length).toBe(2);
      expect(configs[0].providerName).toBe('KeyboardWedge');
    });

    const req = httpMock.expectOne('/api/v1/integrations');
    expect(req.request.method).toBe('GET');
    req.flush(mockConfigs);
  });

  it('should trigger test integration ping and return latency', () => {
    const mockResult: TestIntegrationResultDto = {
      isSuccess: true,
      healthStatus: 'Healthy',
      responseStatusCode: 200,
      message: 'KeyboardWedge internal loopback verification successful.',
      durationMs: 45
    };

    service.testIntegration('cfg-1').subscribe((res: TestIntegrationResultDto) => {
      expect(res.isSuccess).toBe(true);
      expect(res.healthStatus).toBe('Healthy');
      expect(res.durationMs).toBe(45);
    });

    const req = httpMock.expectOne('/api/v1/integrations/cfg-1/test');
    expect(req.request.method).toBe('POST');
    req.flush(mockResult);
  });

  it('should lookup bibliographic metadata by ISBN', () => {
    const mockMetadata: ExternalBookMetadataDto = {
      isbn: '9780132350884',
      title: 'Clean Code',
      authors: ['Robert C. Martin'],
      publisher: 'Prentice Hall',
      publishYear: 2008,
      categories: ['Software Engineering']
    };

    service.lookupBookMetadata('9780132350884').subscribe((metadata: ExternalBookMetadataDto) => {
      expect(metadata.isbn).toBe('9780132350884');
      expect(metadata.title).toBe('Clean Code');
      expect(metadata.authors).toContain('Robert C. Martin');
    });

    const req = httpMock.expectOne((r) => r.url === '/api/v1/integrations/metadata/lookup' && r.params.get('isbn') === '9780132350884');
    expect(req.request.method).toBe('GET');
    req.flush(mockMetadata);
  });
});
