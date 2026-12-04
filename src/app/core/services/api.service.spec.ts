import { TestBed } from '@angular/core/testing';
import { ApiService } from './api.service';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { environment } from '../../../environments/environment';

describe('ApiService', () => {
  let service: ApiService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ApiService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(ApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should issue GET request to configured baseUrl', () => {
    const testData = { message: 'success' };

    service.get('system/info').subscribe(data => {
      expect(data).toEqual(testData);
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/system/info`);
    expect(req.request.method).toBe('GET');
    req.flush(testData);
  });

  it('should issue POST request with payload', () => {
    const payload = { name: 'Library 1' };
    const response = { id: 'lib-1' };

    service.post('system/test', payload).subscribe(data => {
      expect(data).toEqual(response);
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/system/test`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(response);
  });
});
