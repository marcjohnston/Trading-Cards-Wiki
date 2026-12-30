import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MonitorsCollectionApiComponent } from './monitors-collection-api.component';

describe('MonitorsCollectionApiComponent', () => {
  let component: MonitorsCollectionApiComponent;
  let fixture: ComponentFixture<MonitorsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MonitorsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MonitorsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
