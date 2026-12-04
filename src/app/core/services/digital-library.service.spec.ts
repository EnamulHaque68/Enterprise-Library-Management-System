import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { DigitalLibraryService } from './digital-library.service';
import {
  DigitalResourceDto,
  DigitalResourceDetailDto,
  CreateDigitalResourceRequest,
  DigitalLibraryStatsDto,
  PagedList
} from '../models/digital-library.models';

describe('DigitalLibraryService', () => {
  let service: DigitalLibraryService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        DigitalLibraryService
      ]
    });

    service = TestBed.inject(DigitalLibraryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should query digital resources with filter parameters', () => {
    const mockPagedList: PagedList<DigitalResourceDto> = {
      items: [
        {
          id: 'res-1',
          tenantId: 'tenant-1',
          title: 'Introduction to Algorithms',
          resourceType: 'EBook',
          fileFormat: 'PDF',
          fileSizeBytes: 1048576,
          storageKey: 'tenant-1/digital/res1.pdf',
          accessPolicy: 'Public',
          isDownloadAllowed: true,
          status: 'Published',
          isDrmProtected: false,
          maxConcurrentUsers: 5,
          isActive: true,
          viewCount: 42,
          downloadCount: 15,
          createdAtUtc: '2026-11-28T00:00:00Z'
        }
      ],
      totalCount: 1,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    };

    service.getResources({ searchTerm: 'Algorithms', resourceType: 'EBook' }).subscribe((res) => {
      expect(res.items.length).toBe(1);
      expect(res.items[0].title).toBe('Introduction to Algorithms');
      expect(res.items[0].fileFormat).toBe('PDF');
    });

    const req = httpMock.expectOne((r) =>
      r.url === '/api/v1/digital-resources' &&
      r.params.get('searchTerm') === 'Algorithms' &&
      r.params.get('resourceType') === 'EBook'
    );
    expect(req.request.method).toBe('GET');
    req.flush(mockPagedList);
  });

  it('should create a new digital resource', () => {
    const request: CreateDigitalResourceRequest = {
      title: 'Modern Compiler Design',
      resourceType: 'EBook',
      accessPolicy: 'MemberOnly',
      isDownloadAllowed: true,
      isDrmProtected: false,
      maxConcurrentUsers: 1
    };

    const mockDetail: DigitalResourceDetailDto = {
      id: 'res-2',
      tenantId: 'tenant-1',
      title: 'Modern Compiler Design',
      resourceType: 'EBook',
      fileFormat: 'PDF',
      fileSizeBytes: 0,
      storageKey: '',
      accessPolicy: 'MemberOnly',
      isDownloadAllowed: true,
      status: 'Draft',
      isDrmProtected: false,
      maxConcurrentUsers: 1,
      isActive: true,
      viewCount: 0,
      downloadCount: 0,
      createdAtUtc: '2026-11-28T00:00:00Z',
      hasUploadedFile: false,
      isExpired: false
    };

    service.createResource(request).subscribe((res) => {
      expect(res.id).toBe('res-2');
      expect(res.title).toBe('Modern Compiler Design');
      expect(res.status).toBe('Draft');
    });

    const req = httpMock.expectOne('/api/v1/digital-resources');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockDetail);
  });

  it('should publish a digital resource', () => {
    const mockDetail: DigitalResourceDetailDto = {
      id: 'res-3',
      tenantId: 'tenant-1',
      title: 'Data Structures in Practice',
      resourceType: 'EBook',
      fileFormat: 'PDF',
      fileSizeBytes: 2048,
      storageKey: 'tenant-1/digital/ds.pdf',
      accessPolicy: 'Public',
      isDownloadAllowed: true,
      status: 'Published',
      isDrmProtected: false,
      maxConcurrentUsers: 1,
      isActive: true,
      viewCount: 0,
      downloadCount: 0,
      publishedAtUtc: '2026-11-28T01:00:00Z',
      createdAtUtc: '2026-11-28T00:00:00Z',
      hasUploadedFile: true,
      isExpired: false
    };

    service.publish('res-3').subscribe((res) => {
      expect(res.status).toBe('Published');
      expect(res.publishedAtUtc).toBeTruthy();
    });

    const req = httpMock.expectOne('/api/v1/digital-resources/res-3/publish');
    expect(req.request.method).toBe('POST');
    req.flush(mockDetail);
  });

  it('should fetch collection stats', () => {
    const mockStats: DigitalLibraryStatsDto = {
      totalResources: 15,
      publishedResources: 12,
      draftResources: 2,
      archivedResources: 1,
      totalEBooks: 10,
      totalDocuments: 3,
      totalAudioVideo: 2,
      totalStorageBytes: 157286400,
      totalViews: 350,
      totalDownloads: 120
    };

    service.getStats().subscribe((stats) => {
      expect(stats.totalResources).toBe(15);
      expect(stats.publishedResources).toBe(12);
      expect(stats.totalStorageBytes).toBe(157286400);
    });

    const req = httpMock.expectOne('/api/v1/digital-resources/stats');
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });

  it('should generate correct view and download urls', () => {
    expect(service.getViewUrl('res-42')).toBe('/api/v1/digital-resources/res-42/view');
    expect(service.getDownloadUrl('res-42')).toBe('/api/v1/digital-resources/res-42/download');
  });
});
