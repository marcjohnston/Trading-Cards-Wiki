import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountVerificationApiComponent } from './account-verification-api.component';

describe('AccountVerificationApiComponent', () => {
  let component: AccountVerificationApiComponent;
  let fixture: ComponentFixture<AccountVerificationApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountVerificationApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountVerificationApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
