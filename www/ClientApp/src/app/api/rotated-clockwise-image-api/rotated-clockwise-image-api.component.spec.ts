import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RotatedClockwiseImageApiComponent } from './rotated-clockwise-image-api.component';

describe('RotatedClockwiseImageApiComponent', () => {
  let component: RotatedClockwiseImageApiComponent;
  let fixture: ComponentFixture<RotatedClockwiseImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RotatedClockwiseImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RotatedClockwiseImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
