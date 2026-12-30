import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountRightsCollectionApiComponent } from './account-rights-collection-api.component';

describe('AccountRightsCollectionApiComponent', () => {
  let component: AccountRightsCollectionApiComponent;
  let fixture: ComponentFixture<AccountRightsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountRightsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountRightsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
