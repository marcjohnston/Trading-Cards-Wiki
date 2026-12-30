import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SelectRightsDialogComponent } from './select-rights-dialog.component';

describe('SelectRightsDialogComponent', () => {
  let component: SelectRightsDialogComponent;
  let fixture: ComponentFixture<SelectRightsDialogComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SelectRightsDialogComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SelectRightsDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
