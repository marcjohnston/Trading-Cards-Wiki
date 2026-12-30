import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RotatedImageApiComponent } from './rotated-image-api.component';

describe('RotatedImageApiComponent', () => {
  let component: RotatedImageApiComponent;
  let fixture: ComponentFixture<RotatedImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RotatedImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RotatedImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
