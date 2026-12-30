import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SelectAccountsDialogComponent } from './select-accounts-dialog.component';

describe('SelectAccountsDialogComponent', () => {
  let component: SelectAccountsDialogComponent;
  let fixture: ComponentFixture<SelectAccountsDialogComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SelectAccountsDialogComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SelectAccountsDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
