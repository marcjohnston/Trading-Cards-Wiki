import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountApiComponent } from './account-api.component';

describe('AccountApiComponent', () => {
  let component: AccountApiComponent;
  let fixture: ComponentFixture<AccountApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
