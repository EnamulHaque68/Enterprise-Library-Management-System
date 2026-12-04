import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AlertComponent } from './alert.component';

describe('AlertComponent', () => {
  let component: AlertComponent;
  let fixture: ComponentFixture<AlertComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AlertComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(AlertComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create alert component', () => {
    expect(component).toBeTruthy();
  });

  it('should apply alert-info class by default', () => {
    const alertEl = fixture.nativeElement.querySelector('.alert');
    expect(alertEl.classList.contains('alert-info')).toBe(true);
  });

  it('should emit dismissed event when close button is clicked', () => {
    fixture.componentRef.setInput('dismissible', true);
    fixture.detectChanges();

    let emitted = false;
    component.dismissed.subscribe(() => (emitted = true));

    const closeBtn = fixture.nativeElement.querySelector('.alert-close');
    expect(closeBtn).toBeTruthy();
    closeBtn.click();

    expect(emitted).toBe(true);
  });
});
