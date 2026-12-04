import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmptyStateComponent } from './empty-state.component';

describe('EmptyStateComponent', () => {
  let component: EmptyStateComponent;
  let fixture: ComponentFixture<EmptyStateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmptyStateComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(EmptyStateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create empty state component', () => {
    expect(component).toBeTruthy();
  });

  it('should render title and description', () => {
    fixture.componentRef.setInput('title', 'No records found');
    fixture.componentRef.setInput('description', 'Try adjusting your filters.');
    fixture.detectChanges();

    const titleEl = fixture.nativeElement.querySelector('.empty-title');
    const descEl = fixture.nativeElement.querySelector('.empty-description');

    expect(titleEl).toBeTruthy();
    expect(descEl).toBeTruthy();
    expect(titleEl.textContent).toContain('No records found');
    expect(descEl.textContent).toContain('Try adjusting your filters.');
  });
});
