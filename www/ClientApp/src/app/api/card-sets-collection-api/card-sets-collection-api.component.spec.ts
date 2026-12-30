import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSetsCollectionApiComponent } from './card-sets-collection-api.component';

describe('CardSetsCollectionApiComponent', () => {
  let component: CardSetsCollectionApiComponent;
  let fixture: ComponentFixture<CardSetsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSetsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
