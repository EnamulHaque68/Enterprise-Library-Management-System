import { TestBed } from '@angular/core/testing';
import { CorrelationIdService } from './correlation-id.service';

describe('CorrelationIdService', () => {
  let service: CorrelationIdService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CorrelationIdService);
  });

  it('should generate non-empty unique correlation ID', () => {
    const id1 = service.generateCorrelationId();
    const id2 = service.generateCorrelationId();

    expect(id1).toBeTruthy();
    expect(id2).toBeTruthy();
    expect(id1).not.toEqual(id2);
    expect(id1.startsWith('req-')).toBe(true);
  });
});
