import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountPasswordApiComponent } from './account-password-api.component';

describe('AccountPasswordApiComponent', () => {
  let component: AccountPasswordApiComponent;
  let fixture: ComponentFixture<AccountPasswordApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountPasswordApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountPasswordApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
