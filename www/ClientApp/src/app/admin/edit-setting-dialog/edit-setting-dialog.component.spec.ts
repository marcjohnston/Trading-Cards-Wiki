import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EditSettingDialogComponent } from './edit-setting-dialog.component';

describe('EditSettingDialogComponent', () => {
  let component: EditSettingDialogComponent;
  let fixture: ComponentFixture<EditSettingDialogComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EditSettingDialogComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EditSettingDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
