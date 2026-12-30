import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSetImagesCollectionApiComponent } from './card-set-images-collection-api.component';

describe('CardSetImagesCollectionApiComponent', () => {
  let component: CardSetImagesCollectionApiComponent;
  let fixture: ComponentFixture<CardSetImagesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSetImagesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetImagesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
