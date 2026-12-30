import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSizesCollectionApiComponent } from './card-sizes-collection-api.component';

describe('CardSizesCollectionApiComponent', () => {
  let component: CardSizesCollectionApiComponent;
  let fixture: ComponentFixture<CardSizesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSizesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSizesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
