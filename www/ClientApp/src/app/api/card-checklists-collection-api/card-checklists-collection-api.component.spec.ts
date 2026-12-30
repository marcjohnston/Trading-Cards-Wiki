import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardChecklistsCollectionApiComponent } from './card-checklists-collection-api.component';

describe('CardChecklistsCollectionApiComponent', () => {
  let component: CardChecklistsCollectionApiComponent;
  let fixture: ComponentFixture<CardChecklistsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardChecklistsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardChecklistsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
