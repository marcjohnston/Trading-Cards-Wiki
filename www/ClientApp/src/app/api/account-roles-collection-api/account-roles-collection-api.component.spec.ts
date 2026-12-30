import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountRolesCollectionApiComponent } from './account-roles-collection-api.component';

describe('AccountRolesCollectionApiComponent', () => {
  let component: AccountRolesCollectionApiComponent;
  let fixture: ComponentFixture<AccountRolesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountRolesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountRolesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
