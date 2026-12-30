import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountAuthenticationApiComponent } from './account-authentication-api.component';

describe('AccountAuthenticationApiComponent', () => {
  let component: AccountAuthenticationApiComponent;
  let fixture: ComponentFixture<AccountAuthenticationApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountAuthenticationApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountAuthenticationApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
