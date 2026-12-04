import { TestBed } from '@angular/core/testing';
import { ToastService } from './toast.service';

describe('ToastService', () => {
  let service: ToastService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ToastService);
  });

  it('should append toast and allow manual dismiss', () => {
    service.success('Operation succeeded', 'Success');
    expect(service.toasts().length).toBe(1);
    expect(service.toasts()[0].message).toBe('Operation succeeded');
    expect(service.toasts()[0].type).toBe('success');

    const id = service.toasts()[0].id;
    service.dismiss(id);
    expect(service.toasts().length).toBe(0);
  });

  it('should create error toast with danger type', () => {
    service.error('Failed to load', 'Error');
    expect(service.toasts().length).toBe(1);
    expect(service.toasts()[0].type).toBe('danger');
  });
});
