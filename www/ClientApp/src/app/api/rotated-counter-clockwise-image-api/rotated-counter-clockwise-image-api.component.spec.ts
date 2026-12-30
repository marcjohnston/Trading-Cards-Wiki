import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RotatedCounterClockwiseImageApiComponent } from './rotated-counter-clockwise-image-api.component';

describe('RotatedCounterClockwiseImageApiComponent', () => {
  let component: RotatedCounterClockwiseImageApiComponent;
  let fixture: ComponentFixture<RotatedCounterClockwiseImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RotatedCounterClockwiseImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RotatedCounterClockwiseImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
