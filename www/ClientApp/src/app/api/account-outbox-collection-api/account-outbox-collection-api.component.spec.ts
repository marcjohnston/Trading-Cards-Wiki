import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountOutboxCollectionApiComponent } from './account-outbox-collection-api.component';

describe('AccountOutboxCollectionApiComponent', () => {
  let component: AccountOutboxCollectionApiComponent;
  let fixture: ComponentFixture<AccountOutboxCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AccountOutboxCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AccountOutboxCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
