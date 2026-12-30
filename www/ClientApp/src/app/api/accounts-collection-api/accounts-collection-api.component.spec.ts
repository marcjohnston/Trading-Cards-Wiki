import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountsCollectionApiComponent } from './accounts-collection-api.component';

describe('AccountsCollectionApiComponent', () => {
  let component: AccountsCollectionApiComponent;
  let fixture: ComponentFixture<AccountsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
