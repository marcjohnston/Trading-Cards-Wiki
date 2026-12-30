import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReleasesCollectionApiComponent } from './releases-collection-api.component';

describe('ReleasesCollectionApiComponent', () => {
  let component: ReleasesCollectionApiComponent;
  let fixture: ComponentFixture<ReleasesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReleasesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReleasesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
