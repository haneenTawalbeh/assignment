import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TripReport } from './trip-report';

describe('TripReport', () => {
  let component: TripReport;
  let fixture: ComponentFixture<TripReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripReport],
    }).compileComponents();

    fixture = TestBed.createComponent(TripReport);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
