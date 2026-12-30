import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OrientedImageApiComponent } from './oriented-image-api.component';

describe('OrientedImageApiComponent', () => {
  let component: OrientedImageApiComponent;
  let fixture: ComponentFixture<OrientedImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OrientedImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OrientedImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
