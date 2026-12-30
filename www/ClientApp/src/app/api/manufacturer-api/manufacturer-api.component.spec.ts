import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ManufacturerApiComponent } from './manufacturer-api.component';

describe('ManufacturerApiComponent', () => {
  let component: ManufacturerApiComponent;
  let fixture: ComponentFixture<ManufacturerApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ManufacturerApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ManufacturerApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
