import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSetChecklistsCollectionApiComponent } from './card-set-checklists-collection-api.component';

describe('CardSetChecklistsCollectionApiComponent', () => {
  let component: CardSetChecklistsCollectionApiComponent;
  let fixture: ComponentFixture<CardSetChecklistsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSetChecklistsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetChecklistsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
