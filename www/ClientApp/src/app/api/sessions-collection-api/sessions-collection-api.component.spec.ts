import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SessionsCollectionApiComponent } from './sessions-collection-api.component';

describe('SessionsCollectionApiComponent', () => {
  let component: SessionsCollectionApiComponent;
  let fixture: ComponentFixture<SessionsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SessionsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SessionsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
