import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ErrorStateComponent } from './error-state.component';

describe('ErrorStateComponent', () => {
  let component: ErrorStateComponent;
  let fixture: ComponentFixture<ErrorStateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorStateComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(ErrorStateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create error state component', () => {
    expect(component).toBeTruthy();
  });

  it('should display correlation ID when provided', () => {
    fixture.componentRef.setInput('correlationId', 'trace-test-12345');
    fixture.detectChanges();

    const traceEl = fixture.nativeElement.querySelector('.error-correlation code');
    expect(traceEl).toBeTruthy();
    expect(traceEl.textContent).toContain('trace-test-12345');
  });

  it('should emit retry event when try again is clicked', () => {
    let retried = false;
    component.retry.subscribe(() => (retried = true));

    component.onRetry();
    expect(retried).toBe(true);
  });
});
