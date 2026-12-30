import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { NoticesCollectionApiComponent } from './notices-collection-api.component';

describe('NoticesCollectionApiComponent', () => {
  let component: NoticesCollectionApiComponent;
  let fixture: ComponentFixture<NoticesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ NoticesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(NoticesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
