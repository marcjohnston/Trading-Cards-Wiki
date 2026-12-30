import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EditManufacturerDialogComponent } from './edit-manufacturer-dialog.component';

describe('EditManufacturerDialogComponent', () => {
  let component: EditManufacturerDialogComponent;
  let fixture: ComponentFixture<EditManufacturerDialogComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EditManufacturerDialogComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EditManufacturerDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
