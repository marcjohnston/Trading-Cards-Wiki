import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RotatedDegreesImageApiComponent } from './rotated-degrees-image-api.component';

describe('RotatedDegreesImageApiComponent', () => {
  let component: RotatedDegreesImageApiComponent;
  let fixture: ComponentFixture<RotatedDegreesImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RotatedDegreesImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RotatedDegreesImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
