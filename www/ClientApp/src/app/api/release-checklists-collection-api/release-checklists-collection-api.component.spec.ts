import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReleaseChecklistsCollectionApiComponent } from './release-checklists-collection-api.component';

describe('ReleaseChecklistsCollectionApiComponent', () => {
  let component: ReleaseChecklistsCollectionApiComponent;
  let fixture: ComponentFixture<ReleaseChecklistsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReleaseChecklistsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReleaseChecklistsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
